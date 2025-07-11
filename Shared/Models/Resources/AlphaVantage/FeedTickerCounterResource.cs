namespace Models.Resources.AlphaVantage;

public class CounterPerTickerResource
{
    public string Id { get; set; }
    public List<TickerEntryResource> Tickers { get; set; } = new List<TickerEntryResource>();
    public override string ToString()
    {
        return $"{nameof(Id)}={Id} with {nameof(Tickers)}={Tickers}";
    }
}
public class TickerEntryResource
{
    public string Ticker { get; set; }
    public long Count { get; set; }
    public override string ToString()
    {
        return $"{nameof(Ticker)}={Ticker} with {nameof(Count)}={Count}";
    }
}
