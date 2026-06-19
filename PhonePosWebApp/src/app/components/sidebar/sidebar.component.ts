import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { AuthService } from '../../core/auth.service';

interface NavItem { path: string; label: string; icon: string; roles: string[]; }

@Component({
  selector: 'app-sidebar',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './sidebar.component.html'
})
export class SidebarComponent {
  navItems: NavItem[] = [
    { path: '', label: 'Dashboard', icon: '📊', roles: ['Admin', 'Sale', 'Customer'] },
    { path: 'pos', label: 'POS', icon: '🛒', roles: ['Admin', 'Sale'] },
    { path: 'products', label: 'Products', icon: '📱', roles: ['Admin'] },
    { path: 'customers', label: 'Customers', icon: '👥', roles: ['Admin', 'Sale'] },
    { path: 'sales-history', label: 'Sales History', icon: '📋', roles: ['Admin', 'Sale'] },
    { path: 'daily-report', label: 'Daily Report', icon: '📅', roles: ['Admin', 'Sale'] },
    { path: 'monthly-report', label: 'Monthly Report', icon: '📈', roles: ['Admin', 'Sale'] },
    { path: 'admin', label: 'User Management', icon: '⚙️', roles: ['Admin'] },
  ];

  constructor(public auth: AuthService, private router: Router) {}

  get userName(): string { return this.auth.user?.username ?? 'Guest'; }
  get userRole(): string { return this.auth.user?.role ?? ''; }

  get visibleNav(): NavItem[] {
    const role = this.userRole;
    return this.navItems.filter(item => item.roles.includes(role));
  }

  navigateTo(path: string) { this.router.navigate(['/' + path]); }

  logout() {
    this.auth.logout();
    this.router.navigate(['/login']);
  }

  isActive(path: string): boolean {
    const url = this.router.url;
    if (path === '') return url === '/' || url.startsWith('/?');
    return url.startsWith('/' + path);
  }
}