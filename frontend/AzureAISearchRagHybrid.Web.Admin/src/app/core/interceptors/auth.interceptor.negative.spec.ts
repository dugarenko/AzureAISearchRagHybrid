import { TestBed } from '@angular/core/testing';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { HttpClient } from '@angular/common/http';
import { provideRouter, Router } from '@angular/router';
import { authInterceptor } from './auth.interceptor';
import { AdminAuthService } from '../services/admin-auth.service';

describe('authInterceptor (Admin) - negative', () => {
  let httpMock: HttpTestingController;
  let http: HttpClient;
  let authServiceMock: jasmine.SpyObj<AdminAuthService>;

  const setup = (token: string | null) => {
    authServiceMock = jasmine.createSpyObj('AdminAuthService', ['getToken', 'logout']);
    authServiceMock.getToken.and.returnValue(token);

    TestBed.configureTestingModule({
      providers: [
        provideRouter([]),
        provideHttpClient(withInterceptors([authInterceptor])),
        provideHttpClientTesting(),
        { provide: AdminAuthService, useValue: authServiceMock }
      ]
    });

    httpMock = TestBed.inject(HttpTestingController);
    http     = TestBed.inject(HttpClient);
  };

  afterEach(() => {
    httpMock?.verify();
    TestBed.resetTestingModule();
  });

  describe('when token is null', () => {
    beforeEach(() => setup(null));

    it('should not add Authorization header', () => {
      http.get('/api/data').subscribe();
      const req = httpMock.expectOne('/api/data');
      expect(req.request.headers.get('Authorization')).toBeNull();
      req.flush({});
    });
  });

  describe('on 401 response', () => {
    beforeEach(() => setup('tok'));

    it('should call authService.logout', () => {
      http.get('/api/data').subscribe({ error: () => {} });
      httpMock.expectOne('/api/data').flush({}, { status: 401, statusText: 'Unauthorized' });
      expect(authServiceMock.logout).toHaveBeenCalled();
    });

    it('should navigate to /login', () => {
      const router = TestBed.inject(Router);
      const navSpy = spyOn(router, 'navigate');
      http.get('/api/data').subscribe({ error: () => {} });
      httpMock.expectOne('/api/data').flush({}, { status: 401, statusText: 'Unauthorized' });
      expect(navSpy).toHaveBeenCalledWith(['/login']);
    });

    it('should rethrow the error', () => {
      let caughtStatus: number | undefined;
      http.get('/api/data').subscribe({ error: e => (caughtStatus = e.status) });
      httpMock.expectOne('/api/data').flush({}, { status: 401, statusText: 'Unauthorized' });
      expect(caughtStatus).toBe(401);
    });
  });

  describe('on non-401 errors', () => {
    beforeEach(() => setup('tok'));

    it('should not call logout on 403', () => {
      http.get('/api/data').subscribe({ error: () => {} });
      httpMock.expectOne('/api/data').flush({}, { status: 403, statusText: 'Forbidden' });
      expect(authServiceMock.logout).not.toHaveBeenCalled();
    });

    it('should not call logout on 500', () => {
      http.get('/api/data').subscribe({ error: () => {} });
      httpMock.expectOne('/api/data').flush({}, { status: 500, statusText: 'Server Error' });
      expect(authServiceMock.logout).not.toHaveBeenCalled();
    });

    it('should rethrow non-401 errors', () => {
      let caughtStatus: number | undefined;
      http.get('/api/data').subscribe({ error: e => (caughtStatus = e.status) });
      httpMock.expectOne('/api/data').flush({}, { status: 500, statusText: 'Server Error' });
      expect(caughtStatus).toBe(500);
    });
  });
});
