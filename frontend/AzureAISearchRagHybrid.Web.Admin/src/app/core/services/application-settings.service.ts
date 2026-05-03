import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { ApplicationSetting } from '../models/application-setting.model';

@Injectable({ providedIn: 'root' })
export class ApplicationSettingsService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiBaseUrl}/api/v1/admin/app-settings`;

  getAll(): Observable<ApplicationSetting[]> {
    return this.http.get<ApplicationSetting[]>(this.baseUrl);
  }

  getSupportedCultures(): Observable<string[]> {
    return this.http.get<string[]>(`${this.baseUrl}/supported-cultures`);
  }

  update(id: number, value: string): Observable<ApplicationSetting> {
    return this.http.put<ApplicationSetting>(`${this.baseUrl}/${id}`, { value });
  }
}
