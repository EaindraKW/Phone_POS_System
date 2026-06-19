import { Component, OnInit, ChangeDetectorRef, PLATFORM_ID, inject } from '@angular/core';
import { isPlatformBrowser } from '@angular/common';
import { CommonModule } from '@angular/common';
import { ApiService, DashboardDto } from '../../core/api.service';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './dashboard.component.html'
})
export class DashboardComponent implements OnInit {
  dashboard: DashboardDto | null = null;
  loading = false;
  error = '';
  private platformId = inject(PLATFORM_ID);

  constructor(private api: ApiService, private cdr: ChangeDetectorRef) {}

  ngOnInit(): void {
    if (isPlatformBrowser(this.platformId)) {
      this.loadDashboard();
    }
  }

  loadDashboard() {
    this.loading = true;
    this.error = '';
    this.cdr.detectChanges();
    this.api.getDashboard().subscribe({
      next: (data) => {
        this.dashboard = data;
        this.loading = false;
        this.cdr.detectChanges();
      },
      error: (err) => {
        this.error = 'Failed to load dashboard';
        this.loading = false;
        this.cdr.detectChanges();
        console.error('Dashboard error:', err);
      }
    });
  }
}