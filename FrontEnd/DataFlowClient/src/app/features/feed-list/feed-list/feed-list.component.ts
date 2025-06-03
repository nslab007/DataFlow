import { Component, OnInit } from '@angular/core';
import { FeedServiceService } from '../../../services/feed-service.service';
import { FeedMockedService } from '../../../services/mocked/feed-mocked.service';
import { ConfigurationService } from '../../../configuration/configuration.service';
import { NewsSentimentFeedResource } from '../../../models/news-sentiment-feed.resource';
import { CommonModule } from '@angular/common';
import { MatTableModule } from '@angular/material/table';
import { SentimentLabel } from '../../../models/news-sentiment/sentiment-label';
import { ClientNotificationService } from '../../../services/client-notification.service';
@Component({
  selector: 'app-feed-list',
  standalone: true,
  imports: [CommonModule, MatTableModule],
  templateUrl: './feed-list.component.html',
  styleUrl: './feed-list.component.scss',
})
export class FeedListComponent implements OnInit {
  feeds: NewsSentimentFeedResource[] = [];
  displayedColumns: string[] = [
    "id",
    "title",
    "summary",
    "overallSentimentLabel",
    "overallSentimentScore", "categoryWithinSource"
  ];
  SentimentLabel = SentimentLabel;

  constructor(
    private feedService: FeedServiceService,
    private mockedFeedService: FeedMockedService,
    private configurationService: ConfigurationService,
    private clientNotificationService: ClientNotificationService
  ) {}

  ngOnInit(): void {
    const mockNeeded: boolean =
      this.configurationService.getConfiguration().useLocalMockData;
    if (mockNeeded) {
      this.mockedFeedService.getLatest().subscribe((x) => {
        this.feeds = x;
        console.log('mock', this.feeds);
      });
    } else {
      this.feedService.getLatest().subscribe((x) => {
        console.log('real data', x);
        this.feeds = x;
      });
    }
    this.clientNotificationService.startConnection();
    this.clientNotificationService.listenToMessage();
    this.clientNotificationService.getFeedListener().subscribe(x => {
      this.feeds = [x, ...this.feeds]
    });
  }
}
