import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { NewsSentimentFeedResource } from '../models/news-sentiment-feed.resource';
import { ConfigurationService } from '../configuration/configuration.service';
import { FeedMockedService } from './mocked/feed-mocked.service';

@Injectable({
  providedIn: 'root',
})
export class FeedServiceService {
  private readonly feedApi: string = '/feed/';

  constructor(
    private httpClient: HttpClient,
    private configurationService: ConfigurationService,
    private fakeService: FeedMockedService
  ) {}

  public getAll(): Observable<NewsSentimentFeedResource[]> {
    /* For Front only cases, use local mock data */
    if (this.configurationService.useAsServerless) {
      console.log('using fake getAll');
      return this.fakeService.getAll();
    }

    const headers = new HttpHeaders({
      'Content-Type': 'application/json',
      Accept: 'application/json',
    });

    const feedUrl = new URL(
      this.feedApi,
      this.configurationService.getConfiguration().apiUrl
    );
    const getAllUrl = new URL('getall', feedUrl.href);

    return this.httpClient.get<NewsSentimentFeedResource[]>(
      getAllUrl.toString(),
      { headers }
    );
  }

  public getLatest(
    count: number = 50
  ): Observable<NewsSentimentFeedResource[]> {
    /* For Front only cases, use local mock data */
    if (this.configurationService.useAsServerless) {
      console.log('using fake getLatest');
      return this.fakeService.getLatest(count);
    }

    const feedUrl = new URL(
      this.feedApi,
      this.configurationService.getConfiguration().apiUrl
    );
    const getLatestUrl = new URL('getlatest', feedUrl.href);
    const headers = new HttpHeaders({
      'Content-Type': 'application/json',
      Accept: 'application/json',
    });
    return this.httpClient.get<NewsSentimentFeedResource[]>(
      `${getLatestUrl.toString()}/${count}`,
      { headers }
    );
  }

  public getById(id: number): Observable<NewsSentimentFeedResource> {
    /* For Front only cases, use local mock data */
    if (this.configurationService.useAsServerless) {
      console.log('using fake getById');
      return this.fakeService.getById(id);
    }

    const headers = new HttpHeaders({
      'Content-Type': 'application/json',
      Accept: 'application/json',
    });

    const feedUrl = new URL(
      this.feedApi,
      this.configurationService.getConfiguration().apiUrl
    );
    const getByIdUrl = new URL('getbyid', feedUrl.href);

    return this.httpClient.get<NewsSentimentFeedResource>(
      `${getByIdUrl.toString()}/${id}`,
      { headers }
    );
  }
}
