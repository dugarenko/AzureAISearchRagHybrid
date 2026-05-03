import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { RagSettingsService } from './rag-settings.service';
import { environment } from '../../../environments/environment';

const base = `${environment.apiBaseUrl}/api/v1/admin/rag-settings`;

describe('RagSettingsService - positive', () => {
  let service: RagSettingsService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()]
    });
    service  = TestBed.inject(RagSettingsService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => httpMock.verify());

  it('getRagSettings() should GET base URL', () => {
    service.getRagSettings().subscribe();
    const req = httpMock.expectOne(base);
    expect(req.request.method).toBe('GET');
    req.flush([]);
  });

  it('getRagSetting(1) should GET /1', () => {
    service.getRagSetting(1).subscribe();
    const req = httpMock.expectOne(`${base}/1`);
    expect(req.request.method).toBe('GET');
    req.flush({ id: 1 });
  });

  it('createRagSettings() should POST to base URL', () => {
    const data = { maxResults: 5 };
    service.createRagSettings(data as any).subscribe();
    const req = httpMock.expectOne(base);
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual(data);
    req.flush({ id: 1, ...data });
  });

  it('updateRagSettings(2) should PUT /2', () => {
    service.updateRagSettings(2, { maxResults: 10 } as any).subscribe();
    const req = httpMock.expectOne(`${base}/2`);
    expect(req.request.method).toBe('PUT');
    req.flush({ id: 2 });
  });

  it('deleteRagSettings(3) should DELETE /3', () => {
    service.deleteRagSettings(3).subscribe();
    const req = httpMock.expectOne(`${base}/3`);
    expect(req.request.method).toBe('DELETE');
    req.flush(null);
  });
});
