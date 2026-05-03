import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { DocumentService } from './document.service';
import { DocumentUpload, UploadDocumentRequest } from '../models/document.model';
import { environment } from '../../../environments/environment';

const API_URL = `${environment.apiBaseUrl}/api/v1/documents`;

const mockDoc: DocumentUpload = {
  id: 1,
  fileName: 'raport.pdf',
  fileSizeBytes: 204800,
  contentType: 'application/pdf',
  statusCode: 1,
  status: 'AwaitingReview',
  rejectionReason: null,
  sourceDocumentId: null,
  createdAt: '2024-06-01T10:00:00Z',
  reviewedAt: null
};

describe('DocumentService - positive', () => {
  let service: DocumentService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()]
    });
    service = TestBed.inject(DocumentService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => httpMock.verify());

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  describe('getMyDocuments()', () => {
    it('should GET with default pagination params (page=1, pageSize=20)', () => {
      service.getMyDocuments().subscribe();
      const req = httpMock.expectOne(r => r.url === API_URL);
      expect(req.request.method).toBe('GET');
      expect(req.request.params.get('page')).toBe('1');
      expect(req.request.params.get('pageSize')).toBe('20');
      req.flush({ items: [], totalCount: 0, page: 1, pageSize: 20 });
    });

    it('should GET with custom pagination params', () => {
      service.getMyDocuments(2, 10).subscribe();
      const req = httpMock.expectOne(r => r.url === API_URL);
      expect(req.request.params.get('page')).toBe('2');
      expect(req.request.params.get('pageSize')).toBe('10');
      req.flush({ items: [], totalCount: 0, page: 2, pageSize: 10 });
    });

    it('should return paged result with items', () => {
      service.getMyDocuments().subscribe(result => {
        expect(result.items.length).toBe(1);
        expect(result.totalCount).toBe(1);
        expect(result.items[0].fileName).toBe('raport.pdf');
      });
      httpMock.expectOne(r => r.url === API_URL).flush({
        items: [mockDoc], totalCount: 1, page: 1, pageSize: 20
      });
    });
  });

  describe('uploadDocument()', () => {
    const uploadRequest: UploadDocumentRequest = {
      fileName: 'raport.pdf',
      fileSizeBytes: 204800,
      contentType: 'application/pdf',
      content: 'base64encodedcontent=='
    };

    it('should POST to /documents', () => {
      service.uploadDocument(uploadRequest).subscribe();
      const req = httpMock.expectOne(API_URL);
      expect(req.request.method).toBe('POST');
      req.flush(mockDoc);
    });

    it('should send the full upload request in the body', () => {
      service.uploadDocument(uploadRequest).subscribe();
      const req = httpMock.expectOne(API_URL);
      expect(req.request.body).toEqual(uploadRequest);
      req.flush(mockDoc);
    });

    it('should return the created DocumentUpload', () => {
      service.uploadDocument(uploadRequest).subscribe(doc => {
        expect(doc.id).toBe(1);
        expect(doc.fileName).toBe('raport.pdf');
        expect(doc.status).toBe('AwaitingReview');
      });
      httpMock.expectOne(API_URL).flush(mockDoc);
    });

    it('should include null rejectionReason on a fresh upload', () => {
      service.uploadDocument(uploadRequest).subscribe(doc => {
        expect(doc.rejectionReason).toBeNull();
      });
      httpMock.expectOne(API_URL).flush(mockDoc);
    });
  });
});
