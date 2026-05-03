import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { LocalizationService } from './localization.service';
import { environment } from '../../../environments/environment';

const base = `${environment.apiBaseUrl}/api/v1/auth`;

describe('LocalizationService - positive', () => {
  let service: LocalizationService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()]
    });
    service  = TestBed.inject(LocalizationService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => httpMock.verify());

  it('getSupportedCultures() should GET auth/supported-cultures', () => {
    service.getSupportedCultures().subscribe();
    const req = httpMock.expectOne(`${base}/supported-cultures`);
    expect(req.request.method).toBe('GET');
    req.flush(['pl', 'en', 'de']);
  });

  it('should return array of culture strings', () => {
    let result: string[] | undefined;
    service.getSupportedCultures().subscribe(r => (result = r));
    httpMock.expectOne(`${base}/supported-cultures`).flush(['pl', 'en', 'de']);
    expect(result).toEqual(['pl', 'en', 'de']);
  });
});
