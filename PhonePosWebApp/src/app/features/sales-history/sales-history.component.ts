import { Component, OnInit, ChangeDetectorRef, PLATFORM_ID, inject } from '@angular/core';
import { isPlatformBrowser } from '@angular/common';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../core/api.service';

@Component({
  selector: 'app-sales-history',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './sales-history.component.html'
})
export class SalesHistoryComponent implements OnInit {
  sales: any[] = [];
  loading = false;
  error = '';
  from = '';
  to = '';
  private platformId = inject(PLATFORM_ID);

  constructor(private api: ApiService, private cdr: ChangeDetectorRef) {}

  ngOnInit(): void {
    if (isPlatformBrowser(this.platformId)) {
      this.loadHistory();
    }
  }

  loadHistory() {
    this.loading = true;
    this.error = '';
    this.cdr.detectChanges();
    this.api.getSalesHistory(this.from || undefined, this.to || undefined).subscribe({
      next: (data) => {
        this.sales = data || [];
        this.loading = false;
        this.cdr.detectChanges();
      },
      error: (err) => {
        this.error = 'Failed to load sales history';
        this.loading = false;
        this.cdr.detectChanges();
        console.error(err);
      }
    });
  }
}