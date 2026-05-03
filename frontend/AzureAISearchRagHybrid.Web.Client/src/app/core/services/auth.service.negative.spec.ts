import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { Router } from '@angular/router';
import { AuthService } from './auth.service';
import { authStore } from '../store/auth.store';
import { environment } from '../../../environments/environment';

const API_URL = `${environment.apiBaseUrl}/api/v1/auth`;

describe('AuthService - negative', () => {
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

  describe('login()', () => {
    const request = { email: 'user@test.com', password: 'haslo123' };

    it('should return error with detail message on HTTP failure', (done) => {
      service.login(request).subscribe({
        error: (err: Error) => {
          expect(err.message).toBe('Nieprawidłowe dane logowania');
          done();
        }
      });
      httpMock.expectOne(`${API_URL}/login`).flush(
        { detail: 'Nieprawidłowe dane logowania' },
        { status: 401, statusText: 'Unauthorized' }
      );
    });

    it('should fall back to message field when detail is missing', (done) => {
      service.login(request).subscribe({
        error: (err: Error) => {
          expect(err.message).toBe('Błąd serwera');
          done();
        }
      });
      httpMock.expectOne(`${API_URL}/login`).flush(
        { message: 'Błąd serwera' },
        { status: 400, statusText: 'Bad Request' }
      );
    });
  });

  describe('logout()', () => {
    beforeEach(() => {
      authStore.setAuthenticated({
        accessToken: 'tok', refreshToken: 'ref',
        userId: 1, email: 'a@a.com', roles: []
      });
    });

    it('should clear auth data even when server returns an error', () => {
      service.logout().subscribe({ error: () => {} });
      httpMock.expectOne(`${API_URL}/logout`).flush(
        {}, { status: 500, statusText: 'Server Error' }
      );
      expect(authStore.isAuthenticated()).toBeFalse();
    });
  });

  describe('register()', () => {
    const request = {
      email: 'new@test.com', password: 'pass123',
      firstName: 'Jan', lastName: 'Kowalski'
    };

    it('should propagate error message on failure (detail field)', (done) => {
      service.register(request).subscribe({
        error: (err: Error) => {
          expect(err.message).toBe('Email już istnieje');
          done();
        }
      });
      httpMock.expectOne(`${API_URL}/register`).flush(
        { detail: 'Email już istnieje' },
        { status: 409, statusText: 'Conflict' }
      );
    });

    it('should fall back to message field when detail is absent', (done) => {
      service.register(request).subscribe({
        error: (err: Error) => {
          expect(err.message).toBe('Błąd rejestracji');
          done();
        }
      });
      httpMock.expectOne(`${API_URL}/register`).flush(
        { message: 'Błąd rejestracji' },
        { status: 400, statusText: 'Bad Request' }
      );
    });

    it('should fall back to title field when detail and message are absent', (done) => {
      service.register(request).subscribe({
        error: (err: Error) => {
          expect(err.message).toBe('Bad Request');
          done();
        }
      });
      httpMock.expectOne(`${API_URL}/register`).flush(
        { title: 'Bad Request' },
        { status: 400, statusText: 'Bad Request' }
      );
    });
  });

  describe('activateAccount()', () => {
    it('should propagate error message on failure', (done) => {
      service.activateAccount('bad-token').subscribe({
        error: (err: Error) => {
          expect(err.message).toBe('Token nieprawidłowy');
          done();
        }
      });
      httpMock.expectOne(`${API_URL}/activate`).flush(
        { detail: 'Token nieprawidłowy' },
        { status: 400, statusText: 'Bad Request' }
      );
    });
  });

  describe('getStoredToken()', () => {
    it('should return null when not authenticated', () => {
      expect(service.getStoredToken()).toBeNull();
    });
  });

  describe('isAuthenticated()', () => {
    it('should return false when store is empty', () => {
      expect(service.isAuthenticated()).toBeFalse();
    });
  });

  describe('hasRole()', () => {
    beforeEach(() => {
      authStore.setAuthenticated({
        accessToken: 'tok', refreshToken: 'ref',
        userId: 1, email: 'a@a.com', roles: ['Admin', 'User']
      });
    });

    it('should return false for a role the user does not have', () => {
      expect(service.hasRole('SuperAdmin')).toBeFalse();
    });
  });

  describe('changePassword()', () => {
    it('should propagate detail message on 400 error', (done) => {
      service.changePassword({ currentPassword: 'wrong', newPassword: 'NewPass1' }).subscribe({
        error: (err: Error) => {
          expect(err.message).toBe('Aktualne hasło jest nieprawidłowe.');
          done();
        }
      });
      httpMock.expectOne(`${API_URL}/change-password`).flush(
        { detail: 'Aktualne hasło jest nieprawidłowe.' },
        { status: 400, statusText: 'Bad Request' }
      );
    });

    it('should propagate CurrentPassword validation error when detail is absent', (done) => {
      service.changePassword({ currentPassword: 'wrong', newPassword: 'NewPass1' }).subscribe({
        error: (err: Error) => {
          expect(err.message).toBe('Aktualne hasło jest nieprawidłowe.');
          done();
        }
      });
      httpMock.expectOne(`${API_URL}/change-password`).flush(
        { errors: { CurrentPassword: ['Aktualne hasło jest nieprawidłowe.'] } },
        { status: 400, statusText: 'Bad Request' }
      );
    });

    it('should fall back to message field when detail and errors are absent', (done) => {
      service.changePassword({ currentPassword: 'x', newPassword: 'NewPass1' }).subscribe({
        error: (err: Error) => {
          expect(err.message).toBe('Błąd serwera');
          done();
        }
      });
      httpMock.expectOne(`${API_URL}/change-password`).flush(
        { message: 'Błąd serwera' },
        { status: 500, statusText: 'Server Error' }
      );
    });
  });
});
