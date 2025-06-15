namespace DataCollectionService.Configurations.AlphaVantage
{
    public class AlphaVantageOptions : CollectorOptions
    {
        public const string AlphaVantage = "AlphaVantage";
        public string BaseUrl { get; set; } = string.Empty;
        public string Function { get; set; } = string.Empty;
        public string Tickers { get; set; } = string.Empty;
        public string ApiKey { get; set; } = string.Empty;
        public int DataLimit { get; set; } = 1000;
    }
}
