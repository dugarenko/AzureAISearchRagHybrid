import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { PromptTemplateService } from './prompt-template.service';
import { environment } from '../../../environments/environment';

const base = `${environment.apiBaseUrl}/api/v1/admin/prompt-templates`;

describe('PromptTemplateService - positive', () => {
  let service: PromptTemplateService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()]
    });
    service  = TestBed.inject(PromptTemplateService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => httpMock.verify());

  it('getPromptTemplates() should GET base URL', () => {
    service.getPromptTemplates().subscribe();
    const req = httpMock.expectOne(base);
    expect(req.request.method).toBe('GET');
    req.flush([]);
  });

  it('getPromptTemplate(1) should GET /1', () => {
    service.getPromptTemplate(1).subscribe();
    const req = httpMock.expectOne(`${base}/1`);
    expect(req.request.method).toBe('GET');
    req.flush({ id: 1 });
  });

  it('createPromptTemplate() should POST to base URL', () => {
    const data = { name: 'Template A', content: 'Hello {name}' };
    service.createPromptTemplate(data as any).subscribe();
    const req = httpMock.expectOne(base);
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual(data);
    req.flush({ id: 5, ...data });
  });

  it('updatePromptTemplate(2) should PUT /2', () => {
    service.updatePromptTemplate(2, { content: 'Updated' } as any).subscribe();
    const req = httpMock.expectOne(`${base}/2`);
    expect(req.request.method).toBe('PUT');
    req.flush({ id: 2 });
  });

  it('deletePromptTemplate(3) should DELETE /3', () => {
    service.deletePromptTemplate(3).subscribe();
    const req = httpMock.expectOne(`${base}/3`);
    expect(req.request.method).toBe('DELETE');
    req.flush(null);
  });
});
