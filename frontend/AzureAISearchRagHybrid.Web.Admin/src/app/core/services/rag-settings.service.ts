import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { RagSettings } from '../models/rag-settings.model';

@Injectable({ providedIn: 'root' })
export class RagSettingsService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiBaseUrl}/api/v1/admin/rag-settings`;

  getRagSettings(): Observable<RagSettings[]> {
    return this.http.get<RagSettings[]>(this.baseUrl);
  }

  getRagSetting(id: number): Observable<RagSettings> {
    return this.http.get<RagSettings>(`${this.baseUrl}/${id}`);
  }

  createRagSettings(settings: Partial<RagSettings>): Observable<RagSettings> {
    return this.http.post<RagSettings>(this.baseUrl, settings);
  }

  updateRagSettings(id: number, settings: Partial<RagSettings>): Observable<RagSettings> {
    return this.http.put<RagSettings>(`${this.baseUrl}/${id}`, settings);
  }

  deleteRagSettings(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
