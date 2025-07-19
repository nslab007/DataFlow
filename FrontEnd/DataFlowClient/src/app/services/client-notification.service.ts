import { Injectable } from '@angular/core';
import * as signalr from '@microsoft/signalr';
import { NewsSentimentFeedResource } from '../models/news-sentiment-feed.resource';
import { Subject } from 'rxjs';
import { ConfigurationService } from '../configuration/configuration.service';
import { AuthenticationService } from './authentication.service';
import { FeedsSentimentCounterResource } from '../models/feeds-sentiment-counter.resource';
import { CounterPerTickerResource } from '../models/ticker-counter.resource';

@Injectable({
  providedIn: 'root',
})
export class ClientNotificationService {
  private hub?: signalr.HubConnection;
  constructor(
    private configService: ConfigurationService,
    private authService: AuthenticationService
  ) {}

  public startConnection(): void {
    /* If there is no API, there's no need to connect to the hub */
    if (this.configService.useAsServerless) {
      console.log('Serverless mode, skip hub connection');
      return;
    }
    // const tokenJwt = this.authService.getToken();
    this.hub = new signalr.HubConnectionBuilder()
      .withUrl(this.configService.getConfiguration().notificationHubUrl, {
        accessTokenFactory: () => {
          const accessToken = this.authService.getToken() ?? '';
          if (!accessToken || accessToken.trim() == '') {
            console.log('Invalid access token used for the hub connexion.');
          }
          return accessToken;
        },
      })
      .withAutomaticReconnect()
      .build();

    this.hub
      .start()
      .then(() => {
        console.log('Hub started');
      })
      .catch((err) => console.log('Error occured, ', err));
  }

  public disconnect(): void {
    if (!this.hub) {
      return;
    }
    this.hub.off(this.configService.getConfiguration().newsFeedMethod);
    this.hub.off(
      this.configService.getConfiguration().statisticsSentimentCounterUpdateMethod
    );
    this.hub.stop();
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

    this.listenToSentimentFeedUpdates(this.hub);
    this.listenToSentimentCounterUpdates(this.hub);
    this.listenToTickerCounterUpdates(this.hub);
  }

  private listenToSentimentFeedUpdates(hub: signalr.HubConnection) {
    hub.on(
      this.configService.getConfiguration().newsFeedMethod,
      (newFeed: NewsSentimentFeedResource) => {
        console.log('New feed = ', newFeed);
        this.receivedNewFeed(newFeed);
      }
    );
  }

  private listenToSentimentCounterUpdates(hub: signalr.HubConnection): void {
    hub.on(
      this.configService.getConfiguration().statisticsSentimentCounterUpdateMethod,
      (newCounterUpdate: FeedsSentimentCounterResource) => {
        console.log('New sentiment counter = ', newCounterUpdate);
        this.receivedSentimentCounterUpdate(newCounterUpdate);
      }
    );
  }

  private listenToTickerCounterUpdates(hub: signalr.HubConnection): void {
    hub.on(
      this.configService.getConfiguration().statisticsTickerCounterUpdateMethod,
      (newCounterUpdate: CounterPerTickerResource) => {
        console.log('New ticker counter = ', newCounterUpdate);
        this.receivedTickerCounterUpdate(newCounterUpdate);
      }
    );
  }
  
  /* When new feed available */
  private newFeedObs$ = new Subject<NewsSentimentFeedResource>();
  private receivedNewFeed(newFeed: NewsSentimentFeedResource): void {
    this.newFeedObs$.next(newFeed);
  }
  public onNewFeedReceived() {
    return this.newFeedObs$;
  }


  /* When Sentiment counter Server notifies */
  private newCounerObs$ = new Subject<FeedsSentimentCounterResource>();
  private receivedSentimentCounterUpdate(
    newCounterUpdate: FeedsSentimentCounterResource
  ): void {
    this.newCounerObs$.next(newCounterUpdate);
  }
  public onSentimentCounterUpdateReceived() {
    return this.newCounerObs$;
  }


  /* When Ticker counter Server notifies */
  private newTickerCounterObs$ = new Subject<CounterPerTickerResource>();
  private receivedTickerCounterUpdate(
    newTickerCounter: CounterPerTickerResource
  ): void {
    this.newTickerCounterObs$.next(newTickerCounter);
  }
  public onCounterTickerUpdateReceived() {
    return this.newTickerCounterObs$;
  }
}
