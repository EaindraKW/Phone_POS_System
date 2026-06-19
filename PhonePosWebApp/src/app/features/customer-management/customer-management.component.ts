import { Component, OnInit, ChangeDetectorRef, PLATFORM_ID, inject } from '@angular/core';
import { isPlatformBrowser } from '@angular/common';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService, CustomerDto } from '../../core/api.service';

@Component({
  selector: 'app-customer-management',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './customer-management.component.html'
})
export class CustomerManagementComponent implements OnInit {
  customers: CustomerDto[] = [];
  filtered: CustomerDto[] = [];
  search = '';
  loading = false;
  saving = false;
  error = '';
  showModal = false;
  editId: string | null = null;
  private platformId = inject(PLATFORM_ID);

  form = { customerName: '', phoneNumber: '', address: '' };

  constructor(private api: ApiService, private cdr: ChangeDetectorRef) {}

  ngOnInit(): void {
    if (isPlatformBrowser(this.platformId)) {
      this.loadCustomers();
    }
  }

  loadCustomers() {
    this.loading = true;
    this.error = '';
    this.cdr.detectChanges();
    this.api.getCustomers().subscribe({
      next: (data) => {
        this.customers = data;
        this.filterCustomers();
        this.loading = false;
        this.cdr.detectChanges();
      },
      error: (err) => {
        this.error = 'Failed to load customers';
        this.loading = false;
        this.cdr.detectChanges();
        console.error('Customer load error:', err);
      }
    });
  }

  filterCustomers() {
    const q = this.search.toLowerCase();
    this.filtered = this.customers.filter(c =>
      c.customerName.toLowerCase().includes(q) || c.phoneNumber.includes(q)
    );
  }

  openAdd() {
    this.editId = null;
    this.error = '';
    this.form = { customerName: '', phoneNumber: '', address: '' };
    this.showModal = true;
    this.cdr.detectChanges();
  }

  openEdit(c: CustomerDto) {
    this.editId = c.id;
    this.error = '';
    this.form = { customerName: c.customerName, phoneNumber: c.phoneNumber, address: c.address || '' };
    this.showModal = true;
    this.cdr.detectChanges();
  }

  save() {
    if (!this.form.customerName || !this.form.phoneNumber) {
      this.error = 'Name and phone are required';
      this.cdr.detectChanges();
      return;
    }
    this.error = '';
    this.saving = true;
    this.cdr.detectChanges();

    if (this.editId) {
      this.api.updateCustomer(this.editId, this.form).subscribe({
        next: () => { this.saving = false; this.showModal = false; this.cdr.detectChanges(); this.loadCustomers(); },
        error: (err) => { this.saving = false; this.error = this.extractError(err); this.cdr.detectChanges(); }
      });
    } else {
      this.api.createCustomer(this.form).subscribe({
        next: () => { this.saving = false; this.showModal = false; this.cdr.detectChanges(); this.loadCustomers(); },
        error: (err) => { this.saving = false; this.error = this.extractError(err); this.cdr.detectChanges(); }
      });
    }
  }

  remove(id: string) {
    if (!confirm('Delete this customer?')) return;
    this.api.deleteCustomer(id).subscribe({
      next: () => this.loadCustomers(),
      error: (err) => { this.error = 'Failed to delete customer'; this.cdr.detectChanges(); console.error(err); }
    });
  }

  closeModal() { this.showModal = false; this.error = ''; this.cdr.detectChanges(); }

  private extractError(err: any): string {
    if (typeof err?.error === 'string') return err.error;
    if (err?.status === 401) return 'Not authorized.';
    if (err?.status === 403) return 'Forbidden.';
    if (err?.status === 0) return 'Cannot connect to server.';
    return 'Operation failed.';
  }
}