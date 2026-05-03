import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { ResolveIncidentRequest, SecurityIncident } from '../models/security-incident.model';

@Injectable({ providedIn: 'root' })
export class SecurityIncidentService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiBaseUrl}/api/v1/admin/security-incidents`;

  getIncidents(): Observable<SecurityIncident[]> {
    return this.http.get<SecurityIncident[]>(this.apiUrl);
  }

  acknowledge(id: number): Observable<void> {
    return this.http.post<void>(`${this.apiUrl}/${id}/acknowledge`, {});
  }

  resolve(id: number, request: ResolveIncidentRequest): Observable<void> {
    return this.http.post<void>(`${this.apiUrl}/${id}/resolve`, request);
  }
}
