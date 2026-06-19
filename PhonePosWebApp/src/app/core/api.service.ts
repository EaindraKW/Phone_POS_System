import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';

export interface ProductDto {
  id: string;
  productCode: string;
  productName: string;
  brand: string;
  model: string;
  color: string | null;
  ram: string | null;
  storage: string | null;
  purchasePrice: number;
  salePrice: number;
  stockQuantity: number;
}

export interface CustomerDto {
  id: string;
  customerName: string;
  phoneNumber: string;
  address: string | null;
  createdAt: string;
}

export interface DashboardDto {
  todaySalesAmount: number;
  monthlySalesAmount: number;
  totalProducts: number;
  totalCustomers: number;
  lowStockProducts: LowStockProductDto[];
}

export interface LowStockProductDto {
  id: string;
  productCode: string;
  productName: string;
  stockQuantity: number;
}

export interface DailyReportDto {
  date: string;
  totalRevenue: number;
  totalTax: number;
  totalDiscount: number;
  transactionCount: number;
  sales: DailySaleItemDto[];
}

export interface DailySaleItemDto {
  saleId: string;
  invoiceNumber: string;
  customerName: string;
  saleDate: string;
  totalAmount: number;
  paymentMethod: string;
}

export interface MonthlyReportDto {
  year: number;
  month: number;
  revenue: number;
  transactionCount: number;
  totalQuantitySold: number;
  topSelling: TopSellingDto[];
}

export interface TopSellingDto {
  productId: string;
  productName: string;
  quantity: number;
  revenue: number;
}

@Injectable({ providedIn: 'root' })
export class ApiService {
  private base = environment.api_url.replace(/\/+$/, '');

  constructor(private http: HttpClient) {}

  getProducts(query?: string): Observable<ProductDto[]> {
    const q = query ? `?search=${encodeURIComponent(query)}` : '';
    return this.http.get<ProductDto[]>(`${this.base}/products${q}`);
  }

  getProduct(id: string): Observable<ProductDto> {
    return this.http.get<ProductDto>(`${this.base}/products/${id}`);
  }

  createProduct(payload: any): Observable<any> {
    return this.http.post(`${this.base}/products`, payload);
  }

  updateProduct(id: string, payload: any): Observable<any> {
    return this.http.put(`${this.base}/products/${encodeURIComponent(id)}`, payload, { responseType: 'text' });
  }

  deleteProduct(id: string): Observable<any> {
    return this.http.delete(`${this.base}/products/${encodeURIComponent(id)}`, { responseType: 'text' });
  }

  getCustomers(query?: string): Observable<CustomerDto[]> {
    const q = query ? `?search=${encodeURIComponent(query)}` : '';
    return this.http.get<CustomerDto[]>(`${this.base}/customers${q}`);
  }

  createCustomer(payload: any): Observable<any> {
    return this.http.post(`${this.base}/customers`, payload);
  }

  updateCustomer(id: string, payload: any): Observable<any> {
    return this.http.put(`${this.base}/customers/${encodeURIComponent(id)}`, payload, { responseType: 'text' });
  }

  deleteCustomer(id: string): Observable<any> {
    return this.http.delete(`${this.base}/customers/${encodeURIComponent(id)}`, { responseType: 'text' });
  }

  createSale(payload: any): Observable<{ saleId: string; invoiceNumber: string }> {
    return this.http.post<{ saleId: string; invoiceNumber: string }>(`${this.base}/sales`, payload);
  }

  getSalesHistory(from?: string, to?: string, limit?: number): Observable<any[]> {
    let q = '?limit=100';
    if (from) q += `&from=${encodeURIComponent(from)}`;
    if (to) q += `&to=${encodeURIComponent(to)}`;
    return this.http.get<any[]>(`${this.base}/sales/history${q}`);
  }

  getSaleById(id: string): Observable<any> {
    return this.http.get<any>(`${this.base}/sales/${id}`);
  }

  dailyReport(date: string): Observable<DailyReportDto> {
    return this.http.get<DailyReportDto>(`${this.base}/sales/daily?date=${encodeURIComponent(date)}`);
  }

  monthlyReport(year: number, month: number): Observable<MonthlyReportDto> {
    return this.http.get<MonthlyReportDto>(`${this.base}/sales/monthly?year=${year}&month=${month}`);
  }

  getDashboard(): Observable<DashboardDto> {
    return this.http.get<DashboardDto>(`${this.base}/dashboard`);
  }

  getUsers(): Observable<any[]> {
    return this.http.get<any[]>(`${this.base}/users`);
  }

  createUser(payload: { username: string; password: string; role: string }): Observable<any> {
    return this.http.post<any>(`${this.base}/users`, payload);
  }

  updateUser(id: string, payload: { username?: string; role?: string }): Observable<any> {
    return this.http.put(`${this.base}/users/${encodeURIComponent(id)}`, payload, { responseType: 'text' });
  }

  deleteUser(id: string): Observable<any> {
    return this.http.delete(`${this.base}/users/${encodeURIComponent(id)}`, { responseType: 'text' });
  }
}