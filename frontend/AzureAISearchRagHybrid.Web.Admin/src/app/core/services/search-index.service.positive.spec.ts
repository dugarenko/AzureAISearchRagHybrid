import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { SearchIndexService } from './search-index.service';
import { environment } from '../../../environments/environment';

const base = `${environment.apiBaseUrl}/api/v1/admin/search-indexes`;

describe('SearchIndexService - positive', () => {
  let service: SearchIndexService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()]
    });
    service  = TestBed.inject(SearchIndexService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => httpMock.verify());

  it('getSearchIndexes() should GET base URL', () => {
    service.getSearchIndexes().subscribe();
    const req = httpMock.expectOne(base);
    expect(req.request.method).toBe('GET');
    req.flush([]);
  });

  it('getSearchIndex(1) should GET /1', () => {
    service.getSearchIndex(1).subscribe();
    const req = httpMock.expectOne(`${base}/1`);
    expect(req.request.method).toBe('GET');
    req.flush({ id: 1 });
  });

  it('createSearchIndex() should POST to base URL', () => {
    const data = { name: 'my-index' };
    service.createSearchIndex(data as any).subscribe();
    const req = httpMock.expectOne(base);
    expect(req.request.method).toBe('POST');
    req.flush({ id: 1, ...data });
  });

  it('updateSearchIndex(2) should PUT /2', () => {
    service.updateSearchIndex(2, { name: 'updated-index' } as any).subscribe();
    const req = httpMock.expectOne(`${base}/2`);
    expect(req.request.method).toBe('PUT');
    req.flush({ id: 2 });
  });

  it('deleteSearchIndex(3) should DELETE /3', () => {
    service.deleteSearchIndex(3).subscribe();
    const req = httpMock.expectOne(`${base}/3`);
    expect(req.request.method).toBe('DELETE');
    req.flush(null);
  });
});
