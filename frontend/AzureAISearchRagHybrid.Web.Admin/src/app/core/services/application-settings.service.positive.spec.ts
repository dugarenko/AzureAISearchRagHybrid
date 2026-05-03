import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ApplicationSettingsService } from './application-settings.service';
import { environment } from '../../../environments/environment';

const base = `${environment.apiBaseUrl}/api/v1/admin/app-settings`;

describe('ApplicationSettingsService - positive', () => {
  let service: ApplicationSettingsService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()]
    });
    service  = TestBed.inject(ApplicationSettingsService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => httpMock.verify());

  it('getAll() should GET base URL', () => {
    service.getAll().subscribe();
    const req = httpMock.expectOne(base);
    expect(req.request.method).toBe('GET');
    req.flush([]);
  });

  it('getSupportedCultures() should GET /supported-cultures', () => {
    service.getSupportedCultures().subscribe();
    const req = httpMock.expectOne(`${base}/supported-cultures`);
    expect(req.request.method).toBe('GET');
    req.flush(['pl', 'en', 'de']);
  });

  it('update(1, "value") should PUT /1 with body', () => {
    service.update(1, 'new-value').subscribe();
    const req = httpMock.expectOne(`${base}/1`);
    expect(req.request.method).toBe('PUT');
    expect(req.request.body).toEqual({ value: 'new-value' });
    req.flush({ id: 1, value: 'new-value' });
  });

  it('getAll() should return array of settings', () => {
    const settings = [{ id: 1, key: 'MaxUsers', value: '100' }];
    let result: any;
    service.getAll().subscribe(r => (result = r));
    httpMock.expectOne(base).flush(settings);
    expect(result).toEqual(settings);
  });
});
