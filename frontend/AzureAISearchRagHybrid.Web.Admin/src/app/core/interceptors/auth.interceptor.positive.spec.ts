import { TestBed } from '@angular/core/testing';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { HttpClient } from '@angular/common/http';
import { provideRouter } from '@angular/router';
import { authInterceptor } from './auth.interceptor';
import { AdminAuthService } from '../services/admin-auth.service';

describe('authInterceptor (Admin) - positive', () => {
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

  describe('when token exists', () => {
    beforeEach(() => setup('my-token'));

    it('should add Authorization header with Bearer token', () => {
      http.get('/api/data').subscribe();
      const req = httpMock.expectOne('/api/data');
      expect(req.request.headers.get('Authorization')).toBe('Bearer my-token');
      req.flush({});
    });

    it('should pass the request through on success', () => {
      let result: any;
      http.get('/api/data').subscribe(r => (result = r));
      httpMock.expectOne('/api/data').flush({ ok: true });
      expect(result).toEqual({ ok: true });
    });
  });
});
