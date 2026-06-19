import { Component, OnInit, ChangeDetectorRef, PLATFORM_ID, inject } from '@angular/core';
import { isPlatformBrowser } from '@angular/common';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService, DailyReportDto } from '../../core/api.service';

@Component({
  selector: 'app-daily-report',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './daily-report.component.html'
})
export class DailyReportComponent implements OnInit {
  date = new Date().toISOString().slice(0, 10);
  report: DailyReportDto | null = null;
  loading = false;
  error = '';
  private platformId = inject(PLATFORM_ID);

  constructor(private api: ApiService, private cdr: ChangeDetectorRef) {}

  ngOnInit(): void {
    if (isPlatformBrowser(this.platformId)) {
      this.loadReport();
    }
  }

  loadReport() {
    this.loading = true;
    this.error = '';
    this.cdr.detectChanges();
    this.api.dailyReport(this.date).subscribe({
      next: (res) => {
        this.report = res;
        this.loading = false;
        this.cdr.detectChanges();
      },
      error: (err) => {
        this.error = 'Failed to load daily report.';
        this.loading = false;
        this.cdr.detectChanges();
        console.error('Daily report error:', err);
      }
    });
  }
}