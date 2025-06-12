import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { ConfigurationService } from '../../configuration/configuration.service';
import { MockedService } from '../mocked/mocked.service';
import { BaseService } from '../base-service';
import { Observable } from 'rxjs';
import { FeedsSentimentCounterResource } from '../../models/feeds-sentiment-counter.resource';

@Injectable({
  providedIn: 'root',
})
export class StatisticsService extends BaseService {
  private readonly statisticsApi: string = 'api/statistics/';

  constructor(
    private httpClient: HttpClient,
    private configurationService: ConfigurationService,
    private fakeService: MockedService
  ) {
    super();
  }

  public getGlobalSentimentCounterAsync(): Observable<FeedsSentimentCounterResource> {
    const statisticApiUrl = new URL(
      this.statisticsApi,
      this.configurationService.getConfiguration().apiUrl
    );
    const getGlobalCounterUrl = new URL(
      'sentiments-counter/global',
      statisticApiUrl.href
    );

    const headers = this.getGenericHeader();
    return this.httpClient.get<FeedsSentimentCounterResource>(
      getGlobalCounterUrl.toString(),
      { headers }
    );
  }

  public getDatedSentimentCounterAsync(dateStr: string): Observable<FeedsSentimentCounterResource> {
    const statisticApiUrl = new URL(
      this.statisticsApi,
      this.configurationService.getConfiguration().apiUrl
    );
    const getGlobalCounterUrl = new URL(
      `sentiment-counter/global/id-key-date/${dateStr}`,
      statisticApiUrl.href
    );

    const headers = this.getGenericHeader();
    return this.httpClient.get<FeedsSentimentCounterResource>(
      getGlobalCounterUrl.toString(),
      { headers }
    );
  }
}
