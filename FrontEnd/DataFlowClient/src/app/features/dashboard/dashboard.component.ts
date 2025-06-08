import { Component } from '@angular/core';
import { ECharts, EChartsOption } from 'echarts';
import { NgxEchartsModule } from 'ngx-echarts';
@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [NgxEchartsModule],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.scss',
})
export class DashboardComponent {
  chartOptions: EChartsOption = {
    series: [
      {
        type: 'pie',
        data: [
          { value: 30, name: 'A' },
          { value: 25, name: 'B' },
          { value: 20, name: 'C' },
          { value: 15, name: 'D' },
          { value: 10, name: 'E' },
        ],
      },
    ],
  };
}
