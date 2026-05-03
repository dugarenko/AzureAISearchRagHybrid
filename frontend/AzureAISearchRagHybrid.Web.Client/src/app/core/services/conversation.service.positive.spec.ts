import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ConversationService } from './conversation.service';
import { environment } from '../../../environments/environment';

const API_URL = `${environment.apiBaseUrl}/api/v1/conversations`;

describe('ConversationService - positive', () => {
  let service: ConversationService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()]
    });
    service = TestBed.inject(ConversationService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => httpMock.verify());

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  describe('getConversations()', () => {
    it('should GET with default pagination params (page=1, pageSize=20)', () => {
      service.getConversations().subscribe();
      const req = httpMock.expectOne(r => r.url === API_URL);
      expect(req.request.method).toBe('GET');
      expect(req.request.params.get('page')).toBe('1');
      expect(req.request.params.get('pageSize')).toBe('20');
      req.flush({ items: [], totalCount: 0, page: 1, pageSize: 20, totalPages: 0 });
    });

    it('should GET with custom pagination params', () => {
      service.getConversations(3, 5).subscribe();
      const req = httpMock.expectOne(r => r.url === API_URL);
      expect(req.request.params.get('page')).toBe('3');
      expect(req.request.params.get('pageSize')).toBe('5');
      req.flush({ items: [], totalCount: 0, page: 3, pageSize: 5, totalPages: 0 });
    });

    it('should return paged result', () => {
      const mockItem = { id: 1, title: 'Test', createdAt: '2024-01-01' };
      service.getConversations().subscribe(result => {
        expect(result.items.length).toBe(1);
        expect(result.totalCount).toBe(1);
      });
      httpMock.expectOne(r => r.url === API_URL).flush({
        items: [mockItem], totalCount: 1, page: 1, pageSize: 20, totalPages: 1
      });
    });
  });

  describe('getConversation()', () => {
    it('should GET /conversations/:id', () => {
      service.getConversation(42).subscribe();
      const req = httpMock.expectOne(`${API_URL}/42`);
      expect(req.request.method).toBe('GET');
      req.flush({ id: 42, title: 'Test', messages: [], createdAt: '2024-01-01' });
    });

    it('should return conversation detail', () => {
      service.getConversation(1).subscribe(detail => {
        expect(detail.id).toBe(1);
        expect(detail.messages).toEqual([]);
      });
      httpMock.expectOne(`${API_URL}/1`).flush({
        id: 1, title: 'Test', messages: [], createdAt: '2024-01-01'
      });
    });
  });

  describe('createConversation()', () => {
    it('should POST with provided title', () => {
      service.createConversation('Moja rozmowa').subscribe();
      const req = httpMock.expectOne(API_URL);
      expect(req.request.method).toBe('POST');
      expect(req.request.body).toEqual({ title: 'Moja rozmowa' });
      req.flush({ id: 1, title: 'Moja rozmowa', createdAt: '2024-01-01' });
    });
  });

  describe('deleteConversation()', () => {
    it('should DELETE /conversations/:id', () => {
      service.deleteConversation(5).subscribe();
      const req = httpMock.expectOne(`${API_URL}/5`);
      expect(req.request.method).toBe('DELETE');
      req.flush(null);
    });
  });

  describe('updateConversationTitle()', () => {
    it('should PATCH /conversations/:id with new title', () => {
      service.updateConversationTitle(3, 'Nowy tytul').subscribe();
      const req = httpMock.expectOne(`${API_URL}/3`);
      expect(req.request.method).toBe('PATCH');
      expect(req.request.body).toEqual({ title: 'Nowy tytul' });
      req.flush({ id: 3, title: 'Nowy tytul', createdAt: '2024-01-01' });
    });
  });
});
