import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { DiagnosticsResult } from '../models/diagnostics.model';

@Injectable({ providedIn: 'root' })
export class DiagnosticsService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiBaseUrl}/api/v1/admin/diagnostics`;

  getDiagnostics(): Observable<DiagnosticsResult> {
    return this.http.get<DiagnosticsResult>(this.baseUrl);
  }

  testConnections(): Observable<DiagnosticsResult> {
    return this.http.post<DiagnosticsResult>(`${this.baseUrl}/test`, {});
  }
}
