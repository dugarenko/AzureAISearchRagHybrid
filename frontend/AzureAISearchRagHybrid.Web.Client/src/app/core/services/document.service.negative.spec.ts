import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { DocumentService } from './document.service';
import { environment } from '../../../environments/environment';

const API_URL = `${environment.apiBaseUrl}/api/v1/documents`;

describe('DocumentService - negative', () => {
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

  describe('getMyDocuments()', () => {
    it('should return empty items list when no documents exist', () => {
      service.getMyDocuments().subscribe(result => {
        expect(result.items).toEqual([]);
        expect(result.totalCount).toBe(0);
      });
      httpMock.expectOne(r => r.url === API_URL).flush({
        items: [], totalCount: 0, page: 1, pageSize: 20
      });
    });
  });
});
