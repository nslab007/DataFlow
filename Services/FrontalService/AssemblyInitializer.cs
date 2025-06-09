using AuthClasses;
using DataCollectionService.Models.Vantage;
using FrontalService.Communication.ApiServiceToService;
using FrontalService.Communication.SignalR;
using FrontalService.MessageHandlers.AlphaVantage;
using FrontalService.Settings;
using Kafka.Producer;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Models.Resources.AlphaVantage;
using System.Text;
using System.Text.Unicode;

namespace FrontalService
{
    public static class AssemblyInitializer
    {
        public static void AddFrontalServiceDependencies(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<DataProviderSettings>(configuration.GetSection(DataProviderSettings.DataProvider));

            services.AddKafkaConsumer<List<NewsSentimentFeedResource>, NewsSentimentTrustedFeedsMessageHandler>(configuration, "NewsSentimentTrustedFeed");
            services.AddKafkaConsumer<List<NewsSentimentFeedResource>, StatisticsUpdateMessageHandler>(configuration, "StatisticsUpdate");

            services.AddHttpClient<IFeedCommunicationService, FeedCommunicationService>((provider, client) =>
            {
                var settingsOptions = provider.GetRequiredService<IOptions<DataProviderSettings>>();
                var baseAddress = new Uri(new Uri(settingsOptions.Value.Server), settingsOptions.Value.FeedApiUrl);
                client.BaseAddress = baseAddress;
            });

            services.AddSignalR();

            services.AddScoped<
                IClientNotificationService<NewsSentimentFeedResource>,
                ClientNotificationService<NotificationHub, NewsSentimentFeedResource>>();
        }

        public static void ConfigureCors(this IServiceCollection services, IConfiguration configuration, bool developpmentMode)
        {
            if (developpmentMode)
            {
                services.AddCors(options =>
                {
                    options.AddPolicy("AllowAngularDev", builder =>
                    {
                        builder
                        .WithOrigins("http://localhost:4200", "http://localhost:5217")
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials();
                    });
                });
            }
        }

        public static void ConfigureAuthentication(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<AuthOptions>(configuration.GetSection(AuthOptions.Authentication));
            var conf = configuration.GetSection(AuthOptions.Authentication);
            var secretKey = conf.GetSection("SecretKey")?.Value;
            if (string.IsNullOrEmpty(secretKey))
            {
                throw new ArgumentException("SecretKey is not configured in the authentication settings.");
            }

            services
                .AddAuthentication("Bearer")
                .AddJwtBearer("Bearer", options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = conf["Issuer"],
                        ValidAudience = conf["Audience"],
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey))
                    };
                    ConfigureHttpContextQueryTokenInterception(options);
                });

            services.AddAuthorization();
        }

        private static void ConfigureHttpContextQueryTokenInterception(JwtBearerOptions options)
        {
            /* 
            * For SignalR security, the access_token is passend from query, 
            * then we have to inject it back in the context 
            */
            options.Events = new JwtBearerEvents
            {
                OnMessageReceived = context =>
                {
                    var accessToken = context.Request.Query["access_token"];
                    var path = context.HttpContext.Request.Path;
                    if (!string.IsNullOrWhiteSpace(accessToken) && path.StartsWithSegments("/notification-hub"))
                    {
                        context.Token = accessToken;
                    }

                    return Task.CompletedTask;
                }
            };
        }
    }
}
