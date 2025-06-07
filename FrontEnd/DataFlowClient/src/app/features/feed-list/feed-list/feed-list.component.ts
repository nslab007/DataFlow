import { Component, OnDestroy, OnInit, ViewChild } from '@angular/core';
import { FeedServiceService } from '../../../services/feed-service.service';
import { NewsSentimentFeedResource } from '../../../models/news-sentiment-feed.resource';
import { CommonModule } from '@angular/common';
import { MatTableDataSource, MatTableModule } from '@angular/material/table';
import { SentimentLabel } from '../../../models/news-sentiment/sentiment-label';
import { ClientNotificationService } from '../../../services/client-notification.service';
import { Subject, takeUntil, tap } from 'rxjs';
import { MatSort, MatSortModule } from '@angular/material/sort';
@Component({
  selector: 'app-feed-list',
  standalone: true,
  imports: [CommonModule, MatTableModule, MatSortModule],
  templateUrl: './feed-list.component.html',
  styleUrl: './feed-list.component.scss',
})
export class FeedListComponent implements OnInit, OnDestroy {
  feedsDataSource: MatTableDataSource<NewsSentimentFeedResource> =
    new MatTableDataSource<NewsSentimentFeedResource>([]);
  displayedColumns: string[] = [
    'id',
    'overallSentimentLabel',
    'overallSentimentScore',
    'categoryWithinSource',
    'title',
    'summary',
  ];
  SentimentLabel = SentimentLabel;

  private destroyed$ = new Subject<void>();

  constructor(
    private feedService: FeedServiceService,
    private clientNotificationService: ClientNotificationService
  ) {}
  ngOnInit(): void {
    this.initData();
    this.subscribeToNotifications();
  }

  @ViewChild(MatSort) sort!: MatSort;
  ngAfterViewInit() {
    this.sort.sort({id: "id", start: "desc", disableClear: false});
    this.feedsDataSource.sort = this.sort;
  }

  private initData(): void {
    this.feedService
      .getLatest()
      .pipe(tap((x) => console.log('got items : ', x)))
      .subscribe((x) => {
        this.feedsDataSource.data = x;
      });
  }

  private subscribeToNotifications(): void {
    this.clientNotificationService.startConnection();
    this.clientNotificationService.listenToMessage();
    this.clientNotificationService
      .onNewFeedReceived()
      .pipe(takeUntil(this.destroyed$))
      .subscribe((x) => {
        this.feedsDataSource.data = [x, ...this.feedsDataSource.data];
      });
  }

  ngOnDestroy(): void {
    this.destroyed$.next();
    this.destroyed$.complete();
  }
}
