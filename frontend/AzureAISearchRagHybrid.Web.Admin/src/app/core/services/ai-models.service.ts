import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AiModelDetail, AiModels } from '../models/ai-models.model';

@Injectable({ providedIn: 'root' })
export class AiModelsService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiBaseUrl}/api/v1/admin/ai-models`;

  getAiModels(): Observable<AiModels> {
    return this.http.get<AiModels>(this.baseUrl);
  }

  getAllAiModels(): Observable<AiModelDetail[]> {
    return this.http.get<AiModelDetail[]>(`${this.baseUrl}/all`);
  }

  createAiModel(data: Partial<AiModelDetail>): Observable<AiModelDetail> {
    return this.http.post<AiModelDetail>(this.baseUrl, data);
  }

  updateAiModel(id: number, data: Partial<AiModelDetail>): Observable<AiModelDetail> {
    return this.http.put<AiModelDetail>(`${this.baseUrl}/${id}`, data);
  }

  deleteAiModel(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
