import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { PromptTemplate } from '../models/prompt-template.model';

@Injectable({ providedIn: 'root' })
export class PromptTemplateService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiBaseUrl}/api/v1/admin/prompt-templates`;

  getPromptTemplates(): Observable<PromptTemplate[]> {
    return this.http.get<PromptTemplate[]>(this.baseUrl);
  }

  getPromptTemplate(id: number): Observable<PromptTemplate> {
    return this.http.get<PromptTemplate>(`${this.baseUrl}/${id}`);
  }

  createPromptTemplate(template: Partial<PromptTemplate>): Observable<PromptTemplate> {
    return this.http.post<PromptTemplate>(this.baseUrl, template);
  }

  updatePromptTemplate(id: number, template: Partial<PromptTemplate>): Observable<PromptTemplate> {
    return this.http.put<PromptTemplate>(`${this.baseUrl}/${id}`, template);
  }

  deletePromptTemplate(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
