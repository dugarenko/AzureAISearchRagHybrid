import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ChatService, SendMessageResponse } from './chat.service';
import { environment } from '../../../environments/environment';

const API_URL = `${environment.apiBaseUrl}/api/v1/conversations`;

describe('ChatService - positive', () => {
  let service: ChatService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()]
    });
    service = TestBed.inject(ChatService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => httpMock.verify());

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  describe('sendMessage()', () => {
    const mockResponse: SendMessageResponse = {
      userMessageId: 1,
      assistantMessageId: 2,
      answer: 'RAG to technika wyszukiwania...',
      sources: [],
      tokensUsed: 150,
      processingTimeMs: 420
    };

    it('should POST to /conversations/:id/messages', () => {
      service.sendMessage(7, 'Jak dziala RAG?').subscribe();
      const req = httpMock.expectOne(`${API_URL}/7/messages`);
      expect(req.request.method).toBe('POST');
      req.flush(mockResponse);
    });

    it('should send question in request body', () => {
      service.sendMessage(1, 'Co to jest Azure AI Search?').subscribe();
      const req = httpMock.expectOne(`${API_URL}/1/messages`);
      expect(req.request.body).toEqual({ question: 'Co to jest Azure AI Search?' });
      req.flush(mockResponse);
    });

    it('should return the server response', () => {
      service.sendMessage(3, 'test').subscribe(response => {
        expect(response).toEqual(mockResponse);
        expect(response.answer).toBe('RAG to technika wyszukiwania...');
        expect(response.tokensUsed).toBe(150);
      });
      httpMock.expectOne(`${API_URL}/3/messages`).flush(mockResponse);
    });

    it('should return sources from response', () => {
      const responseWithSources: SendMessageResponse = {
        ...mockResponse,
        sources: [{ id: 1, title: 'Dokument 1', score: 0.92 }]
      };
      service.sendMessage(1, 'test').subscribe(response => {
        expect(response.sources.length).toBe(1);
        expect(response.sources[0].title).toBe('Dokument 1');
      });
      httpMock.expectOne(`${API_URL}/1/messages`).flush(responseWithSources);
    });
  });
});
