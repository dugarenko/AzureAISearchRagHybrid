import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { DiagnosticsService } from './diagnostics.service';
import { DiagnosticsResult } from '../models/diagnostics.model';
import { environment } from '../../../environments/environment';

const base = `${environment.apiBaseUrl}/api/v1/admin/diagnostics`;

const mockResult: DiagnosticsResult = {
  isHealthy: true,
  status: 'Healthy',
  components: [
    { name: 'Database', isHealthy: true, responseTimeMs: 12 },
    { name: 'Search',   isHealthy: true, responseTimeMs: 45 }
  ],
  checkedAt: '2024-01-01T00:00:00Z'
};

describe('DiagnosticsService - positive', () => {
  let service: DiagnosticsService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()]
    });
    service  = TestBed.inject(DiagnosticsService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => httpMock.verify());

  describe('getDiagnostics()', () => {
    it('should GET diagnostics endpoint', () => {
      service.getDiagnostics().subscribe();
      const req = httpMock.expectOne(base);
      expect(req.request.method).toBe('GET');
      req.flush(mockResult);
    });

    it('should return DiagnosticsResult', () => {
      let result: DiagnosticsResult | undefined;
      service.getDiagnostics().subscribe(r => (result = r));
      httpMock.expectOne(base).flush(mockResult);
      expect(result?.isHealthy).toBeTrue();
      expect(result?.components.length).toBe(2);
    });
  });

  describe('testConnections()', () => {
    it('should POST to diagnostics/test', () => {
      service.testConnections().subscribe();
      const req = httpMock.expectOne(`${base}/test`);
      expect(req.request.method).toBe('POST');
      req.flush(mockResult);
    });

    it('should send empty body', () => {
      service.testConnections().subscribe();
      const req = httpMock.expectOne(`${base}/test`);
      expect(req.request.body).toEqual({});
      req.flush(mockResult);
    });

    it('should return updated DiagnosticsResult', () => {
      let result: DiagnosticsResult | undefined;
      service.testConnections().subscribe(r => (result = r));
      httpMock.expectOne(`${base}/test`).flush({ ...mockResult, isHealthy: false });
      expect(result?.isHealthy).toBeFalse();
    });
  });
});
