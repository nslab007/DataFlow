import { Component, OnDestroy, OnInit } from '@angular/core';
import { FeedServiceService } from '../../../services/feed-service.service';
import { FeedMockedService } from '../../../services/mocked/feed-mocked.service';
import { ConfigurationService } from '../../../configuration/configuration.service';
import { NewsSentimentFeedResource } from '../../../models/news-sentiment-feed.resource';
import { CommonModule } from '@angular/common';
import { MatTableModule } from '@angular/material/table';
import { SentimentLabel } from '../../../models/news-sentiment/sentiment-label';
import { ClientNotificationService } from '../../../services/client-notification.service';
import { Subject, takeUntil, tap } from 'rxjs';
@Component({
  selector: 'app-feed-list',
  standalone: true,
  imports: [CommonModule, MatTableModule],
  templateUrl: './feed-list.component.html',
  styleUrl: './feed-list.component.scss',
})
export class FeedListComponent implements OnInit, OnDestroy {
  feeds: NewsSentimentFeedResource[] = [];
  displayedColumns: string[] = [
    'id',
    'title',
    'summary',
    'overallSentimentLabel',
    'overallSentimentScore',
    'categoryWithinSource',
  ];
  SentimentLabel = SentimentLabel;

  private destroyed$ = new Subject<void>();

  constructor(
    private feedService: FeedServiceService,
    private mockedFeedService: FeedMockedService,
    private configurationService: ConfigurationService,
    private clientNotificationService: ClientNotificationService
  ) {}

  ngOnDestroy(): void {
    this.destroyed$.next();
    this.destroyed$.complete();
  }

  ngOnInit(): void {
    this.initData();
    this.subscribeToNotifications();
  }

  private initData(): void {
    this.feedService
      .getLatest()
      .pipe(tap((x) => console.log('got items : ', x)))
      .subscribe((x) => {
        this.feeds = x;
      });
  }

  private subscribeToNotifications(): void {
    this.clientNotificationService.startConnection();
    this.clientNotificationService.listenToMessage();
    this.clientNotificationService
      .onNewFeedReceived()
      .pipe(takeUntil(this.destroyed$))
      .subscribe((x) => {
        this.feeds = [x, ...this.feeds];
      });
  }
}
