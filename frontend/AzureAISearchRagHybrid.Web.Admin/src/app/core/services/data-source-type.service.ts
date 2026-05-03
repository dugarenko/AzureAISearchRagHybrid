import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { DataSourceType } from '../models/data-source-type.model';

@Injectable({ providedIn: 'root' })
export class DataSourceTypeService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiBaseUrl}/api/v1/admin/data-source-types`;

  getDataSourceTypes(): Observable<DataSourceType[]> {
    return this.http.get<DataSourceType[]>(this.baseUrl);
  }
}
