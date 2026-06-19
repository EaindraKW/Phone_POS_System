import { Component, OnInit, ChangeDetectorRef, PLATFORM_ID, inject } from '@angular/core';
import { isPlatformBrowser } from '@angular/common';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService, ProductDto, CustomerDto } from '../../core/api.service';
import { AuthService } from '../../core/auth.service';

interface CartItem { product: ProductDto; qty: number; }

@Component({
  selector: 'app-pos',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './pos.component.html'
})
export class PosComponent implements OnInit {
  products: ProductDto[] = [];
  filtered: ProductDto[] = [];
  customers: CustomerDto[] = [];
  cart: CartItem[] = [];

  search = '';
  brandFilter = 'All';
  brands: string[] = ['All'];
  selectedCustomerId: string | null = null;
  discountAmount = 0;
  paymentMethod = 'Cash';
  showInvoice = false;
  invoiceData: any = null;
  errorMsg = '';
  private platformId = inject(PLATFORM_ID);

  constructor(private api: ApiService, public auth: AuthService, private cdr: ChangeDetectorRef) {}

  ngOnInit(): void {
    if (isPlatformBrowser(this.platformId)) {
      this.loadProducts();
      this.loadCustomers();
    }
  }

  private loadProducts(query?: string) {
    this.api.getProducts(query).subscribe(data => {
      this.products = data;
      this.brands = ['All', ...Array.from(new Set(data.map(p => p.brand)))];
      this.applyFilters();
      this.cdr.detectChanges();
    });
  }

  private loadCustomers() {
    this.api.getCustomers().subscribe(data => {
      this.customers = data;
      this.cdr.detectChanges();
    });
  }

  applyFilters() {
    this.filtered = this.products.filter(p =>
      (this.brandFilter === 'All' || p.brand === this.brandFilter) &&
      (!this.search || p.productName.toLowerCase().includes(this.search.toLowerCase()) || p.productCode.toLowerCase().includes(this.search.toLowerCase()))
    );
  }

  addToCart(p: ProductDto) {
    const existing = this.cart.find(c => c.product.id === p.id);
    if (existing) {
      if (existing.qty >= p.stockQuantity) return;
      existing.qty++;
    } else {
      this.cart.push({ product: p, qty: 1 });
    }
  }

  removeFromCart(id: string) { this.cart = this.cart.filter(c => c.product.id !== id); }

  updateQty(id: string, qty: number) {
    const item = this.cart.find(c => c.product.id === id);
    if (!item) return;
    const max = item.product.stockQuantity;
    item.qty = Math.max(1, Math.min(Math.floor(qty), max));
  }

  get subtotal() { return this.cart.reduce((s, i) => s + i.product.salePrice * i.qty, 0); }
  get tax() { return +((this.subtotal - this.discountAmount) * 0.12).toFixed(2); }
  get total() { return +(this.subtotal - this.discountAmount + this.tax).toFixed(2); }

  processSale() {
    if (this.cart.length === 0) return;
    this.errorMsg = '';
    const payload = {
      customerId: this.selectedCustomerId || null,
      saleAgentId: this.auth.user?.id || '',
      discountAmount: this.discountAmount,
      paymentMethod: this.paymentMethod,
      items: this.cart.map(c => ({ productId: c.product.id, quantity: c.qty, unitPrice: c.product.salePrice }))
    };
    this.api.createSale(payload).subscribe({
      next: (res) => {
        this.api.getSaleById(res.saleId).subscribe(sale => {
          this.invoiceData = sale;
          this.showInvoice = true;
          this.cdr.detectChanges();
        });
        this.cart = [];
        this.discountAmount = 0;
        this.loadProducts();
      },
      error: (err) => {
        this.errorMsg = typeof err?.error === 'string' ? err.error : 'Sale failed. Check stock availability.';
        this.cdr.detectChanges();
      }
    });
  }

  closeInvoice() { this.showInvoice = false; this.invoiceData = null; this.cdr.detectChanges(); }
  printInvoice() { if (typeof window !== 'undefined') window.print(); }
}