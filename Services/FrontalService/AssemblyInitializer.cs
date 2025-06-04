using AuthClasses;
using DataCollectionService.Models.Vantage;
using FrontalService.Communication.ApiServiceToService;
using FrontalService.Communication.SignalR;
using FrontalService.MessageHandlers.AlphaVantage;
using FrontalService.Settings;
using Kafka.Producer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Models.Resources.AlphaVantage;
using System.Text;
using System.Text.Unicode;

namespace FrontalService
{
    public static class AssemblyInitializer
    {
        public static void AddFrontalService(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddKafkaConsumer<List<NewsSentimentFeedResource>, NewsSentimentTrustedFeedsMessageHandler>(configuration);

            services.Configure<DataProviderSettings>(configuration.GetSection(DataProviderSettings.DataProvider));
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
            services.AddAuthentication("Bearer").AddJwtBearer("Bearer", options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = conf["Issuer"],
                    ValidAudience = conf["Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(conf["SecretKey"]))
                };
            });

            services.AddAuthorization();
        }
    }
}
