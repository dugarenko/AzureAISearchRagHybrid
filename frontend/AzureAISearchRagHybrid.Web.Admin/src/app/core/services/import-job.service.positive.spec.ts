import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ImportJobService } from './import-job.service';
import { ImportJobStatus } from '../models/import-job.model';
import { environment } from '../../../environments/environment';

const base = `${environment.apiBaseUrl}/api/v1/admin/import-jobs`;

const mockJob = {
  id: 1, dataSourceId: 1, dataSourceName: 'DS1',
  status: ImportJobStatus.Pending,
  totalItems: 10, processedItems: 0, failedItems: 0, skippedItems: 0,
  progressPercent: 0, isCompleted: false, createdAt: '2024-01-01T00:00:00Z', items: []
};

describe('ImportJobService - positive', () => {
  let service: ImportJobService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()]
    });
    service  = TestBed.inject(ImportJobService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => httpMock.verify());

  describe('getImportJobs()', () => {
    it('should GET import jobs endpoint', () => {
      service.getImportJobs().subscribe();
      const req = httpMock.expectOne(r => r.url === base);
      expect(req.request.method).toBe('GET');
      req.flush({ items: [], totalCount: 0, page: 1, pageSize: 10, totalPages: 0 });
    });

    it('should pass page and pageSize params', () => {
      service.getImportJobs({ page: 2, pageSize: 10 }).subscribe();
      const req = httpMock.expectOne(r => r.url === base);
      expect(req.request.params.get('page')).toBe('2');
      expect(req.request.params.get('pageSize')).toBe('10');
      req.flush({ items: [], totalCount: 0, page: 2, pageSize: 10, totalPages: 0 });
    });

    it('should pass status param when provided', () => {
      service.getImportJobs({ status: ImportJobStatus.Running }).subscribe();
      const req = httpMock.expectOne(r => r.url === base);
      expect(req.request.params.get('status')).toBe(ImportJobStatus.Running);
      req.flush({ items: [], totalCount: 0, page: 1, pageSize: 10, totalPages: 0 });
    });

    it('should pass dataSourceId param when provided', () => {
      service.getImportJobs({ dataSourceId: 5 }).subscribe();
      const req = httpMock.expectOne(r => r.url === base);
      expect(req.request.params.get('dataSourceId')).toBe('5');
      req.flush({ items: [], totalCount: 0, page: 1, pageSize: 10, totalPages: 0 });
    });

    it('should return paged result with items', () => {
      let result: any;
      service.getImportJobs({ page: 1, pageSize: 5 }).subscribe(r => (result = r));
      httpMock.expectOne(r => r.url === base)
        .flush({ items: [mockJob], totalCount: 1, page: 1, pageSize: 5, totalPages: 1 });
      expect(result.items.length).toBe(1);
    });
  });

  it('getImportJob(7) should GET /7', () => {
    service.getImportJob(7).subscribe();
    const req = httpMock.expectOne(`${base}/7`);
    expect(req.request.method).toBe('GET');
    req.flush(mockJob);
  });

  it('startImportJob(3) should POST with dataSourceId', () => {
    service.startImportJob(3).subscribe();
    const req = httpMock.expectOne(base);
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual({ dataSourceId: 3 });
    req.flush(mockJob);
  });

  it('cancelImportJob(2) should POST to /2/cancel', () => {
    service.cancelImportJob(2).subscribe();
    const req = httpMock.expectOne(`${base}/2/cancel`);
    expect(req.request.method).toBe('POST');
    req.flush(null);
  });
});
