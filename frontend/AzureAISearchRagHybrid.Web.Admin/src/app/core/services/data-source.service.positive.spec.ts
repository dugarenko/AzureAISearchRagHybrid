import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { DataSourceService } from './data-source.service';
import { environment } from '../../../environments/environment';

const base = `${environment.apiBaseUrl}/api/v1/admin/data-sources`;

describe('DataSourceService - positive', () => {
  let service: DataSourceService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()]
    });
    service  = TestBed.inject(DataSourceService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => httpMock.verify());

  describe('getDataSources()', () => {
    it('should GET with pagination params and return items array', () => {
      const items = [{ id: 1, name: 'DS1' }, { id: 2, name: 'DS2' }];
      let result: any;

      service.getDataSources().subscribe(r => (result = r));

      const req = httpMock.expectOne(r => r.url === base);
      expect(req.request.method).toBe('GET');
      expect(req.request.params.get('page')).toBe('1');
      expect(req.request.params.get('pageSize')).toBe('100');
      req.flush({ items, totalCount: 2, page: 1, pageSize: 100, totalPages: 1 });

      expect(result).toEqual(items);
    });

    it('should pass includeInactive=false by default', () => {
      service.getDataSources().subscribe();
      const req = httpMock.expectOne(r => r.url === base);
      expect(req.request.params.get('includeInactive')).toBe('false');
      req.flush({ items: [], totalCount: 0, page: 1, pageSize: 100, totalPages: 0 });
    });

    it('should pass includeInactive=true when requested', () => {
      service.getDataSources(true).subscribe();
      const req = httpMock.expectOne(r => r.url === base);
      expect(req.request.params.get('includeInactive')).toBe('true');
      req.flush({ items: [], totalCount: 0, page: 1, pageSize: 100, totalPages: 0 });
    });
  });

  it('getDataSource(5) should GET /5', () => {
    service.getDataSource(5).subscribe();
    const req = httpMock.expectOne(`${base}/5`);
    expect(req.request.method).toBe('GET');
    req.flush({ id: 5 });
  });

  it('createDataSource() should POST to base URL', () => {
    service.createDataSource({ name: 'New' } as any).subscribe();
    const req = httpMock.expectOne(base);
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual({ name: 'New' });
    req.flush({ id: 10 });
  });

  it('updateDataSource(3) should PUT /3', () => {
    service.updateDataSource(3, { name: 'Updated' } as any).subscribe();
    const req = httpMock.expectOne(`${base}/3`);
    expect(req.request.method).toBe('PUT');
    req.flush({ id: 3 });
  });

  it('deleteDataSource(4) should DELETE /4', () => {
    service.deleteDataSource(4).subscribe();
    const req = httpMock.expectOne(`${base}/4`);
    expect(req.request.method).toBe('DELETE');
    req.flush(null);
  });
});
