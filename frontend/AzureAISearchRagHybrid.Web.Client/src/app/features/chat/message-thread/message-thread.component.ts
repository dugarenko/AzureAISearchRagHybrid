import {
  Component,
  OnInit,
  OnChanges,
  Input,
  signal,
  inject,
  ViewChild,
  ElementRef,
  ChangeDetectionStrategy,
  SimpleChanges,
  AfterViewChecked
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';

import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatSnackBar } from '@angular/material/snack-bar';

import { ConversationService } from '../../../core/services/conversation.service';
import { ChatService } from '../../../core/services/chat.service';
import {
  ConversationMessage,
  MessageRole
} from '../../../core/models/message.model';
import { SourceCitationsComponent } from '../source-citations/source-citations.component';
import { MessageInputComponent } from '../message-input/message-input.component';
import { ClientI18nService } from '../../../core/i18n/client-i18n.service';

@Component({
    selector: 'app-message-thread',
    changeDetection: ChangeDetectionStrategy.OnPush,
    imports: [
        CommonModule,
        MatProgressSpinnerModule,
        MatCardModule,
        MatButtonModule,
        MatIconModule,
        MatChipsModule,
        SourceCitationsComponent,
        MessageInputComponent
    ],
    templateUrl: './message-thread.component.html',
    styleUrls: ['./message-thread.component.scss']
})
export class MessageThreadComponent implements OnInit, OnChanges, AfterViewChecked {
  @Input() id?: string;

  @ViewChild('messagesContainer') messagesContainer?: ElementRef<HTMLElement>;

  private readonly conversationService = inject(ConversationService);
  private readonly chatService = inject(ChatService);
  private readonly snackBar = inject(MatSnackBar);
  readonly i18n = inject(ClientI18nService);

  readonly messages = signal<ConversationMessage[]>([]);
  readonly isLoading = signal<boolean>(false);
  readonly isSending = signal<boolean>(false);

  readonly MessageRole = MessageRole;

  private shouldScrollToBottom = false;

  ngOnInit(): void {
    if (this.id) {
      this.loadMessages(+this.id);
    }
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['id'] && !changes['id'].firstChange) {
      const newId = changes['id'].currentValue;
      if (newId) {
        this.loadMessages(+newId);
      }
    }
  }

  ngAfterViewChecked(): void {
    if (this.shouldScrollToBottom) {
      this.scrollToBottom();
      this.shouldScrollToBottom = false;
    }
  }

  loadMessages(id: number): void {
    this.isLoading.set(true);
    this.messages.set([]);
    this.conversationService.getConversation(id).subscribe({
      next: (detail) => {
        this.messages.set(detail.messages ?? []);
        this.isLoading.set(false);
        this.shouldScrollToBottom = true;
      },
      error: () => {
        this.isLoading.set(false);
      }
    });
  }

  scrollToBottom(): void {
    const el = this.messagesContainer?.nativeElement;
    if (el) {
      el.scrollTop = el.scrollHeight;
    }
  }

  onSendMessage(question: string): void {
    if (!this.id || this.isSending()) return;

    const conversationId = +this.id;

    const tempUserMsg: ConversationMessage = {
      id: Date.now(),
      conversationId,
      role: MessageRole.User,
      content: question,
      createdAt: new Date().toISOString()
    };
    this.messages.update((list) => [...list, tempUserMsg]);
    this.isSending.set(true);
    this.shouldScrollToBottom = true;

    this.chatService.sendMessage(conversationId, question).subscribe({
      next: (response) => {
        const assistantMsg: ConversationMessage = {
          id: response.assistantMessageId,
          conversationId,
          role: MessageRole.Assistant,
          content: response.answer,
          tokensUsed: response.tokensUsed,
          processingTimeMs: response.processingTimeMs,
          createdAt: new Date().toISOString(),
          sources: response.sources
        };
        this.messages.update((list) => {
          const updated = list.map((m) =>
            m.id === tempUserMsg.id
              ? { ...m, id: response.userMessageId }
              : m
          );
          return [...updated, assistantMsg];
        });
        this.isSending.set(false);
        this.shouldScrollToBottom = true;
      },
      error: (err: HttpErrorResponse) => {
        this.messages.update((list) =>
          list.filter((m) => m.id !== tempUserMsg.id)
        );
        this.isSending.set(false);

        const detail: string =
          err.error?.detail ?? err.error?.title ?? this.i18n.t('chat.thread.sendError');
        this.snackBar.open(detail, this.i18n.t('chat.thread.sendErrorClose'), {
          duration: 8000,
          panelClass: ['error-snackbar']
        });
      }
    });
  }
}
