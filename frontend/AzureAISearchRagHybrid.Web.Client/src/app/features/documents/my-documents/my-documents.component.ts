import { ChangeDetectionStrategy, Component, OnInit, computed, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { from, concatMap } from 'rxjs';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatChipsModule } from '@angular/material/chips';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { DocumentService } from '../../../core/services/document.service';
import { DocumentUpload, DOCUMENT_STATUS_COLORS, UploadDocumentRequest } from '../../../core/models/document.model';
import { ClientI18nService } from '../../../core/i18n/client-i18n.service';

const ACCEPTED_TYPES = ['text/plain'];
const MAX_FILE_SIZE = 5 * 1024 * 1024;

export type QueueItemStatus = 'pending' | 'uploading' | 'success' | 'error';

export interface UploadQueueItem {
  name: string;
  size: number;
  status: QueueItemStatus;
}

@Component({
  selector: 'app-my-documents',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    CommonModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatProgressSpinnerModule,
    MatChipsModule,
    MatSnackBarModule,
    MatTooltipModule,
    MatPaginatorModule
  ],
  templateUrl: './my-documents.component.html',
  styleUrls: ['./my-documents.component.scss']
})
export class MyDocumentsComponent implements OnInit {
  private readonly documentService = inject(DocumentService);
  private readonly snackBar = inject(MatSnackBar);
  private readonly router = inject(Router);
  readonly i18n = inject(ClientI18nService);

  readonly documents = signal<DocumentUpload[]>([]);
  readonly totalCount = signal(0);
  readonly page = signal(1);
  readonly pageSize = signal(10);
  readonly isLoading = signal(false);
  readonly isDragOver = signal(false);

  readonly uploadQueue = signal<UploadQueueItem[]>([]);
  readonly isUploading = computed(() =>
    this.uploadQueue().some(i => i.status === 'uploading' || i.status === 'pending')
  );
  readonly hasQueue = computed(() => this.uploadQueue().length > 0);
  readonly successCount = computed(() => this.uploadQueue().filter(i => i.status === 'success').length);
  readonly errorCount = computed(() => this.uploadQueue().filter(i => i.status === 'error').length);

  readonly isEmpty = computed(() => !this.isLoading() && this.documents().length === 0);

  ngOnInit(): void {
    this.loadDocuments();
  }

  loadDocuments(): void {
    this.isLoading.set(true);
    this.documentService.getMyDocuments(this.page(), this.pageSize()).subscribe({
      next: result => {
        this.documents.set(result.items);
        this.totalCount.set(result.totalCount);
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false)
    });
  }

  onPageChange(event: PageEvent): void {
    this.page.set(event.pageIndex + 1);
    this.pageSize.set(event.pageSize);
    this.loadDocuments();
  }

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (input.files?.length) {
      this.enqueueFiles(Array.from(input.files));
    }
    input.value = '';
  }

  onDragOver(event: DragEvent): void {
    event.preventDefault();
    this.isDragOver.set(true);
  }

  onDragLeave(): void {
    this.isDragOver.set(false);
  }

  onDrop(event: DragEvent): void {
    event.preventDefault();
    this.isDragOver.set(false);
    const files = event.dataTransfer?.files;
    if (files?.length) {
      this.enqueueFiles(Array.from(files));
    }
  }

  dismissQueue(): void {
    this.uploadQueue.set([]);
  }

  getStatusLabel(status: string): string {
    return this.i18n.t(`documentStatus.${status}`);
  }

  getStatusColor(status: string): 'primary' | 'accent' | 'warn' {
    return DOCUMENT_STATUS_COLORS[status] ?? 'primary';
  }

  formatFileSize(bytes: number): string {
    if (bytes < 1024) return `${bytes} B`;
    if (bytes < 1024 * 1024) return `${(bytes / 1024).toFixed(1)} KB`;
    return `${(bytes / 1024 / 1024).toFixed(1)} MB`;
  }

  onBack(): void {
    this.router.navigate(['/chat']);
  }

  private enqueueFiles(files: File[]): void {
    const valid: File[] = [];

    for (const file of files) {
      if (!ACCEPTED_TYPES.includes(file.type)) {
        this.snackBar.open(
          `${this.i18n.t('documents.error.invalidType')} (${file.name})`,
          'OK',
          { duration: 4000, panelClass: ['snack-error'] }
        );
        continue;
      }
      if (file.size > MAX_FILE_SIZE) {
        this.snackBar.open(
          `${this.i18n.t('documents.error.fileTooLarge')} (${file.name})`,
          'OK',
          { duration: 4000, panelClass: ['snack-error'] }
        );
        continue;
      }
      valid.push(file);
    }

    if (!valid.length) return;

    const startIndex = this.uploadQueue().length;
    this.uploadQueue.update(q => [
      ...q,
      ...valid.map(f => ({ name: f.name, size: f.size, status: 'pending' as QueueItemStatus }))
    ]);

    from(valid).pipe(
      concatMap((file, i) => {
        this.setStatus(startIndex + i, 'uploading');
        return new Promise<void>(resolve => this.readAndUpload(file, startIndex + i, resolve));
      })
    ).subscribe({
      complete: () => {
        this.page.set(1);
        this.loadDocuments();
      }
    });
  }

  private readAndUpload(file: File, index: number, done: () => void): void {
    const reader = new FileReader();
    reader.onload = () => {
      const request: UploadDocumentRequest = {
        fileName: file.name,
        fileSizeBytes: file.size,
        contentType: file.type,
        content: reader.result as string
      };
      this.documentService.uploadDocument(request).subscribe({
        next: () => { this.setStatus(index, 'success'); done(); },
        error: () => { this.setStatus(index, 'error'); done(); }
      });
    };
    reader.onerror = () => { this.setStatus(index, 'error'); done(); };
    reader.readAsText(file, 'UTF-8');
  }

  private setStatus(index: number, status: QueueItemStatus): void {
    this.uploadQueue.update(q =>
      q.map((item, i) => i === index ? { ...item, status } : item)
    );
  }
}
