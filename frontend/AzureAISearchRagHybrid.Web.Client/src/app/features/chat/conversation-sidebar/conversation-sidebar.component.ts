import {
  Component,
  OnInit,
  Output,
  EventEmitter,
  signal,
  inject,
  ChangeDetectionStrategy
} from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { Router, RouterModule } from '@angular/router';

import { MatListModule } from '@angular/material/list';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatTooltipModule } from '@angular/material/tooltip';

import { ConversationService } from '../../../core/services/conversation.service';
import { Conversation } from '../../../core/models/conversation.model';
import { ClientI18nService } from '../../../core/i18n/client-i18n.service';
import { UserSettingsService } from '../../../core/services/user-settings.service';

@Component({
    selector: 'app-conversation-sidebar',
    changeDetection: ChangeDetectionStrategy.OnPush,
    imports: [
        CommonModule,
        DatePipe,
        RouterModule,
        MatListModule,
        MatButtonModule,
        MatIconModule,
        MatProgressSpinnerModule,
        MatTooltipModule
    ],
    templateUrl: './conversation-sidebar.component.html',
    styleUrls: ['./conversation-sidebar.component.scss']
})
export class ConversationSidebarComponent implements OnInit {
  @Output() conversationSelected = new EventEmitter<number>();

  private readonly conversationService = inject(ConversationService);
  private readonly userSettingsService = inject(UserSettingsService);
  private readonly router = inject(Router);
  readonly i18n = inject(ClientI18nService);

  readonly conversations = signal<Conversation[]>([]);
  readonly isLoading = signal<boolean>(false);
  readonly selectedId = signal<number | null>(null);
  readonly editingId = signal<number | null>(null);
  readonly editingTitle = signal<string>('');
  private _cancelledEdit = false;

  ngOnInit(): void {
    this.loadConversations();
  }

  loadConversations(): void {
    this.isLoading.set(true);
    this.conversationService.getConversations().subscribe({
      next: (result) => {
        this.conversations.set(result.items);
        this.isLoading.set(false);
      },
      error: () => {
        this.isLoading.set(false);
      }
    });
  }

  onCreateNew(): void {
    const defaultTitle = this.resolveDefaultConversationTitle();
    this.conversationService.createConversation(defaultTitle).subscribe({
      next: (conv) => {
        this.conversations.update((list) => [conv, ...list]);
        this.onSelectConversation(conv.id);
        this._startEdit(conv.id, conv.title, 50);
      }
    });
  }

  onSelectConversation(id: number): void {
    this.selectedId.set(id);
    this.conversationSelected.emit(id);
    this.router.navigate(['/chat', id]);
  }

  onItemClick(id: number): void {
    if (this.editingId() === id) return;
    this.onSelectConversation(id);
  }

  onStartEdit(id: number, currentTitle: string, event: MouseEvent): void {
    event.stopPropagation();
    this._startEdit(id, currentTitle, 0);
  }

  onConfirmEdit(id: number): void {
    if (this.editingId() !== id) return;
    const newTitle = this.editingTitle().trim();
    this.editingId.set(null);
    if (!newTitle) return;
    const original = this.conversations().find((c) => c.id === id)?.title;
    if (newTitle === original) return;
    this.conversationService.updateConversationTitle(id, newTitle).subscribe({
      next: (updated) => {
        this.conversations.update((list) =>
          list.map((c) => (c.id === id ? { ...c, title: updated.title } : c))
        );
      }
    });
  }

  onCancelEdit(event?: Event): void {
    event?.stopPropagation();
    this._cancelledEdit = true;
    this.editingId.set(null);
  }

  onEditBlur(id: number): void {
    if (this._cancelledEdit) {
      this._cancelledEdit = false;
      return;
    }
    this.onConfirmEdit(id);
  }

  private _startEdit(id: number, title: string, delay: number): void {
    this._cancelledEdit = false;
    this.editingId.set(id);
    this.editingTitle.set(title);
    setTimeout(() => {
      const input = document.querySelector<HTMLInputElement>('.edit-input');
      input?.focus();
      input?.select();
    }, delay);
  }

  onDeleteConversation(id: number, event: MouseEvent): void {
    event.stopPropagation();
    this.conversationService.deleteConversation(id).subscribe({
      next: () => {
        this.conversations.update((list) => list.filter((c) => c.id !== id));
        if (this.selectedId() === id) {
          this.selectedId.set(null);
          this.router.navigate(['/chat']);
        }
      },
      error: (err) => {
        if (err?.status === 404) {
          this.conversations.update((list) => list.filter((c) => c.id !== id));
          if (this.selectedId() === id) {
            this.selectedId.set(null);
            this.router.navigate(['/chat']);
          }
        }
      }
    });
  }

  private resolveDefaultConversationTitle(): string {
    const configuredTitle = this.userSettingsService.settings().defaultConversationTitle?.trim();
    if (configuredTitle) {
      return configuredTitle;
    }

    return this.i18n.t('chat.sidebar.newConversation');
  }
}
