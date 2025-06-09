namespace Models.Resources.AlphaVantage
{
    public class FeedsSentimentCounterResource
    {
        public string Id { get; set; } /* Global or per date */
        public long Bullish { get; set; }
        public long SomewhatBullish { get; set; }
        public long Neutral { get; set; }
        public long Bearish { get; set; }
        public long SomewhatBearish { get; set; }
        public override string ToString()
        {
            return $"FeedSentimentCountersBson : " +
                $"{nameof(Id)}={Id}, " +
                $"{nameof(Bullish)}={Bullish}, " +
                $"{nameof(SomewhatBullish)}={SomewhatBullish}," +
                $"{nameof(Neutral)}={Neutral}," +
                $"{nameof(Bearish)}={Bearish}" +
                $"{nameof(SomewhatBearish)}={SomewhatBearish}";
        }
    }
}
