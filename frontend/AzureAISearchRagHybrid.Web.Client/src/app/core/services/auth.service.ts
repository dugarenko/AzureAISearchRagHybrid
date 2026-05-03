import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap, catchError, throwError } from 'rxjs';
import { Router } from '@angular/router';
import { environment } from '../../../environments/environment';
import { ChangePasswordRequest, LoginRequest, LoginResponse, RegisterRequest, RegisterResponse } from '../models/auth.model';
import { authStore } from '../store/auth.store';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);
  private readonly apiUrl = `${environment.apiBaseUrl}/api/v1/auth`;

  register(request: RegisterRequest): Observable<RegisterResponse> {
    return this.http.post<RegisterResponse>(`${this.apiUrl}/register`, request).pipe(
      catchError((err) => {
        const message =
          err?.error?.detail ??
          err?.error?.message ??
          err?.error?.title;
        return throwError(() => new Error(message ?? ''));
      })
    );
  }

  activateAccount(token: string): Observable<void> {
    return this.http.post<void>(`${this.apiUrl}/activate`, { token }).pipe(
      catchError((err) => {
        const message =
          err?.error?.detail ??
          err?.error?.message ??
          err?.error?.title;
        return throwError(() => new Error(message ?? ''));
      })
    );
  }

  login(request: LoginRequest): Observable<LoginResponse> {
    return this.http.post<LoginResponse>(`${this.apiUrl}/login`, request).pipe(
      tap((response) => this.saveAuthData(response)),
      catchError((err) => {
        const message =
          err?.error?.detail ??
          err?.error?.message ??
          err?.error?.title;
        return throwError(() => new Error(message ?? ''));
      })
    );
  }

  changePassword(request: ChangePasswordRequest): Observable<void> {
    return this.http.post<void>(`${this.apiUrl}/change-password`, request).pipe(
      catchError((err) => {
        const message =
          err?.error?.detail ??
          err?.error?.errors?.['CurrentPassword']?.[0] ??
          err?.error?.message ??
          err?.error?.title;
        return throwError(() => new Error(message ?? ''));
      })
    );
  }

  logout(): Observable<void> {
    return this.http
      .post<void>(`${this.apiUrl}/logout`, {})
      .pipe(
        tap(() => this.clearAuthData()),
        catchError(() => {
          this.clearAuthData();
          return throwError(() => new Error(''));
        })
      );
  }

  refreshToken(): Observable<LoginResponse> {
    const refreshToken = authStore.getStoredRefreshToken();
    return this.http
      .post<LoginResponse>(`${this.apiUrl}/refresh`, { refreshToken })
      .pipe(tap((response) => this.saveAuthData(response)));
  }

  getStoredToken(): string | null {
    return authStore.accessToken();
  }

  isAuthenticated(): boolean {
    return authStore.isAuthenticated();
  }

  hasRole(role: string): boolean {
    return authStore.hasRole(role);
  }

  saveAuthData(response: LoginResponse): void {
    authStore.setAuthenticated({
      accessToken: response.accessToken,
      refreshToken: response.refreshToken,
      userId: response.userId,
      email: response.email,
      roles: response.roles
    });
  }

  clearAuthData(): void {
    authStore.clearAuthentication();
  }

  navigateToLogin(): void {
    this.router.navigate(['/login']);
  }
}
