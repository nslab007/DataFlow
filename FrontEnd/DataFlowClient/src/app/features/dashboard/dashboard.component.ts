import { Component, OnDestroy, OnInit } from '@angular/core';
import { ECharts, EChartsOption } from 'echarts';
import { NgxEchartsModule } from 'ngx-echarts';
import { ClientNotificationService } from '../../services/client-notification.service';
import { FeedsSentimentCounterResource } from '../../models/feeds-sentiment-counter.resource';
import { StatisticsService } from '../../services/features/statistics.service';
import { Subject, takeUntil } from 'rxjs';
import { Router } from '@angular/router';
import { CounterPerTickerResource } from '../../models/ticker-counter.resource';
@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [NgxEchartsModule],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.scss',
})
export class DashboardComponent implements OnInit, OnDestroy {
  private destroyed$ = new Subject<void>();
  onClick() {
    this.router.navigateByUrl('login');
  }
  globalSentimentPieChartOptions: EChartsOption = {
    series: [
      {
        type: 'pie',
        data: [],
      },
    ],
    animation: true,
    
    tooltip: {
      trigger: 'item',
    },
  };

  globalCounterPieChartOptions: EChartsOption = {
    series: [
      {
        type: 'pie',
        data: [],
      },
    ],
    animation: true,
    
    tooltip: {
      trigger: 'item',
    },
  };

  barGlobalOptions: EChartsOption = {
    dataset: [
      {
        dimensions: ['ticker', 'count'],
        source: [[]],
      },
      {
        transform: {
          type: 'sort',
          config: { dimension: 'count', order: 'desc' },
        },
      },
    ],

    xAxis: {
      type: 'category',
      axisLabel: { interval: 0, rotate: 30 },
    },

    /* Shows and the ticker when hovering a bar */
    tooltip: {
      trigger: 'item',
    },

    yAxis: {},
    series: {
      type: 'bar',
      encode: { x: 'ticker', y: 'count' },
      datasetIndex: 1,

      /* Shows the count on top of each bar */
      label: {
        show: true,
        position: 'top',
      },
    },
  };
  globalCounterBarChartOptions: EChartsOption;
  constructor(
    private notificationService: ClientNotificationService,
    private statisticsService: StatisticsService,
    private router: Router
  ) {
      this.globalCounterBarChartOptions =  {...this.barGlobalOptions};
  }

  ngOnDestroy(): void {
    this.destroyed$.next();
    this.destroyed$.complete();
  }

  ngOnInit(): void {
    // Api call
    this.statisticsService
      .getGlobalSentimentCounterAsync()
      .pipe(takeUntil(this.destroyed$))
      .subscribe((x) => {
        this.updateSentimentCounterGlobalPie(x);
      });

    // SignalR messages
    this.notificationService
      .onSentimentCounterUpdateReceived()
      .pipe(takeUntil(this.destroyed$))
      .subscribe((x) => {
        this.updateSentimentCounterGlobalPie(x);
      });
    this.notificationService
      .onCounterTickerUpdateReceived()
      .pipe(takeUntil(this.destroyed$))
      .subscribe((x) => {
        this.updateTickerCounterGlobalPie(x);
      });
  }

  private updateSentimentCounterGlobalPie(newCounter: FeedsSentimentCounterResource): void {
    if (newCounter.id != 'global') {
      return;
    }
    this.globalSentimentPieChartOptions = {
      ...this.globalSentimentPieChartOptions,
      series: [
        {
          type: 'pie',
          data: this.getCounterPie(newCounter),
        },
      ],
    };

    // Updates the bar
    (this.barGlobalOptions.dataset as any)[0].source = this.getCounterBar(newCounter);
    this.barGlobalOptions = { ...this.barGlobalOptions };
  }

  private updateTickerCounterGlobalPie(newCounter: CounterPerTickerResource) {
    if (newCounter.id != 'global') {
      return;
    }
    this.globalCounterPieChartOptions = {
      ...this.globalCounterPieChartOptions,
      series: [
        {
          type: 'pie',
          data: this.getTickerCounterPie(newCounter),
        },
      ],
    };

    // Updates the bar
    (this.globalCounterBarChartOptions.dataset as any)[0].source = this.getTickerCounterBar(newCounter);
    this.globalCounterBarChartOptions = { ...this.globalCounterBarChartOptions };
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

  private getTickerCounterPie(newCounter: CounterPerTickerResource) {
    return newCounter.tickers.map(x => ({ name: x.ticker, value: x.count }));
  }

  private getTickerCounterBar(newCounter: CounterPerTickerResource) {
    return newCounter.tickers.map(x => ([x.ticker, x.count]));
  }

  private getCounterBar(newCounter: FeedsSentimentCounterResource) {
    return [
      ['bullish', newCounter.bullish],
      ['somewhat-bullish', newCounter.somewhatBullish],
      ['neutral', newCounter.neutral],
      ['somewhat-bearish', newCounter.somewhatBearish],
      ['bearish', newCounter.bearish],
    ];
  }
}
