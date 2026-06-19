import { Routes } from '@angular/router';
import { AuthGuard } from './core/guards/auth.guard';

export const routes: Routes = [
  { path: 'login', loadComponent: () => import('./features/login/login.component').then(m => m.LoginComponent) },
  {
    path: '',
    loadComponent: () => import('./shell/shell.component').then(m => m.ShellComponent),
    canActivate: [AuthGuard],
    children: [
      { path: '', loadComponent: () => import('./features/dashboard/dashboard.component').then(m => m.DashboardComponent), canActivate: [AuthGuard] },
      { path: 'pos', loadComponent: () => import('./features/sale/pos.component').then(m => m.PosComponent), canActivate: [AuthGuard], data: { roles: ['Admin', 'Sale'] } },
      { path: 'products', loadComponent: () => import('./features/product-management/product-management.component').then(m => m.ProductManagementComponent), canActivate: [AuthGuard], data: { roles: ['Admin'] } },
      { path: 'customers', loadComponent: () => import('./features/customer-management/customer-management.component').then(m => m.CustomerManagementComponent), canActivate: [AuthGuard], data: { roles: ['Admin', 'Sale'] } },
      { path: 'sales-history', loadComponent: () => import('./features/sales-history/sales-history.component').then(m => m.SalesHistoryComponent), canActivate: [AuthGuard], data: { roles: ['Admin', 'Sale'] } },
      { path: 'daily-report', loadComponent: () => import('./features/daily-report/daily-report.component').then(m => m.DailyReportComponent), canActivate: [AuthGuard], data: { roles: ['Admin', 'Sale'] } },
      { path: 'monthly-report', loadComponent: () => import('./features/monthly-report/monthly-report.component').then(m => m.MonthlyReportComponent), canActivate: [AuthGuard], data: { roles: ['Admin', 'Sale'] } },
      { path: 'admin', canActivate: [AuthGuard], data: { roles: ['Admin'] }, loadChildren: () => import('./features/admin/admin.routes').then(m => m.adminRoutes) }
    ]
  },
  { path: '**', redirectTo: '' }
];