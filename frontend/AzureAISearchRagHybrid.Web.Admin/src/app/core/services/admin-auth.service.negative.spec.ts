import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { provideRouter } from '@angular/router';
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

describe('AdminAuthService - negative', () => {
  let service: AdminAuthService;
  let httpMock: HttpTestingController;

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
  };

  afterEach(() => {
    localStorage.clear();
    httpMock?.verify();
    TestBed.resetTestingModule();
  });

  describe('initial state (empty localStorage)', () => {
    beforeEach(() => { localStorage.clear(); setup(); });

    it('should have null currentUser', () => {
      expect(service.currentUser()).toBeNull();
    });

    it('should not be authenticated', () => {
      expect(service.isAuthenticated()).toBeFalse();
    });

    it('should not be admin', () => {
      expect(service.isAdmin()).toBeFalse();
    });

    it('getToken() should return null', () => {
      expect(service.getToken()).toBeNull();
    });
  });

  describe('loadUserFromStorage – expired token', () => {
    beforeEach(() => {
      const expired = makeUser({ expiresAt: new Date(Date.now() - 1000).toISOString() });
      localStorage.setItem(USER_KEY, JSON.stringify(expired));
      localStorage.setItem(TOKEN_KEY, 'old-token');
      setup();
    });

    it('should return null for expired user', () => {
      expect(service.currentUser()).toBeNull();
    });

    it('should clear token from localStorage on expired user', () => {
      expect(localStorage.getItem(TOKEN_KEY)).toBeNull();
    });

    it('should clear user from localStorage on expired user', () => {
      expect(localStorage.getItem(USER_KEY)).toBeNull();
    });
  });

  describe('loadUserFromStorage – malformed JSON', () => {
    beforeEach(() => {
      localStorage.setItem(USER_KEY, 'not-valid{{json');
      setup();
    });

    it('should return null on JSON parse error', () => {
      expect(service.currentUser()).toBeNull();
    });

    it('should not throw', () => {
      expect(() => service.currentUser()).not.toThrow();
    });
  });

  describe('isAdmin – user without Admin role', () => {
    beforeEach(() => {
      const user = makeUser({ roles: ['User'] });
      localStorage.setItem(USER_KEY, JSON.stringify(user));
      localStorage.setItem(TOKEN_KEY, user.token);
      setup();
    });

    it('should return false when roles do not include Admin', () => {
      expect(service.isAdmin()).toBeFalse();
    });
  });

  describe('login()', () => {
    beforeEach(() => { localStorage.clear(); setup(); });

    it('should set isAdmin to false when response lacks Admin role', () => {
      service.login({ email: 'user@test.com', password: 'pass' }).subscribe();
      httpMock.expectOne(`${environment.apiBaseUrl}/api/v1/auth/login`)
        .flush({ ...loginResponse, roles: ['User'] });
      expect(service.isAdmin()).toBeFalse();
    });
  });

  describe('getToken()', () => {
    beforeEach(() => { localStorage.clear(); setup(); });

    it('should return null when no token stored', () => {
      expect(service.getToken()).toBeNull();
    });
  });

  describe('changePassword()', () => {
    beforeEach(() => { localStorage.clear(); setup(); });

    it('should propagate error on HTTP failure', (done) => {
      service.changePassword({ currentPassword: 'wrong', newPassword: 'NewPass1' }).subscribe({
        error: (err) => { expect(err.status).toBe(400); done(); }
      });
      httpMock.expectOne(`${environment.apiBaseUrl}/api/v1/auth/change-password`).flush(
        { detail: 'Aktualne hasło jest nieprawidłowe.' },
        { status: 400, statusText: 'Bad Request' }
      );
    });
  });
});
