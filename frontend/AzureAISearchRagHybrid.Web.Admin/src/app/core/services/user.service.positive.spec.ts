import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { UserService } from './user.service';
import { environment } from '../../../environments/environment';

const base = `${environment.apiBaseUrl}/api/v1/admin/users`;

describe('UserService - positive', () => {
  let service: UserService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()]
    });
    service  = TestBed.inject(UserService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => httpMock.verify());

  describe('getUsers()', () => {
    it('should GET users endpoint', () => {
      service.getUsers().subscribe();
      const req = httpMock.expectOne(r => r.url === base);
      expect(req.request.method).toBe('GET');
      req.flush({ items: [], totalCount: 0, page: 1, pageSize: 10, totalPages: 0 });
    });

    it('should pass page and pageSize params', () => {
      service.getUsers({ page: 2, pageSize: 20 }).subscribe();
      const req = httpMock.expectOne(r => r.url === base);
      expect(req.request.params.get('page')).toBe('2');
      expect(req.request.params.get('pageSize')).toBe('20');
      req.flush({ items: [], totalCount: 0, page: 2, pageSize: 20, totalPages: 0 });
    });

    it('should pass includeInactive param when true', () => {
      service.getUsers({ includeInactive: true }).subscribe();
      const req = httpMock.expectOne(r => r.url === base);
      expect(req.request.params.get('includeInactive')).toBe('true');
      req.flush({ items: [], totalCount: 0, page: 1, pageSize: 10, totalPages: 0 });
    });

    it('should not add params when none provided', () => {
      service.getUsers().subscribe();
      const req = httpMock.expectOne(r => r.url === base);
      expect(req.request.params.keys().length).toBe(0);
      req.flush({ items: [], totalCount: 0, page: 1, pageSize: 10, totalPages: 0 });
    });
  });

  it('blockUser(5) should POST to /5/block', () => {
    service.blockUser(5).subscribe();
    const req = httpMock.expectOne(`${base}/5/block`);
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual({});
    req.flush(null);
  });

  it('unblockUser(5) should POST to /5/unblock', () => {
    service.unblockUser(5).subscribe();
    const req = httpMock.expectOne(`${base}/5/unblock`);
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual({});
    req.flush(null);
  });
});
