export interface NewsSentimentFeedResource {
  id: number;
  title: string;
  url: string;
  timePublished: string;
  authors: string[];
  summary: string;
  bannerImageUrl: string;
  source: string;
  categoryWithinSource: string;
  sourceDomain: string;
  overallSentimentScore: number;
  overallSentimentLabel: string;
  tickers: string;
}