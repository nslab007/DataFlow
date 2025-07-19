using DataCollectionService.Models.Vantage;
using DataStorageService.DTOs;
using DataStorageService.Entities.Vantage;
using DataStorageService.Mappers;
using DataStorageService.Mappers.AlphaVantage;
using DataStorageService.MessageHandlers;
using DataStorageService.Services;
using Kafka.Producer;
using Models;
using Models.Mapping;
using Models.Resources.AlphaVantage;
namespace DataStorageService
{
    public static class AssemblyInitializer
    {
        public static void AddDataStorage(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddKafkaConsumer<RawDataEnveloppe<AlphaVantageNewSentimentResult>, AlphaVantageNewsSentimentProcessedMessageHandler>(
                configuration,
                "NewsSentimentTransformed");
            services.AddKafkaProducer<List<NewsSentimentFeedResource>>(configuration, "TrustedFeeds");

            services.AddScoped<INewSentimentPersitenceRepository, NewSentimentPersitenceRepository>();
            services.AddScoped<IEntityResourceMapper<FeedEntity, NewsSentimentFeedResource>, NewsSentimentFeedEntityResourceMapper>();
            services.AddScoped<IEntityResourceMapper<FeedDto, NewsSentimentFeedResource>, NewsSentimentFeedDtoResourceMapper>();
        }
    }
}
