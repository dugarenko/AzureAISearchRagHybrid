import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ConversationService } from './conversation.service';
import { environment } from '../../../environments/environment';

const API_URL = `${environment.apiBaseUrl}/api/v1/conversations`;

describe('ConversationService - negative', () => {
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

  describe('createConversation()', () => {
    it('should use default title when no title provided', () => {
      service.createConversation().subscribe();
      const req = httpMock.expectOne(API_URL);
      expect(req.request.body).toEqual({ title: 'New conversation' });
      req.flush({ id: 1, title: 'New conversation', createdAt: '2024-01-01' });
    });

    it('should use default title when whitespace-only title provided', () => {
      service.createConversation('   ').subscribe();
      const req = httpMock.expectOne(API_URL);
      expect(req.request.body).toEqual({ title: 'New conversation' });
      req.flush({ id: 1, title: 'New conversation', createdAt: '2024-01-01' });
    });
  });
});
