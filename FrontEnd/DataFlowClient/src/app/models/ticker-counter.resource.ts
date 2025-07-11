export interface CounterPerTickerResource {
    id: string;
    tickers: Array<TickerEntryResource>;
}
export interface TickerEntryResource {
    ticker: string;
    count: number;
}