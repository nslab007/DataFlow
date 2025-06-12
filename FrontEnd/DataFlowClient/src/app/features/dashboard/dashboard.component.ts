import { Component, OnDestroy, OnInit } from '@angular/core';
import { ECharts, EChartsOption } from 'echarts';
import { NgxEchartsModule } from 'ngx-echarts';
import { ClientNotificationService } from '../../services/client-notification.service';
import { FeedsSentimentCounterResource } from '../../models/feeds-sentiment-counter.resource';
import { StatisticsService } from '../../services/features/statistics.service';
import { Subject, takeUntil } from 'rxjs';
@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [NgxEchartsModule],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.scss',
})
export class DashboardComponent implements OnInit, OnDestroy {
  private destroyed$ = new Subject<void>();

  globalChartOptions: EChartsOption = {
    series: [
      {
        type: 'pie',
        data: [],
      },
    ],
  };

  constructor(
    private notificationService: ClientNotificationService,
    private statisticsService: StatisticsService
  ) {}

  ngOnDestroy(): void {
    this.destroyed$.next();
    this.destroyed$.complete();
  }

  ngOnInit(): void {
    this.statisticsService
      .getGlobalSentimentCounterAsync()
      .pipe(takeUntil(this.destroyed$))
      .subscribe((x) => {
        this.updateGlobalPie(x);
      });
    this.notificationService
      .onCounterUpdateReceived()
      .pipe(takeUntil(this.destroyed$))
      .subscribe((x) => {
        this.updateGlobalPie(x);
      });
  }

  private updateGlobalPie(newCounter: FeedsSentimentCounterResource): void {
    if (newCounter.id != 'global') {
      return;
    }
    this.globalChartOptions = {
      ...this.globalChartOptions,
      series: [
        {
          type: 'pie',
          data: this.getCounterPie(newCounter),
        },
      ],
    };
  }

  private getCounterPie(newCounter: FeedsSentimentCounterResource) {
    return [
      { name: 'bullish', value: newCounter.bullish },
      { name: 'somewhat-bullish', value: newCounter.somewhatBullish },
      { name: 'neutral', value: newCounter.neutral },
      { name: 'somewhat-bearish', value: newCounter.somewhatBearish },
      { name: 'bearish', value: newCounter.bearish },
    ];
  }
}
