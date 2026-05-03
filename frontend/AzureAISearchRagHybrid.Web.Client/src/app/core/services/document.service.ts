import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { DocumentUpload, PagedResult, UploadDocumentRequest } from '../models/document.model';

@Injectable({ providedIn: 'root' })
export class DocumentService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiBaseUrl}/api/v1/documents`;

  getMyDocuments(page = 1, pageSize = 20): Observable<PagedResult<DocumentUpload>> {
    const params = new HttpParams()
      .set('page', page)
      .set('pageSize', pageSize);
    return this.http.get<PagedResult<DocumentUpload>>(this.apiUrl, { params });
  }

  uploadDocument(request: UploadDocumentRequest): Observable<DocumentUpload> {
    return this.http.post<DocumentUpload>(this.apiUrl, request);
  }
}
