import { Routes } from '@angular/router';
import { AuthGuard } from '../../core/guards/auth.guard';

export const adminRoutes: Routes = [
  { path: '', redirectTo: 'users', pathMatch: 'full' },
  { path: 'users', loadComponent: () => import('./user-management.component').then(m => m.UserManagementComponent), canActivate: [AuthGuard], data: { roles: ['Admin'] } }
];

export default adminRoutes;
