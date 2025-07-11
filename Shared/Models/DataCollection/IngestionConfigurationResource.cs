namespace Models.DataCollection
{
    public class IngestionConfigurationResource
    {
        public int Id { get; set; }
        public string Tickers { get; set; } = string.Empty;
        public bool Enabled { get; set; } = true;
        public string Function { get; set; } = "NEWS_SENTIMENT";
    }
}
