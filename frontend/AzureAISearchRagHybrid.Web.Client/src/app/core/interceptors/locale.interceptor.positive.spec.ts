import { signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { localeInterceptor } from './locale.interceptor';
import { ClientI18nService } from '../i18n/client-i18n.service';

describe('localeInterceptor - positive', () => {
  let httpMock: HttpTestingController;
  let httpClient: HttpClient;

  const createI18nMock = (locale: 'pl' | 'en' | 'de') => ({
    currentLocale: signal<'pl' | 'en' | 'de'>(locale),
    t: (key: string) => key,
    setLocale: jasmine.createSpy('setLocale'),
    supportedLocales: signal(['pl', 'en', 'de'] as readonly string[]),
    loadSupportedLocales: () => ({ subscribe: () => {} }),
    initialize: () => {}
  });

  const setup = (locale: 'pl' | 'en' | 'de') => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(withInterceptors([localeInterceptor])),
        provideHttpClientTesting(),
        { provide: ClientI18nService, useValue: createI18nMock(locale) }
      ]
    });
    httpMock = TestBed.inject(HttpTestingController);
    httpClient = TestBed.inject(HttpClient);
  };

  afterEach(() => httpMock.verify());

  it('should add Accept-Language: pl header when locale is pl', () => {
    setup('pl');
    httpClient.get('/api/test').subscribe();
    const req = httpMock.expectOne('/api/test');
    expect(req.request.headers.get('Accept-Language')).toBe('pl');
    req.flush({});
  });

  it('should add Accept-Language: en header when locale is en', () => {
    setup('en');
    httpClient.get('/api/test').subscribe();
    const req = httpMock.expectOne('/api/test');
    expect(req.request.headers.get('Accept-Language')).toBe('en');
    req.flush({});
  });

  it('should add Accept-Language: de header when locale is de', () => {
    setup('de');
    httpClient.get('/api/test').subscribe();
    const req = httpMock.expectOne('/api/test');
    expect(req.request.headers.get('Accept-Language')).toBe('de');
    req.flush({});
  });
});
