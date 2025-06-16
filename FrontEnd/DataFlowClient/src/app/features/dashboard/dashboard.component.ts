import { Component, OnDestroy, OnInit } from '@angular/core';
import { ECharts, EChartsOption } from 'echarts';
import { NgxEchartsModule } from 'ngx-echarts';
import { ClientNotificationService } from '../../services/client-notification.service';
import { FeedsSentimentCounterResource } from '../../models/feeds-sentiment-counter.resource';
import { StatisticsService } from '../../services/features/statistics.service';
import { Subject, takeUntil } from 'rxjs';
import { Router } from '@angular/router';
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
  globalPieChartOptions: EChartsOption = {
    series: [
      {
        type: 'pie',
        data: [],
      },
    ],
  };

  globalBarChartOptions: EChartsOption = {
    dataset: {
      source: [
        ['score', 'amount', 'product'],
        [89.3, 58212, 'Matcha Latte'],
        [57.1, 78254, 'Milk Tea'],
        [74.4, 41032, 'Cheese Cocoa'],
        [50.1, 12755, 'Cheese Brownie'],
        [89.7, 20145, 'Matcha Cocoa'],
        [68.1, 79146, 'Tea'],
        [19.6, 91852, 'Orange Juice'],
        [10.6, 101852, 'Lemon Juice'],
        [32.7, 20112, 'Walnut Brownie'],
      ],
    },
    grid: { containLabel: true },
    xAxis: { name: 'amount' },
    yAxis: { type: 'category' },
    visualMap: {
      orient: 'horizontal',
      left: 'center',
      min: 10,
      max: 100,
      text: ['High Score', 'Low Score'],
      // Map the score column to color
      dimension: 0,
      inRange: {
        color: ['#65B581', '#FFCE34', '#FD665F'],
      },
    },
    series: [
      {
        type: 'bar',
        encode: {
          // Map the "amount" column to X axis.
          x: 'amount',
          // Map the "product" column to Y axis
          y: 'product',
        },
      },
    ],
  };

  constructor(
    private notificationService: ClientNotificationService,
    private statisticsService: StatisticsService,
    private router: Router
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
    this.globalPieChartOptions = {
      ...this.globalPieChartOptions,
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
