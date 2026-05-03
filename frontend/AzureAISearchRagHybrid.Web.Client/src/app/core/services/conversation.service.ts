import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  Conversation,
  ConversationDetail,
  PagedResult
} from '../models/conversation.model';

@Injectable({ providedIn: 'root' })
export class ConversationService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiBaseUrl}/api/v1/conversations`;

  getConversations(
    page = 1,
    pageSize = 20
  ): Observable<PagedResult<Conversation>> {
    const params = new HttpParams()
      .set('page', page.toString())
      .set('pageSize', pageSize.toString());
    return this.http.get<PagedResult<Conversation>>(this.apiUrl, { params });
  }

  getConversation(id: number): Observable<ConversationDetail> {
    return this.http.get<ConversationDetail>(`${this.apiUrl}/${id}`);
  }

  createConversation(title?: string): Observable<Conversation> {
    const normalizedTitle = title?.trim();
    const body = { title: normalizedTitle || 'New conversation' };
    return this.http.post<Conversation>(this.apiUrl, body);
  }

  deleteConversation(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }

  updateConversationTitle(id: number, title: string): Observable<Conversation> {
    return this.http.patch<Conversation>(`${this.apiUrl}/${id}`, { title });
  }
}
