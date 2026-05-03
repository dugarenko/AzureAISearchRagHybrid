import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { SearchIndex } from '../models/search-index.model';

@Injectable({ providedIn: 'root' })
export class SearchIndexService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiBaseUrl}/api/v1/admin/search-indexes`;

  getSearchIndexes(): Observable<SearchIndex[]> {
    return this.http.get<SearchIndex[]>(this.baseUrl);
  }

  getSearchIndex(id: number): Observable<SearchIndex> {
    return this.http.get<SearchIndex>(`${this.baseUrl}/${id}`);
  }

  createSearchIndex(data: Partial<SearchIndex>): Observable<SearchIndex> {
    return this.http.post<SearchIndex>(this.baseUrl, data);
  }

  updateSearchIndex(id: number, data: Partial<SearchIndex>): Observable<SearchIndex> {
    return this.http.put<SearchIndex>(`${this.baseUrl}/${id}`, data);
  }

  deleteSearchIndex(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
