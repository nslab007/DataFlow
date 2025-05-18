import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { NewsSentimentFeedResource } from '../models/news-sentiment-feed.resource';

@Injectable({
  providedIn: 'root'
})
export class FeedServiceService {
  private feedApi: string = "http://localhost:5217/feed"


  constructor(private httpClient: HttpClient) { }

  public getAll(): Observable<any[]> {
    const headers = new HttpHeaders({
      'Content-Type': 'application/json',
      'Accept': 'application/json'
    });
    //return this.httpClient.get<any[]>(`${this.feedApi}/getall`)
    //return this.httpClient.get<any[]>("https://localhost:7201/latest/5")
    return this.httpClient.get<NewsSentimentFeedResource[]>('http://localhost:5217/feed/getall', { headers });
  }
}
