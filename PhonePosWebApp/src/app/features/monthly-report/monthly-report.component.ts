import { Component, OnInit, ChangeDetectorRef, PLATFORM_ID, inject } from '@angular/core';
import { isPlatformBrowser } from '@angular/common';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService, MonthlyReportDto } from '../../core/api.service';

@Component({
  selector: 'app-monthly-report',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './monthly-report.component.html'
})
export class MonthlyReportComponent implements OnInit {
  year = new Date().getFullYear();
  month = new Date().getMonth() + 1;
  report: MonthlyReportDto | null = null;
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
    this.api.monthlyReport(this.year, this.month).subscribe({
      next: (res) => {
        this.report = res;
        this.loading = false;
        this.cdr.detectChanges();
      },
      error: (err) => {
        this.error = 'Failed to load monthly report.';
        this.loading = false;
        this.cdr.detectChanges();
        console.error('Monthly report error:', err);
      }
    });
  }
}