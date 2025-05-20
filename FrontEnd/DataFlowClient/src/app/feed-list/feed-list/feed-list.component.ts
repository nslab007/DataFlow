import { Component, OnInit } from '@angular/core';
import { FeedServiceService } from '../../services/feed-service.service';
import { FeedMockedService } from '../../services/mocked/feed-mocked.service';
import { ConfigurationService } from '../../configuration/configuration.service';
import { NewsSentimentFeedResource } from '../../models/news-sentiment-feed.resource';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-feed-list',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './feed-list.component.html',
  styleUrl: './feed-list.component.scss',
})
export class FeedListComponent implements OnInit {
  feeds: NewsSentimentFeedResource[] = [];

  constructor(
    private feedService: FeedServiceService,
    private mockedFeedService: FeedMockedService,
    private configurationService: ConfigurationService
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
  }
}
