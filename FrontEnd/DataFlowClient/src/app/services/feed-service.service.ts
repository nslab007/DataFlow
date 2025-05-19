import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { NewsSentimentFeedResource } from '../models/news-sentiment-feed.resource';
import { ConfigurationService } from '../configuration/configuration.service';

@Injectable({
  providedIn: 'root'
})
export class FeedServiceService {
  private readonly feedApi: string = "feed"

  constructor(
    private httpClient: HttpClient, 
    private configurationService: ConfigurationService) { }

  public getAll(): Observable<NewsSentimentFeedResource[]> {
    const headers = new HttpHeaders({
      'Content-Type': 'application/json',
      'Accept': 'application/json'
    });

    var feedUrl = new URL(this.feedApi, this.configurationService.getConfiguration().apiUrl)
    var getaAllUrl = new URL( "getall", feedUrl);

    return this.httpClient.get<NewsSentimentFeedResource[]>(getaAllUrl.toString(), { headers });
  }
}
