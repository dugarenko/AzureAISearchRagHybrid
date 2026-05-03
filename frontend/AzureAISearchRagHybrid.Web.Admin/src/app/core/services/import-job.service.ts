import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { ImportJob, ImportJobStatus, PagedResult } from '../models/import-job.model';

export interface ImportJobsParams {
  page?: number;
  pageSize?: number;
  status?: ImportJobStatus;
  dataSourceId?: number;
}

@Injectable({ providedIn: 'root' })
export class ImportJobService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiBaseUrl}/api/v1/admin/import-jobs`;

  getImportJobs(params?: ImportJobsParams): Observable<PagedResult<ImportJob>> {
    let httpParams = new HttpParams();
    if (params?.page != null) httpParams = httpParams.set('page', params.page);
    if (params?.pageSize != null) httpParams = httpParams.set('pageSize', params.pageSize);
    if (params?.status != null) httpParams = httpParams.set('status', params.status);
    if (params?.dataSourceId != null) httpParams = httpParams.set('dataSourceId', params.dataSourceId);
    return this.http.get<PagedResult<ImportJob>>(this.baseUrl, { params: httpParams });
  }

  getImportJob(id: number): Observable<ImportJob> {
    return this.http.get<ImportJob>(`${this.baseUrl}/${id}`);
  }

  startImportJob(dataSourceId: number): Observable<ImportJob> {
    return this.http.post<ImportJob>(this.baseUrl, { dataSourceId });
  }

  cancelImportJob(id: number): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/${id}/cancel`, {});
  }
}
