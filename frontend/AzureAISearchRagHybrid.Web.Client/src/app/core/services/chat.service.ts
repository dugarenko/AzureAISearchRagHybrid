import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { MessageSource } from '../models/source.model';

export interface SendMessageRequest {
  question: string;
}

export interface SendMessageResponse {
  userMessageId: number;
  assistantMessageId: number;
  answer: string;
  sources: MessageSource[];
  tokensUsed: number;
  processingTimeMs: number;
}

@Injectable({ providedIn: 'root' })
export class ChatService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiBaseUrl}/api/v1/conversations`;

  sendMessage(
    conversationId: number,
    question: string
  ): Observable<SendMessageResponse> {
    const body: SendMessageRequest = { question };
    return this.http.post<SendMessageResponse>(
      `${this.apiUrl}/${conversationId}/messages`,
      body
    );
  }
}
