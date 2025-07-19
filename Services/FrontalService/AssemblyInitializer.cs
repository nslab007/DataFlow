using AuthClasses;
using Confluent.Kafka;
using DataCollectionService.Models.Vantage;
using FrontalService.Communication.ApiServiceToService.DataCollection;
using FrontalService.Communication.ApiServiceToService.Feeds;
using FrontalService.Communication.ApiServiceToService.Statistics;
using FrontalService.Communication.SignalR;
using FrontalService.MessageHandlers.AlphaVantage.Feeds;
using FrontalService.MessageHandlers.AlphaVantage.Statistics;
using FrontalService.Settings;
using Kafka.Producer;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Models.Resources.AlphaVantage;
using System.Text;

namespace FrontalService
{
    public static class AssemblyInitializer
    {
        public static void AddFrontalServiceDependencies(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<DataProviderSettings>(configuration.GetSection(DataProviderSettings.DataProvider));

            services.AddKafkaConsumer<List<NewsSentimentFeedResource>, NewsSentimentTrustedFeedsMessageHandler>(configuration, "NewsSentimentTrustedFeed");
            services.AddKafkaConsumer<List<FeedsSentimentCounterResource>, SentimentCounterMessageHandler>(configuration, "StatisticsUpdate");
            services.AddKafkaConsumer<List<CounterPerTickerResource>, TickerCounterMessageHandler>(configuration, "StatisticsPerTickerUpdate");

            InitServiceHttpClients(services);

            services.AddSignalR();

            services.AddSingleton<IClientNotificationsHolder, ClientNotificationsHolder>();
            services.AddSingleton<IClientNotificationService, ClientNotificationService<NotificationHub>>();
        }

        private static void InitServiceHttpClients(IServiceCollection services)
        {
            services.AddHttpClient<IFeedCommunicationService, FeedCommunicationService>((provider, httpClient) =>
            {
                var settingsOptions = provider.GetRequiredService<IOptions<DataProviderSettings>>();
                var baseAddress = new Uri(settingsOptions.Value.DataStorageServer);
                httpClient.BaseAddress = baseAddress;
            });
            services.AddHttpClient<INewsSentimentCounterService, NewsSentimentCounterService>((provider, httpClient) =>
            {
                var settingsOptions = provider.GetRequiredService<IOptions<DataProviderSettings>>();
                var baseAddress = new Uri(settingsOptions.Value.StatisticsServer);
                httpClient.BaseAddress = baseAddress;
            });
            services.AddHttpClient<IIngestionConfigurationCommunicationService, IngestionConfigurationCommunicationService>((provider, httpClient) =>
            {
                var settingsOptions = provider.GetRequiredService<IOptions<DataProviderSettings>>();
                var baseAddress = new Uri(settingsOptions.Value.DataCollectionServer);
                httpClient.BaseAddress = baseAddress;
            });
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
                        // ValidateLifetime = true est par default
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

        public static void AddSwaggerAndDependencies(this IServiceCollection services)
        {
            services.AddSwaggerGen(setupAction =>
            {
                setupAction.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer"
                });

                setupAction.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
                        },
                        Array.Empty<string>()
                    }
                });
            });
        }
    }
}
