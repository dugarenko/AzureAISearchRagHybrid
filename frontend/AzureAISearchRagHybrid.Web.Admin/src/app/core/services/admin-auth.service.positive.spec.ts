import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { provideRouter } from '@angular/router';
import { Router } from '@angular/router';
import { AdminAuthService } from './admin-auth.service';
import { environment } from '../../../environments/environment';

const TOKEN_KEY = 'admin_token';
const USER_KEY  = 'admin_user';

const makeUser = (overrides: Partial<{
  email: string; fullName: string; roles: string[];
  token: string; expiresAt: string;
}> = {}) => ({
  email: 'admin@test.com',
  fullName: 'Admin User',
  roles: ['Admin'],
  token: 'tok123',
  expiresAt: new Date(Date.now() + 3_600_000).toISOString(),
  ...overrides
});

const loginResponse = {
  accessToken: 'access-tok',
  tokenType: 'Bearer',
  expiresIn: 3600,
  userId: 1,
  email: 'admin@test.com',
  fullName: 'Admin User',
  roles: ['Admin']
};

describe('AdminAuthService - positive', () => {
  let service: AdminAuthService;
  let httpMock: HttpTestingController;
  let router: Router;

  const setup = () => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        provideRouter([])
      ]
    });
    service  = TestBed.inject(AdminAuthService);
    httpMock = TestBed.inject(HttpTestingController);
    router   = TestBed.inject(Router);
  };

  afterEach(() => {
    localStorage.clear();
    httpMock?.verify();
    TestBed.resetTestingModule();
  });

  describe('loadUserFromStorage – valid active user', () => {
    beforeEach(() => {
      const user = makeUser();
      localStorage.setItem(USER_KEY, JSON.stringify(user));
      localStorage.setItem(TOKEN_KEY, user.token);
      setup();
    });

    it('should hydrate currentUser from localStorage', () => {
      expect(service.currentUser()?.email).toBe('admin@test.com');
    });

    it('should be authenticated', () => {
      expect(service.isAuthenticated()).toBeTrue();
    });

    it('should be admin', () => {
      expect(service.isAdmin()).toBeTrue();
    });

    it('should return token via getToken()', () => {
      expect(service.getToken()).toBe('tok123');
    });
  });

  describe('login()', () => {
    beforeEach(() => { localStorage.clear(); setup(); });

    it('should POST to auth/login endpoint', () => {
      service.login({ email: 'admin@test.com', password: 'pass' }).subscribe();
      const req = httpMock.expectOne(`${environment.apiBaseUrl}/api/v1/auth/login`);
      expect(req.request.method).toBe('POST');
      req.flush(loginResponse);
    });

    it('should send email and password in the request body', () => {
      service.login({ email: 'admin@test.com', password: 'pass' }).subscribe();
      const req = httpMock.expectOne(`${environment.apiBaseUrl}/api/v1/auth/login`);
      expect(req.request.body).toEqual({ email: 'admin@test.com', password: 'pass' });
      req.flush(loginResponse);
    });

    it('should store access token in localStorage', () => {
      service.login({ email: 'admin@test.com', password: 'pass' }).subscribe();
      httpMock.expectOne(`${environment.apiBaseUrl}/api/v1/auth/login`).flush(loginResponse);
      expect(localStorage.getItem(TOKEN_KEY)).toBe('access-tok');
    });

    it('should store user JSON in localStorage', () => {
      service.login({ email: 'admin@test.com', password: 'pass' }).subscribe();
      httpMock.expectOne(`${environment.apiBaseUrl}/api/v1/auth/login`).flush(loginResponse);
      const stored = JSON.parse(localStorage.getItem(USER_KEY)!);
      expect(stored.email).toBe('admin@test.com');
      expect(stored.fullName).toBe('Admin User');
    });

    it('should set currentUser signal after login', () => {
      service.login({ email: 'admin@test.com', password: 'pass' }).subscribe();
      httpMock.expectOne(`${environment.apiBaseUrl}/api/v1/auth/login`).flush(loginResponse);
      expect(service.currentUser()?.email).toBe('admin@test.com');
    });

    it('should set isAuthenticated to true after login', () => {
      service.login({ email: 'admin@test.com', password: 'pass' }).subscribe();
      httpMock.expectOne(`${environment.apiBaseUrl}/api/v1/auth/login`).flush(loginResponse);
      expect(service.isAuthenticated()).toBeTrue();
    });

    it('should set isAdmin to true when response contains Admin role', () => {
      service.login({ email: 'admin@test.com', password: 'pass' }).subscribe();
      httpMock.expectOne(`${environment.apiBaseUrl}/api/v1/auth/login`).flush(loginResponse);
      expect(service.isAdmin()).toBeTrue();
    });

    it('should compute expiresAt based on expiresIn', () => {
      const before = Date.now();
      service.login({ email: 'admin@test.com', password: 'pass' }).subscribe();
      httpMock.expectOne(`${environment.apiBaseUrl}/api/v1/auth/login`).flush(loginResponse);
      const after = Date.now();
      const expiresAt = new Date(service.currentUser()!.expiresAt).getTime();
      expect(expiresAt).toBeGreaterThanOrEqual(before + 3_600_000 - 100);
      expect(expiresAt).toBeLessThanOrEqual(after  + 3_600_000 + 100);
    });
  });

  describe('logout()', () => {
    beforeEach(() => {
      const user = makeUser();
      localStorage.setItem(USER_KEY, JSON.stringify(user));
      localStorage.setItem(TOKEN_KEY, user.token);
      setup();
    });

    it('should clear currentUser signal', () => {
      service.logout();
      expect(service.currentUser()).toBeNull();
    });

    it('should set isAuthenticated to false', () => {
      service.logout();
      expect(service.isAuthenticated()).toBeFalse();
    });

    it('should remove access token from localStorage', () => {
      service.logout();
      expect(localStorage.getItem(TOKEN_KEY)).toBeNull();
    });

    it('should remove user JSON from localStorage', () => {
      service.logout();
      expect(localStorage.getItem(USER_KEY)).toBeNull();
    });

    it('should navigate to /login', () => {
      const navSpy = spyOn(router, 'navigate');
      service.logout();
      expect(navSpy).toHaveBeenCalledWith(['/login']);
    });
  });

  describe('getToken()', () => {
    beforeEach(() => { localStorage.clear(); setup(); });

    it('should return the token stored in localStorage', () => {
      localStorage.setItem(TOKEN_KEY, 'my-token');
      expect(service.getToken()).toBe('my-token');
    });
  });

  describe('changePassword()', () => {
    beforeEach(() => { localStorage.clear(); setup(); });

    it('should POST to /api/v1/auth/change-password', () => {
      service.changePassword({ currentPassword: 'OldPass1', newPassword: 'NewPass1' }).subscribe();
      const req = httpMock.expectOne(`${environment.apiBaseUrl}/api/v1/auth/change-password`);
      expect(req.request.method).toBe('POST');
      req.flush(null);
    });

    it('should send currentPassword and newPassword in body', () => {
      service.changePassword({ currentPassword: 'OldPass1', newPassword: 'NewPass1' }).subscribe();
      const req = httpMock.expectOne(`${environment.apiBaseUrl}/api/v1/auth/change-password`);
      expect(req.request.body).toEqual({ currentPassword: 'OldPass1', newPassword: 'NewPass1' });
      req.flush(null);
    });

    it('should complete without error on 204 response', (done) => {
      let completed = false;
      service.changePassword({ currentPassword: 'OldPass1', newPassword: 'NewPass1' }).subscribe({
        next: () => { completed = true; done(); },
        error: () => fail('expected success')
      });
      httpMock.expectOne(`${environment.apiBaseUrl}/api/v1/auth/change-password`).flush(null);
      expect(completed).toBeTrue();
    });
  });
});
