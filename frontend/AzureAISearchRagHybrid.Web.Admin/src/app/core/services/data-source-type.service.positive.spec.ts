import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { DataSourceTypeService } from './data-source-type.service';
import { environment } from '../../../environments/environment';

const base = `${environment.apiBaseUrl}/api/v1/admin/data-source-types`;

describe('DataSourceTypeService - positive', () => {
  let service: DataSourceTypeService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()]
    });
    service  = TestBed.inject(DataSourceTypeService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => httpMock.verify());

  it('getDataSourceTypes() should GET base URL', () => {
    service.getDataSourceTypes().subscribe();
    const req = httpMock.expectOne(base);
    expect(req.request.method).toBe('GET');
    req.flush([]);
  });

  it('should return an array of data source types', () => {
    const types = [{ id: 1, name: 'SharePoint' }, { id: 2, name: 'OneDrive' }];
    let result: any;
    service.getDataSourceTypes().subscribe(r => (result = r));
    httpMock.expectOne(base).flush(types);
    expect(result).toEqual(types);
  });
});
