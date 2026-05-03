import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  DocumentReviewSummary,
  DocumentReviewDetail,
  PagedResult,
  RejectDocumentRequest
} from '../models/document-review.model';

export interface DocumentReviewsParams {
  page?: number;
  pageSize?: number;
  status?: string;
}

@Injectable({ providedIn: 'root' })
export class DocumentReviewService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiBaseUrl}/api/v1/admin/document-reviews`;

  getReviewQueue(params?: DocumentReviewsParams): Observable<PagedResult<DocumentReviewSummary>> {
    let httpParams = new HttpParams();
    if (params?.page != null)     httpParams = httpParams.set('page', params.page);
    if (params?.pageSize != null) httpParams = httpParams.set('pageSize', params.pageSize);
    if (params?.status)           httpParams = httpParams.set('status', params.status);
    return this.http.get<PagedResult<DocumentReviewSummary>>(this.baseUrl, { params: httpParams });
  }

  getReviewDetail(id: number): Observable<DocumentReviewDetail> {
    return this.http.get<DocumentReviewDetail>(`${this.baseUrl}/${id}`);
  }

  approveDocument(id: number, dataSourceId: number): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/${id}/approve`, { dataSourceId });
  }

  rejectDocument(id: number, request: RejectDocumentRequest): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/${id}/reject`, request);
  }
}
