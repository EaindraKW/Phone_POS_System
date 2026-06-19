import { Injectable, signal, PLATFORM_ID, inject } from '@angular/core';
import { isPlatformBrowser } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface User { id: string; username: string; role: string; }

@Injectable({ providedIn: 'root' })
export class AuthService {
  private _token = signal<string | null>(null);
  private _user = signal<User | null>(null);
  private platformId = inject(PLATFORM_ID);

  get token() { return this._token(); }
  get user() { return this._user(); }
  get isAuthenticated() { return !!this._token(); }

  private base = environment.api_url.replace(/\/+$/, '');

  constructor(private http: HttpClient) {
    this.restoreSession();
  }

  login(username: string, password: string): Observable<any> {
    return this.http.post<any>(`${this.base}/auth/login`, { username, password }).pipe(
      tap(res => {
        this.setSession(res.token, username);
      })
    );
  }

  register(username: string, password: string, role: string): Observable<any> {
    return this.http.post<any>(`${this.base}/auth/register`, { username, password, role });
  }

  logout() {
    this._token.set(null);
    this._user.set(null);
    if (isPlatformBrowser(this.platformId)) {
      localStorage.removeItem('token');
    }
  }

  private setSession(token: string, username?: string) {
    this._token.set(token);
    if (isPlatformBrowser(this.platformId)) {
      localStorage.setItem('token', token);
    }
    const decoded = this.decodeToken(token);
    this._user.set({
      id: decoded.sub || '',
      username: decoded['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name'] || decoded.unique_name || username || '',
      role: decoded['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'] || decoded.role || 'User'
    });
  }

  private restoreSession() {
    if (!isPlatformBrowser(this.platformId)) return;
    const token = localStorage.getItem('token');
    if (token) {
      try {
        const decoded = this.decodeToken(token);
        const exp = decoded.exp;
        if (exp && Date.now() >= exp * 1000) {
          localStorage.removeItem('token');
          return;
        }
        this.setSession(token);
      } catch {
        localStorage.removeItem('token');
      }
    }
  }

  private decodeToken(token: string): any {
    try {
      const payload = token.split('.')[1];
      return JSON.parse(atob(payload));
    } catch {
      return {};
    }
  }
}