import { Injectable } from '@angular/core';
import { CanActivate, ActivatedRouteSnapshot, RouterStateSnapshot, Router } from '@angular/router';
import { AuthService } from '../services/auth.service';

@Injectable({ providedIn: 'root' })
export class AuthGuard implements CanActivate {
  constructor(private auth: AuthService, private router: Router) {}
  canActivate(route: ActivatedRouteSnapshot, state: RouterStateSnapshot) {
    const roles = route.data['roles'] as string[] | undefined;
    const user = this.auth.user;
    if (!user) {
      this.router.navigate(['/login']);
      return false;
    }
    if (!roles || roles.includes(user.role)) return true;
    this.router.navigate(['/']);
    return false;
  }
}