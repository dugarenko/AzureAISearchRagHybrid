import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { AiModelsService } from './ai-models.service';
import { environment } from '../../../environments/environment';

const base = `${environment.apiBaseUrl}/api/v1/admin/ai-models`;

describe('AiModelsService - positive', () => {
  let service: AiModelsService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()]
    });
    service  = TestBed.inject(AiModelsService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => httpMock.verify());

  it('getAiModels() should GET base URL', () => {
    service.getAiModels().subscribe();
    const req = httpMock.expectOne(base);
    expect(req.request.method).toBe('GET');
    req.flush({ chat: [], embedding: [] });
  });

  it('getAllAiModels() should GET /all', () => {
    service.getAllAiModels().subscribe();
    const req = httpMock.expectOne(`${base}/all`);
    expect(req.request.method).toBe('GET');
    req.flush([]);
  });

  it('createAiModel() should POST to base URL', () => {
    const data = { name: 'GPT-4', modelType: 'Chat' };
    service.createAiModel(data as any).subscribe();
    const req = httpMock.expectOne(base);
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual(data);
    req.flush({ id: 1, ...data });
  });

  it('updateAiModel(2) should PUT /2', () => {
    service.updateAiModel(2, { name: 'GPT-4o' } as any).subscribe();
    const req = httpMock.expectOne(`${base}/2`);
    expect(req.request.method).toBe('PUT');
    req.flush({ id: 2 });
  });

  it('deleteAiModel(3) should DELETE /3', () => {
    service.deleteAiModel(3).subscribe();
    const req = httpMock.expectOne(`${base}/3`);
    expect(req.request.method).toBe('DELETE');
    req.flush(null);
  });
});
