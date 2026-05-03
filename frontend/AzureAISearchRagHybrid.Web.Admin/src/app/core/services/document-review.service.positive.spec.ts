import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { DocumentReviewService } from './document-review.service';
import { environment } from '../../../environments/environment';

const base = `${environment.apiBaseUrl}/api/v1/admin/document-reviews`;

describe('DocumentReviewService - positive', () => {
  let service: DocumentReviewService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()]
    });
    service  = TestBed.inject(DocumentReviewService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => httpMock.verify());

  describe('getReviewQueue()', () => {
    it('should GET review queue endpoint', () => {
      service.getReviewQueue().subscribe();
      const req = httpMock.expectOne(r => r.url === base);
      expect(req.request.method).toBe('GET');
      req.flush({ items: [], totalCount: 0, page: 1, pageSize: 10, totalPages: 0 });
    });

    it('should pass page param', () => {
      service.getReviewQueue({ page: 3, pageSize: 15 }).subscribe();
      const req = httpMock.expectOne(r => r.url === base);
      expect(req.request.params.get('page')).toBe('3');
      expect(req.request.params.get('pageSize')).toBe('15');
      req.flush({ items: [], totalCount: 0, page: 3, pageSize: 15, totalPages: 0 });
    });

    it('should pass status param when provided', () => {
      service.getReviewQueue({ status: 'Pending' }).subscribe();
      const req = httpMock.expectOne(r => r.url === base);
      expect(req.request.params.get('status')).toBe('Pending');
      req.flush({ items: [], totalCount: 0, page: 1, pageSize: 10, totalPages: 0 });
    });
  });

  it('getReviewDetail(4) should GET /4', () => {
    service.getReviewDetail(4).subscribe();
    const req = httpMock.expectOne(`${base}/4`);
    expect(req.request.method).toBe('GET');
    req.flush({ id: 4 });
  });

  it('approveDocument(1, 2) should POST to /1/approve', () => {
    service.approveDocument(1, 2).subscribe();
    const req = httpMock.expectOne(`${base}/1/approve`);
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual({ dataSourceId: 2 });
    req.flush(null);
  });

  it('rejectDocument(1) should POST to /1/reject', () => {
    service.rejectDocument(1, { reason: 'Duplicate' } as any).subscribe();
    const req = httpMock.expectOne(`${base}/1/reject`);
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual({ reason: 'Duplicate' });
    req.flush(null);
  });
});
