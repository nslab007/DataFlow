import { Injectable } from '@angular/core';
import * as signalr from '@microsoft/signalr';
import { NewsSentimentFeedResource } from '../models/news-sentiment-feed.resource';
import { Subject } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class ClientNotificationService {
  private hub?: signalr.HubConnection;
  constructor() {}

  public startConnection(): void {
    this.hub = new signalr.HubConnectionBuilder()
      .withUrl('https://localhost:7201/news-feeds-hub')
      .build();

    this.hub
      .start()
      .then(() => {
        console.log('Hub started');
      })
      .catch((err) => console.log('Error occured, ', err));
  }

  public listenToMessage(): void {
    if (!this.hub) {
      console.warn('Hub is null');
      return;
    }

    this.hub.on('ReceiveNewsFeedUpdate', (newFeed: NewsSentimentFeedResource) => {
      console.log('New message = ', newFeed);
      this.fireNewMessage(newFeed);
    });
  }
  
  private newFeedObs$ = new Subject<NewsSentimentFeedResource>();
  public fireNewMessage(newFeed: NewsSentimentFeedResource): void {
    this.newFeedObs$.next(newFeed);
  }
  public getFeedListener() {
    return this.newFeedObs$;
  }
}
