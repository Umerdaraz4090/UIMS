import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ApiService } from '../../core/services/api.service';
import { DashboardStats } from '../../core/models/uims.models';
import { MatIconModule } from '@angular/material/icon';
import { MatTableModule } from '@angular/material/table';
import { BaseChartDirective } from 'ng2-charts';
import { ChartConfiguration, ChartType } from 'chart.js';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [
    CommonModule,
    MatIconModule,
    MatTableModule,
    BaseChartDirective
  ],
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.css']
})
export class DashboardComponent implements OnInit {
  public stats = signal<DashboardStats | null>(null);

  // Department-wise Bar Chart
  public barChartOptions: ChartConfiguration['options'] = {
    responsive: true,
    scales: {
      x: { grid: { color: 'rgba(255, 255, 255, 0.05)' }, ticks: { color: '#94a3b8' } },
      y: { grid: { color: 'rgba(255, 255, 255, 0.05)' }, ticks: { color: '#94a3b8' } }
    },
    plugins: {
      legend: { display: false }
    }
  };
  public barChartLabels: string[] = [];
  public barChartData: ChartConfiguration['data'] = {
    datasets: []
  };

  // Category-wise Doughnut Chart
  public doughnutChartOptions: ChartConfiguration['options'] = {
    responsive: true,
    plugins: {
      legend: { labels: { color: '#94a3b8' } }
    }
  };
  public doughnutChartLabels: string[] = [];
  public doughnutChartData: ChartConfiguration['data'] = {
    datasets: []
  };

  constructor(private apiService: ApiService) {}

  ngOnInit() {
    this.loadStats();
    this.loadDepartmentChart();
    this.loadCategoryChart();
  }

  loadStats() {
    this.apiService.get<DashboardStats>('dashboard/stats').subscribe(res => {
      this.stats.set(res);
    });
  }

  loadDepartmentChart() {
    this.apiService.get<{ labels: string[], values: number[] }>('dashboard/department-chart').subscribe(res => {
      this.barChartLabels = res.labels;
      this.barChartData = {
        labels: res.labels,
        datasets: [
          {
            data: res.values,
            backgroundColor: '#06b6d4',
            borderColor: '#0891b2',
            borderWidth: 1
          }
        ]
      };
    });
  }

  loadCategoryChart() {
    this.apiService.get<{ labels: string[], values: number[] }>('dashboard/category-chart').subscribe(res => {
      this.doughnutChartLabels = res.labels;
      this.doughnutChartData = {
        labels: res.labels,
        datasets: [
          {
            data: res.values,
            backgroundColor: ['#06b6d4', '#10b981', '#f59e0b', '#3b82f6', '#ef4444'],
            hoverOffset: 4
          }
        ]
      };
    });
  }
}
