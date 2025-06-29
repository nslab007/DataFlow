using Models.Resources.AlphaVantage;
using MongoDB.Driver;
using MongoDbManager.Repository;
using StatisticsService.Models.Mongo;
namespace StatisticsService.Repositories
{
    public class SentimentCounterRepository(IMongoDatabase mongoDatabase) 
        : EntityRepository<SentimentCountersBson>(mongoDatabase), 
        ISentimentCounterRepository
    {
        public static string FEED_COUNTER_KEY_DATE_FORMAT => "yyyy-MM-dd";
        public static string FEED_COUNTER_KEY_GLOBAL => "global";

        public async Task<SentimentCountersBson> GetSentimentCounterGlobalAsync(CancellationToken cancellationToken)
        {
            return await GetSentimentCounterByIdKeyAsync(FEED_COUNTER_KEY_GLOBAL, cancellationToken);
        }

        public async Task<SentimentCountersBson> GetSentimentCounterByDateAsync(DateTime date, CancellationToken cancellationToken)
        {
            var dateStr = date.ToString(FEED_COUNTER_KEY_DATE_FORMAT);
            return await GetSentimentCounterByIdKeyAsync(dateStr, cancellationToken);
        }

        public async Task<SentimentCountersBson> GetSentimentCounterByIdKeyAsync(string idKey, CancellationToken cancellationToken)
        {
            var filter = Builders<SentimentCountersBson>.Filter.Eq(x => x.Id, idKey);
            var sentimentCounter = await collection
                .Find(filter)
                .FirstOrDefaultAsync(cancellationToken);
            return sentimentCounter;
        }

        public async Task UpdatePerSentimentByFeedAsync(
            NewsSentimentFeedResource newsSentimentFeedResource,
            CancellationToken cancellationToken)
        {
            /* As feeds can be related to past dates, we do not use current date */
            /* Can be date or 'global' */
            var idKey = newsSentimentFeedResource.TimePublished.Date.ToString(FEED_COUNTER_KEY_DATE_FORMAT);
            var sentimentLabel = newsSentimentFeedResource.OverallSentimentLabel.ToLowerInvariant();

            // Transactions are not supported on standalone MongoDB instances, so we will not use them here.
            // We need replicas in order to use transactions.
            //
            //using var session = mongoClient.StartSession(cancellationToken: cancellationToken);
            //session.StartTransaction();
            //
            // 

            /* 
             * Update the per date counter and the global counter as well 
             * (global is handling the total count for all dates )
            */
            try
            {
                await UpdatePerSentimentCounterAsync(idKey, sentimentLabel, cancellationToken);
                await UpdatePerSentimentCounterAsync(FEED_COUNTER_KEY_GLOBAL, sentimentLabel, cancellationToken);
                //session.CommitTransaction(cancellationToken);
            }
            catch (Exception)
            {
                //session.AbortTransaction(cancellationToken);
                throw;
            }
        }

        private async Task UpdatePerSentimentCounterAsync(string idKey, string sentimentLabel, CancellationToken cancellationToken)
        {
            var filterDefinition = Builders<SentimentCountersBson>.Filter.Eq(x => x.Id, idKey);
            var updateDefinition = Builders<SentimentCountersBson>.Update.Inc<long>(sentimentLabel, 1);

            var updateResult = await collection.UpdateOneAsync(
                filterDefinition,
                updateDefinition,
                new UpdateOptions()
                {
                    IsUpsert = true, // Create if not exists
                    BypassDocumentValidation = false
                },
                cancellationToken);
        }
    }
}
