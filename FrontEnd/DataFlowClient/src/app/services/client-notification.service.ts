import { Injectable } from '@angular/core';
import * as signalr from '@microsoft/signalr';
import { NewsSentimentFeedResource } from '../models/news-sentiment-feed.resource';
import { Subject } from 'rxjs';
import { ConfigurationService } from '../configuration/configuration.service';

@Injectable({
  providedIn: 'root',
})
export class ClientNotificationService {
  private hub?: signalr.HubConnection;
  constructor(private configService: ConfigurationService) {}

  public startConnection(): void {
    /* If there is no API, there's no need to connect to the hub */
    if (this.configService.useAsServerless) {
      console.log('Serverless mode, skip hub connection');
      return;
    }

    this.hub = new signalr.HubConnectionBuilder()
      .withUrl(this.configService.getConfiguration().notificationHubUrl)
      .build();

    this.hub
      .start()
      .then(() => {
        console.log('Hub started');
      })
      .catch((err) => console.log('Error occured, ', err));
  }

  public listenToMessage(): void {
    /* If there is no API, there's no need to connect to the hub */
    if (this.configService.useAsServerless) {
      console.log('Serverless mode, skip hub listening');
      return;
    }

    if (!this.hub) {
      console.warn('Hub is null');
      return;
    }

    this.hub.on(
      this.configService.getConfiguration().newsFeedMethod,
      (newFeed: NewsSentimentFeedResource) => {
        console.log('New message = ', newFeed);
        this.receivedNewFeed(newFeed);
      }
    );
  }

  private newFeedObs$ = new Subject<NewsSentimentFeedResource>();
  private receivedNewFeed(newFeed: NewsSentimentFeedResource): void {
    this.newFeedObs$.next(newFeed);
  }

  public onNewFeedReceived() {
    return this.newFeedObs$;
  }
}
