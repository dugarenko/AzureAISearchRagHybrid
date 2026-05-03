import { TestBed } from '@angular/core/testing';
import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { Router } from '@angular/router';
import { authInterceptor } from './auth.interceptor';
import { AuthService } from '../services/auth.service';
import { authStore } from '../store/auth.store';

describe('authInterceptor - negative', () => {
  let httpMock: HttpTestingController;
  let httpClient: HttpClient;
  let authServiceSpy: jasmine.SpyObj<AuthService>;
  let routerSpy: jasmine.SpyObj<Router>;

  beforeEach(() => {
    localStorage.clear();
    authStore.clearAuthentication();

    authServiceSpy = jasmine.createSpyObj('AuthService', [
      'getStoredToken', 'clearAuthData', 'isAuthenticated', 'hasRole',
      'saveAuthData', 'navigateToLogin'
    ]);
    routerSpy = jasmine.createSpyObj('Router', ['navigate']);

    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(withInterceptors([authInterceptor])),
        provideHttpClientTesting(),
        { provide: AuthService, useValue: authServiceSpy },
        { provide: Router, useValue: routerSpy }
      ]
    });

    httpMock = TestBed.inject(HttpTestingController);
    httpClient = TestBed.inject(HttpClient);
  });

  afterEach(() => {
    httpMock.verify();
    localStorage.clear();
    authStore.clearAuthentication();
  });

  it('should not add Authorization header when token is null', () => {
    authServiceSpy.getStoredToken.and.returnValue(null);

    httpClient.get('/api/test').subscribe();

    const req = httpMock.expectOne('/api/test');
    expect(req.request.headers.has('Authorization')).toBeFalse();
    req.flush({});
  });

  it('should clear auth data and navigate to /login on 401', () => {
    authServiceSpy.getStoredToken.and.returnValue('expired-token');

    httpClient.get('/api/test').subscribe({ error: () => {} });

    httpMock.expectOne('/api/test').flush(
      {}, { status: 401, statusText: 'Unauthorized' }
    );

    expect(authServiceSpy.clearAuthData).toHaveBeenCalled();
    expect(routerSpy.navigate).toHaveBeenCalledWith(['/login']);
  });

  it('should pass through errors other than 401 without clearing auth', () => {
    authServiceSpy.getStoredToken.and.returnValue('valid-token');

    httpClient.get('/api/test').subscribe({ error: () => {} });

    httpMock.expectOne('/api/test').flush(
      {}, { status: 500, statusText: 'Server Error' }
    );

    expect(authServiceSpy.clearAuthData).not.toHaveBeenCalled();
    expect(routerSpy.navigate).not.toHaveBeenCalled();
  });
});
