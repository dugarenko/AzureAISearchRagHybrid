import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';
import { environment } from '../../../environments/environment';
import { CreateDataSourceRequest, DataSource, DataSourcePagedResult } from '../models/data-source.model';

@Injectable({ providedIn: 'root' })
export class DataSourceService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiBaseUrl}/api/v1/admin/data-sources`;

  getDataSources(includeInactive = false): Observable<DataSource[]> {
    const params = new HttpParams()
      .set('page', 1)
      .set('pageSize', 100)
      .set('includeInactive', includeInactive);
    return this.http.get<DataSourcePagedResult>(this.baseUrl, { params }).pipe(
      map(result => result.items)
    );
  }

  getDataSource(id: number): Observable<DataSource> {
    return this.http.get<DataSource>(`${this.baseUrl}/${id}`);
  }

  createDataSource(request: CreateDataSourceRequest): Observable<DataSource> {
    return this.http.post<DataSource>(this.baseUrl, request);
  }

  updateDataSource(id: number, request: Partial<CreateDataSourceRequest>): Observable<DataSource> {
    return this.http.put<DataSource>(`${this.baseUrl}/${id}`, request);
  }

  deleteDataSource(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
