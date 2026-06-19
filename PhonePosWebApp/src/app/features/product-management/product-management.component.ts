import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService, ProductDto } from '../../core/api.service';

@Component({
  selector: 'app-product-management',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './product-management.component.html'
})
export class ProductManagementComponent implements OnInit {
  products: ProductDto[] = [];
  filtered: ProductDto[] = [];
  search = '';
  loading = false;
  saving = false;
  error = '';
  showModal = false;
  editId: string | null = null;

  form = { productCode: '', productName: '', brand: '', model: '', color: '', ram: '', storage: '', purchasePrice: 0, salePrice: 0, stockQuantity: 0 };

  constructor(private api: ApiService, private cdr: ChangeDetectorRef) {}

  ngOnInit(): void {
    this.loadProducts();
  }

  loadProducts() {
    this.loading = true;
    this.api.getProducts().subscribe({
      next: (data) => {
        this.products = data;
        this.filterProducts();
        this.loading = false;
        this.cdr.detectChanges();
      },
      error: (err) => {
        this.error = 'Failed to load products';
        this.loading = false;
        this.cdr.detectChanges();
        console.error('Load products error:', err);
      }
    });
  }

  filterProducts() {
    const q = this.search.toLowerCase();
    this.filtered = this.products.filter(p =>
      p.productCode.toLowerCase().includes(q) ||
      p.productName.toLowerCase().includes(q) ||
      p.brand.toLowerCase().includes(q) ||
      p.model.toLowerCase().includes(q)
    );
  }

  openAdd() {
    this.editId = null;
    this.error = '';
    this.form = { productCode: '', productName: '', brand: '', model: '', color: '', ram: '', storage: '', purchasePrice: 0, salePrice: 0, stockQuantity: 0 };
    this.showModal = true;
    this.cdr.detectChanges();
  }

  openEdit(p: ProductDto) {
    this.editId = p.id;
    this.error = '';
    this.form = {
      productCode: p.productCode, productName: p.productName, brand: p.brand, model: p.model,
      color: p.color || '', ram: p.ram || '', storage: p.storage || '',
      purchasePrice: p.purchasePrice, salePrice: p.salePrice, stockQuantity: p.stockQuantity
    };
    this.showModal = true;
    this.cdr.detectChanges();
  }

  save() {
    if (!this.form.productCode || !this.form.productName || !this.form.brand || !this.form.model) {
      this.error = 'Please fill in all required fields (Code, Name, Brand, Model)';
      this.cdr.detectChanges();
      return;
    }
    this.error = '';
    this.saving = true;
    this.cdr.detectChanges();

    const payload = {
      productCode: this.form.productCode,
      productName: this.form.productName,
      brand: this.form.brand,
      model: this.form.model,
      color: this.form.color || null,
      ram: this.form.ram || null,
      storage: this.form.storage || null,
      purchasePrice: Number(this.form.purchasePrice) || 0,
      salePrice: Number(this.form.salePrice) || 0,
      stockQuantity: Number(this.form.stockQuantity) || 0
    };

    if (this.editId) {
      this.api.updateProduct(this.editId, payload).subscribe({
        next: () => {
          this.saving = false;
          this.showModal = false;
          this.cdr.detectChanges();
          this.loadProducts();
        },
        error: (err) => {
          this.saving = false;
          this.error = this.extractError(err);
          this.cdr.detectChanges();
        }
      });
    } else {
      this.api.createProduct(payload).subscribe({
        next: () => {
          this.saving = false;
          this.showModal = false;
          this.cdr.detectChanges();
          this.loadProducts();
        },
        error: (err) => {
          this.saving = false;
          this.error = this.extractError(err);
          this.cdr.detectChanges();
        }
      });
    }
  }

  remove(id: string) {
    if (!confirm('Delete this product?')) return;
    this.api.deleteProduct(id).subscribe({
      next: () => this.loadProducts(),
      error: (err) => { this.error = 'Failed to delete product'; this.cdr.detectChanges(); console.error(err); }
    });
  }

  closeModal() {
    this.showModal = false;
    this.error = '';
    this.cdr.detectChanges();
  }

  private extractError(err: any): string {
    if (typeof err?.error === 'string') return err.error;
    if (err?.error?.title) return err.error.title;
    if (err?.status === 401) return 'Not authorized. Please log in as Admin.';
    if (err?.status === 403) return 'Forbidden. Admin role required.';
    if (err?.status === 0) return 'Cannot connect to server.';
    if (err?.message) return err.message;
    return 'Operation failed.';
  }
}