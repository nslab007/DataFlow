import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { NewsSentimentFeedResource } from '../../models/news-sentiment-feed.resource';

@Injectable({
  providedIn: 'root',
})
export class FeedMockedService {
  constructor(private httpClient: HttpClient) {}
  public getAll(): Observable<NewsSentimentFeedResource[]> {
    const mockDataUrl = './assets/mock/news-sentiment-feed.json';

    return this.httpClient.get<NewsSentimentFeedResource[]>(mockDataUrl);
  }
}
