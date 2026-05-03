import { Injectable, inject, signal, computed } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { Observable, tap } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AdminUser, ChangePasswordRequest, LoginRequest, LoginResponse } from '../models/auth.model';

const TOKEN_KEY = 'admin_token';
const USER_KEY = 'admin_user';

@Injectable({ providedIn: 'root' })
export class AdminAuthService {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);

  private readonly _currentUser = signal<AdminUser | null>(this.loadUserFromStorage());

  readonly currentUser = this._currentUser.asReadonly();
  readonly isAuthenticated = computed(() => {
    const user = this._currentUser();
    if (!user) return false;
    return new Date(user.expiresAt) > new Date();
  });
  readonly isAdmin = computed(() => {
    const user = this._currentUser();
    if (!user) return false;
    return user.roles.includes('Admin');
  });

  login(request: LoginRequest): Observable<LoginResponse> {
    return this.http
      .post<LoginResponse>(`${environment.apiBaseUrl}/api/v1/auth/login`, request)
      .pipe(
        tap(response => {
          const expiresAt = new Date(Date.now() + response.expiresIn * 1000).toISOString();
          const user: AdminUser = {
            email: response.email,
            fullName: response.fullName,
            roles: response.roles,
            token: response.accessToken,
            expiresAt
          };
          this._currentUser.set(user);
          localStorage.setItem(TOKEN_KEY, response.accessToken);
          localStorage.setItem(USER_KEY, JSON.stringify(user));
        })
      );
  }

  changePassword(request: ChangePasswordRequest): Observable<void> {
    return this.http.post<void>(`${environment.apiBaseUrl}/api/v1/auth/change-password`, request);
  }

  logout(): void {
    this._currentUser.set(null);
    localStorage.removeItem(TOKEN_KEY);
    localStorage.removeItem(USER_KEY);
    this.router.navigate(['/login']);
  }

  getToken(): string | null {
    return localStorage.getItem(TOKEN_KEY);
  }

  private loadUserFromStorage(): AdminUser | null {
    try {
      const raw = localStorage.getItem(USER_KEY);
      if (!raw) return null;
      const user: AdminUser = JSON.parse(raw);
      if (new Date(user.expiresAt) <= new Date()) {
        localStorage.removeItem(TOKEN_KEY);
        localStorage.removeItem(USER_KEY);
        return null;
      }
      return user;
    } catch {
      return null;
    }
  }
}
