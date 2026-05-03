import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { UserSummary } from '../models/user.model';
import { PagedResult } from '../models/document-review.model';

export interface UsersParams {
  page?: number;
  pageSize?: number;
  includeInactive?: boolean;
}

@Injectable({ providedIn: 'root' })
export class UserService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiBaseUrl}/api/v1/admin/users`;

  getUsers(params?: UsersParams): Observable<PagedResult<UserSummary>> {
    let httpParams = new HttpParams();
    if (params?.page != null)            httpParams = httpParams.set('page', params.page);
    if (params?.pageSize != null)        httpParams = httpParams.set('pageSize', params.pageSize);
    if (params?.includeInactive != null) httpParams = httpParams.set('includeInactive', params.includeInactive);
    return this.http.get<PagedResult<UserSummary>>(this.baseUrl, { params: httpParams });
  }

  blockUser(id: number): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/${id}/block`, {});
  }

  unblockUser(id: number): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/${id}/unblock`, {});
  }
}
