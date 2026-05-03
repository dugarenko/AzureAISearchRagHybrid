import { HttpInterceptorFn, HttpErrorResponse, HttpRequest, HttpHandlerFn, HttpEvent } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { BehaviorSubject, catchError, filter, switchMap, take, throwError, Observable } from 'rxjs';
import { AuthService } from '../services/auth.service';
import { LoginResponse } from '../models/auth.model';
import { authStore } from '../store/auth.store';

// Wspó³dzielony stan odœwie¿ania — zapobiega równoleg³ym requestom refresh
let isRefreshing = false;
const refreshTokenSubject = new BehaviorSubject<string | null>(null);

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const authService = inject(AuthService);
  const router = inject(Router);

  const token = authService.getStoredToken();

  const authReq = token ? addAuthHeader(req, token) : req;

  return next(authReq).pipe(
    catchError((error: HttpErrorResponse) => {
      if (error.status !== 401) {
        return throwError(() => error);
      }

      // Nie próbuj odœwie¿aæ tokenu jeœli sam request dotyczy auth
      const isAuthRequest = req.url.includes('/api/v1/auth/');
      if (isAuthRequest) {
        authService.clearAuthData();
        router.navigate(['/login']);
        return throwError(() => error);
      }

      // Brak refresh tokenu – wyloguj natychmiast
      const refreshToken = authStore.getStoredRefreshToken();
      if (!refreshToken) {
        authService.clearAuthData();
        router.navigate(['/login']);
        return throwError(() => error);
      }

      return handle401WithRefresh(req, next, authService, router);
    })
  );
};

function addAuthHeader(req: HttpRequest<unknown>, token: string): HttpRequest<unknown> {
  return req.clone({ setHeaders: { Authorization: `Bearer ${token}` } });
}

function handle401WithRefresh(
  req: HttpRequest<unknown>,
  next: HttpHandlerFn,
  authService: AuthService,
  router: Router
): Observable<HttpEvent<unknown>> {
  if (isRefreshing) {
    // Czekaj a¿ trwaj¹ce odœwie¿enie siê zakoñczy, potem ponów request
    return refreshTokenSubject.pipe(
      filter(token => token !== null),
      take(1),
      switchMap(token => next(addAuthHeader(req, token!)))
    );
  }

  isRefreshing = true;
  refreshTokenSubject.next(null);

  return authService.refreshToken().pipe(
    switchMap((response: LoginResponse) => {
      isRefreshing = false;
      refreshTokenSubject.next(response.accessToken);
      return next(addAuthHeader(req, response.accessToken));
    }),
    catchError(refreshError => {
      isRefreshing = false;
      refreshTokenSubject.next(null);
      authService.clearAuthData();
      router.navigate(['/login']);
      return throwError(() => refreshError);
    })
  );
}
