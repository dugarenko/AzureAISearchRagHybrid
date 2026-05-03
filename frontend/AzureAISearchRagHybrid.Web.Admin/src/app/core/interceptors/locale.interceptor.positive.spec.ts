import { TestBed } from '@angular/core/testing';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { HttpClient } from '@angular/common/http';
import { signal } from '@angular/core';
import { localeInterceptor } from './locale.interceptor';
import { AdminI18nService } from '../i18n/admin-i18n.service';

describe('localeInterceptor (Admin) - positive', () => {
  let httpMock: HttpTestingController;
  let http: HttpClient;

  const setupWithLocale = (locale: string) => {
    const i18nMock = { currentLocale: signal(locale) };

    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(withInterceptors([localeInterceptor])),
        provideHttpClientTesting(),
        { provide: AdminI18nService, useValue: i18nMock }
      ]
    });

    httpMock = TestBed.inject(HttpTestingController);
    http     = TestBed.inject(HttpClient);
  };

  afterEach(() => {
    httpMock?.verify();
    TestBed.resetTestingModule();
  });

  it('should set Accept-Language to pl', () => {
    setupWithLocale('pl');
    http.get('/api/data').subscribe();
    const req = httpMock.expectOne('/api/data');
    expect(req.request.headers.get('Accept-Language')).toBe('pl');
    req.flush({});
  });

  it('should set Accept-Language to en', () => {
    setupWithLocale('en');
    http.get('/api/data').subscribe();
    const req = httpMock.expectOne('/api/data');
    expect(req.request.headers.get('Accept-Language')).toBe('en');
    req.flush({});
  });

  it('should set Accept-Language to de', () => {
    setupWithLocale('de');
    http.get('/api/data').subscribe();
    const req = httpMock.expectOne('/api/data');
    expect(req.request.headers.get('Accept-Language')).toBe('de');
    req.flush({});
  });

  it('should not modify other headers', () => {
    setupWithLocale('pl');
    http.get('/api/data', { headers: { 'X-Custom': 'value' } }).subscribe();
    const req = httpMock.expectOne('/api/data');
    expect(req.request.headers.get('X-Custom')).toBe('value');
    req.flush({});
  });
});
