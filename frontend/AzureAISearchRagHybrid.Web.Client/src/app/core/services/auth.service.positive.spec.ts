import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { Router } from '@angular/router';
import { AuthService } from './auth.service';
import { authStore } from '../store/auth.store';
import { environment } from '../../../environments/environment';

const API_URL = `${environment.apiBaseUrl}/api/v1/auth`;

describe('AuthService - positive', () => {
  let service: AuthService;
  let httpMock: HttpTestingController;
  let routerSpy: jasmine.SpyObj<Router>;

  beforeEach(() => {
    localStorage.clear();
    authStore.clearAuthentication();

    routerSpy = jasmine.createSpyObj('Router', ['navigate']);

    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: Router, useValue: routerSpy }
      ]
    });

    service = TestBed.inject(AuthService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
    localStorage.clear();
    authStore.clearAuthentication();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  describe('login()', () => {
    const request = { email: 'user@test.com', password: 'haslo123' };
    const response = {
      accessToken: 'access-token',
      refreshToken: 'refresh-token',
      expiresIn: 3600,
      userId: 1,
      email: 'user@test.com',
      roles: ['User']
    };

    it('should POST to /auth/login', () => {
      service.login(request).subscribe();
      const req = httpMock.expectOne(`${API_URL}/login`);
      expect(req.request.method).toBe('POST');
      expect(req.request.body).toEqual(request);
      req.flush(response);
    });

    it('should save auth data in store on success', () => {
      service.login(request).subscribe();
      httpMock.expectOne(`${API_URL}/login`).flush(response);
      expect(authStore.isAuthenticated()).toBeTrue();
      expect(authStore.accessToken()).toBe('access-token');
      expect(authStore.email()).toBe('user@test.com');
    });
  });

  describe('logout()', () => {
    beforeEach(() => {
      authStore.setAuthenticated({
        accessToken: 'tok', refreshToken: 'ref',
        userId: 1, email: 'a@a.com', roles: []
      });
    });

    it('should POST to /auth/logout', () => {
      service.logout().subscribe();
      const req = httpMock.expectOne(`${API_URL}/logout`);
      expect(req.request.method).toBe('POST');
      req.flush(null);
    });

    it('should clear auth data on success', () => {
      service.logout().subscribe();
      httpMock.expectOne(`${API_URL}/logout`).flush(null);
      expect(authStore.isAuthenticated()).toBeFalse();
    });
  });

  describe('register()', () => {
    const request = {
      email: 'new@test.com', password: 'pass123',
      firstName: 'Jan', lastName: 'Kowalski'
    };

    it('should POST to /auth/register', () => {
      service.register(request).subscribe();
      const req = httpMock.expectOne(`${API_URL}/register`);
      expect(req.request.method).toBe('POST');
      expect(req.request.body).toEqual(request);
      req.flush({ email: 'new@test.com', message: 'Activation email sent' });
    });
  });

  describe('activateAccount()', () => {
    it('should POST to /auth/activate with token', () => {
      service.activateAccount('activation-token-123').subscribe();
      const req = httpMock.expectOne(`${API_URL}/activate`);
      expect(req.request.method).toBe('POST');
      expect(req.request.body).toEqual({ token: 'activation-token-123' });
      req.flush(null);
    });
  });

  describe('refreshToken()', () => {
    it('should POST to /auth/refresh with stored refresh token', () => {
      authStore.setAuthenticated({
        accessToken: 'old-token', refreshToken: 'refresh-token-xyz',
        userId: 1, email: 'a@a.com', roles: []
      });
      service.refreshToken().subscribe();
      const req = httpMock.expectOne(`${API_URL}/refresh`);
      expect(req.request.method).toBe('POST');
      expect(req.request.body).toEqual({ refreshToken: 'refresh-token-xyz' });
      req.flush({
        accessToken: 'new-token', refreshToken: 'new-refresh',
        expiresIn: 3600, userId: 1, email: 'a@a.com', roles: []
      });
    });

    it('should save new auth data after refresh', () => {
      authStore.setAuthenticated({
        accessToken: 'old', refreshToken: 'ref', userId: 1, email: 'a@a.com', roles: []
      });
      service.refreshToken().subscribe();
      httpMock.expectOne(`${API_URL}/refresh`).flush({
        accessToken: 'new-access', refreshToken: 'new-refresh',
        expiresIn: 3600, userId: 1, email: 'a@a.com', roles: []
      });
      expect(authStore.accessToken()).toBe('new-access');
    });
  });

  describe('getStoredToken()', () => {
    it('should return access token when authenticated', () => {
      authStore.setAuthenticated({
        accessToken: 'stored-token', refreshToken: 'ref',
        userId: 1, email: 'a@a.com', roles: []
      });
      expect(service.getStoredToken()).toBe('stored-token');
    });
  });

  describe('isAuthenticated()', () => {
    it('should return true after storing auth data', () => {
      authStore.setAuthenticated({
        accessToken: 'tok', refreshToken: 'ref',
        userId: 1, email: 'a@a.com', roles: []
      });
      expect(service.isAuthenticated()).toBeTrue();
    });
  });

  describe('hasRole()', () => {
    beforeEach(() => {
      authStore.setAuthenticated({
        accessToken: 'tok', refreshToken: 'ref',
        userId: 1, email: 'a@a.com', roles: ['Admin', 'User']
      });
    });

    it('should return true for a role the user has', () => {
      expect(service.hasRole('Admin')).toBeTrue();
    });
  });

  describe('navigateToLogin()', () => {
    it('should navigate to /login', () => {
      service.navigateToLogin();
      expect(routerSpy.navigate).toHaveBeenCalledWith(['/login']);
    });
  });

  describe('changePassword()', () => {
    it('should POST to /auth/change-password', () => {
      service.changePassword({ currentPassword: 'OldPass1', newPassword: 'NewPass1' }).subscribe();
      const req = httpMock.expectOne(`${API_URL}/change-password`);
      expect(req.request.method).toBe('POST');
      expect(req.request.body).toEqual({ currentPassword: 'OldPass1', newPassword: 'NewPass1' });
      req.flush(null);
    });

    it('should complete without error on 204 response', (done) => {
      let completed = false;
      service.changePassword({ currentPassword: 'OldPass1', newPassword: 'NewPass1' }).subscribe({
        next: () => { completed = true; done(); },
        error: () => fail('expected success')
      });
      httpMock.expectOne(`${API_URL}/change-password`).flush(null);
      expect(completed).toBeTrue();
    });
  });
});
