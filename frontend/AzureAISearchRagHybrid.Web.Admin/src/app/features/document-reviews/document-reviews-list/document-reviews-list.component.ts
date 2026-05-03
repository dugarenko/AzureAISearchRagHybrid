import { Component, OnInit, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatCardModule } from '@angular/material/card';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatSelectModule } from '@angular/material/select';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatTooltipModule } from '@angular/material/tooltip';
import { DocumentReviewService } from '../../../core/services/document-review.service';
import {
  DocumentReviewSummary,
  DOCUMENT_REVIEW_STATUS_LABEL_KEYS,
  DOCUMENT_REVIEW_STATUS_CSS
} from '../../../core/models/document-review.model';
import { AdminI18nService } from '../../../core/i18n/admin-i18n.service';

@Component({
  selector: 'app-document-reviews-list',
  standalone: true,
  imports: [
    DatePipe,
    FormsModule,
    MatTableModule,
    MatButtonModule,
    MatIconModule,
    MatChipsModule,
    MatCardModule,
    MatPaginatorModule,
    MatSelectModule,
    MatFormFieldModule,
    MatProgressSpinnerModule,
    MatTooltipModule
  ],
  templateUrl: './document-reviews-list.component.html',
  styleUrl: './document-reviews-list.component.scss'
})
export class DocumentReviewsListComponent implements OnInit {
  private readonly reviewService = inject(DocumentReviewService);
  private readonly router = inject(Router);
  readonly i18n = inject(AdminI18nService);

  readonly documents = signal<DocumentReviewSummary[]>([]);
  readonly totalCount = signal(0);
  readonly isLoading = signal(false);
  readonly statusFilter = signal<string>('AwaitingReview');
  readonly pageIndex = signal(0);
  readonly pageSize = signal(10);

  readonly displayedColumns = ['fileName', 'uploadedBy', 'fileSize', 'status', 'createdAt', 'actions'];
  readonly DOCUMENT_REVIEW_STATUS_CSS = DOCUMENT_REVIEW_STATUS_CSS;

  readonly statusOptions = [
    { value: 'AwaitingReview', labelKey: DOCUMENT_REVIEW_STATUS_LABEL_KEYS['AwaitingReview'] },
    { value: 'Approved', labelKey: DOCUMENT_REVIEW_STATUS_LABEL_KEYS['Approved'] },
    { value: 'Rejected', labelKey: DOCUMENT_REVIEW_STATUS_LABEL_KEYS['Rejected'] },
    { value: 'Indexing', labelKey: DOCUMENT_REVIEW_STATUS_LABEL_KEYS['Indexing'] },
    { value: 'Indexed', labelKey: DOCUMENT_REVIEW_STATUS_LABEL_KEYS['Indexed'] },
    { value: 'IndexFailed', labelKey: DOCUMENT_REVIEW_STATUS_LABEL_KEYS['IndexFailed'] }
  ];

  ngOnInit(): void {
    this.loadDocuments();
  }

  loadDocuments(): void {
    this.isLoading.set(true);
    this.reviewService.getReviewQueue({
      page: this.pageIndex() + 1,
      pageSize: this.pageSize(),
      status: this.statusFilter()
    }).subscribe({
      next: result => {
        this.documents.set(result.items);
        this.totalCount.set(result.totalCount);
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false)
    });
  }

  onFilterChange(): void {
    this.pageIndex.set(0);
    this.loadDocuments();
  }

  onPageChange(event: PageEvent): void {
    this.pageIndex.set(event.pageIndex);
    this.pageSize.set(event.pageSize);
    this.loadDocuments();
  }

  viewDetail(id: number): void {
    this.router.navigate([`/document-reviews/${id}`]);
  }

  getStatusLabel(status: string): string {
    const key = DOCUMENT_REVIEW_STATUS_LABEL_KEYS[status];
    return key ? this.i18n.t(key) : status;
  }

  formatFileSize(bytes: number): string {
    if (bytes < 1024) return `${bytes} B`;
    if (bytes < 1024 * 1024) return `${(bytes / 1024).toFixed(1)} KB`;
    return `${(bytes / 1024 / 1024).toFixed(1)} MB`;
  }
}
