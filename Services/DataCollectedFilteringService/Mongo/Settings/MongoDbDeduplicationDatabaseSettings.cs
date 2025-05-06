namespace DataCollectedFilteringService.Mongo.Settings
{
    public class MongoDbDeduplicationDatabaseSettings
    {
        public const string MongoDbDeduplicationDatabase = "MongoDbDeduplicationDatabase";
        public string ConnectionString { get; set; }
        public string DatabaseName { get; set; }
        public string CollectionName { get; set; }
    }
}
