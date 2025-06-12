import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { filter, find, first, map, mergeMap, Observable, take } from 'rxjs';
import { NewsSentimentFeedResource } from '../../models/news-sentiment-feed.resource';

@Injectable({
  providedIn: 'root',
})
export class MockedService {
  private readonly mockDataUrl = './assets/mock/news-sentiment-feed.json';

  constructor(private httpClient: HttpClient) {}
  public getAll(): Observable<NewsSentimentFeedResource[]> {
    return this.httpClient.get<NewsSentimentFeedResource[]>(this.mockDataUrl);
  }

  public feedGetLatest(
    count: number = 20
  ): Observable<NewsSentimentFeedResource[]> {
    const latests = this.getAll().pipe(map((x) => x.slice(0, count)));
    return latests;
  }

  public feedGetById(id: number): Observable<NewsSentimentFeedResource> {
    const item = this.getAll().pipe(mergeMap(x => x), filter(y => y.id == id));
    return item;
  }
}
