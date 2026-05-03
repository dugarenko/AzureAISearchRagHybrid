import { Component, inject } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatDialogModule, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { MatTabsModule } from '@angular/material/tabs';
import { AdminI18nService } from '../../core/i18n/admin-i18n.service';

export interface PromptPreviewData {
  name: string;
  systemPrompt: string;
  contextTemplate: string;
}

@Component({
  selector: 'app-prompt-preview-dialog',
  standalone: true,
  imports: [MatDialogModule, MatButtonModule, MatTabsModule],
  template: `
    <h2 mat-dialog-title>{{ title }}</h2>
    <mat-dialog-content class="preview-content">
      <mat-tab-group>
        <mat-tab [label]="i18n.t('promptTemplates.preview.systemPromptTab')">
          <pre class="prompt-text">{{ data.systemPrompt }}</pre>
        </mat-tab>
        <mat-tab [label]="i18n.t('promptTemplates.preview.contextTemplateTab')">
          <pre class="prompt-text">{{ data.contextTemplate }}</pre>
        </mat-tab>
      </mat-tab-group>
    </mat-dialog-content>
    <mat-dialog-actions align="end">
      <button mat-raised-button mat-dialog-close color="primary">{{ i18n.t('common.close') }}</button>
    </mat-dialog-actions>
  `,
  styles: [`
    .preview-content { min-width: 500px; max-width: 700px; }
    .prompt-text {
      white-space: pre-wrap;
      word-break: break-word;
      font-family: 'Fira Code', Consolas, monospace;
      font-size: 0.85rem;
      color: var(--chat-assistant-bubble-color, var(--text-primary));
      background: var(--chat-assistant-bubble-bg, var(--bg-surface-muted));
      border: 1px solid var(--chat-assistant-bubble-border, var(--border-subtle));
      border-radius: 12px;
      padding: 16px;
      margin: 16px 0;
      max-height: 400px;
      overflow-y: auto;
    }
  `]
})
export class PromptPreviewDialogComponent {
  readonly i18n = inject(AdminI18nService);
  readonly data = inject<PromptPreviewData>(MAT_DIALOG_DATA);

  get title(): string {
    return this.i18n.t('promptTemplates.preview.title', { name: this.data.name });
  }
}
