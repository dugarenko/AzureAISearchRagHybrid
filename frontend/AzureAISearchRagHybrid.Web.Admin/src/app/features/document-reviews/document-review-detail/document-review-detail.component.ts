import { Component, OnInit, inject, signal } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { DatePipe } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatDividerModule } from '@angular/material/divider';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSelectModule } from '@angular/material/select';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MatDialog } from '@angular/material/dialog';

import { DocumentReviewService } from '../../../core/services/document-review.service';
import {
  DocumentReviewDetail,
  DOCUMENT_REVIEW_STATUS_LABEL_KEYS,
  DOCUMENT_REVIEW_STATUS_CSS
} from '../../../core/models/document-review.model';
import { DataSourceService } from '../../../core/services/data-source.service';
import { DataSource } from '../../../core/models/data-source.model';
import { ConfirmDialogComponent } from '../../../shared/confirm-dialog/confirm-dialog.component';
import { AdminI18nService } from '../../../core/i18n/admin-i18n.service';

@Component({
  selector: 'app-document-review-detail',
  standalone: true,
  imports: [
    DatePipe,
    ReactiveFormsModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatChipsModule,
    MatDividerModule,
    MatFormFieldModule,
    MatInputModule,
    MatProgressSpinnerModule,
    MatSelectModule
  ],
  templateUrl: './document-review-detail.component.html',
  styleUrl: './document-review-detail.component.scss'
})
export class DocumentReviewDetailComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly reviewService = inject(DocumentReviewService);
  private readonly dataSourceService = inject(DataSourceService);
  private readonly snackBar = inject(MatSnackBar);
  private readonly dialog = inject(MatDialog);
  private readonly fb = inject(FormBuilder);
  readonly i18n = inject(AdminI18nService);

  readonly document = signal<DocumentReviewDetail | null>(null);
  readonly isLoading = signal(false);
  readonly isActing = signal(false);
  readonly showRejectForm = signal(false);
  readonly dataSources = signal<DataSource[]>([]);
  readonly selectedDataSourceId = signal<number | null>(null);
  readonly DOCUMENT_REVIEW_STATUS_CSS = DOCUMENT_REVIEW_STATUS_CSS;

  readonly rejectForm = this.fb.group({
    reason: ['', [Validators.required, Validators.maxLength(1000)]]
  });

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    if (id) this.loadDetail(id);
    this.loadDataSources();
  }

  private loadDataSources(): void {
    this.dataSourceService.getDataSources(false).subscribe({
      next: sources => this.dataSources.set(sources)
    });
  }

  private loadDetail(id: number): void {
    this.isLoading.set(true);
    this.reviewService.getReviewDetail(id).subscribe({
      next: doc => {
        this.document.set(doc);
        this.isLoading.set(false);
      },
      error: () => {
        this.isLoading.set(false);
        this.router.navigate(['/document-reviews']);
      }
    });
  }

  get isAwaitingReview(): boolean {
    return this.document()?.status === 'AwaitingReview';
  }

  getStatusLabel(status: string): string {
    const key = DOCUMENT_REVIEW_STATUS_LABEL_KEYS[status];
    return key ? this.i18n.t(key) : status;
  }

  approve(): void {
    const doc = this.document();
    if (!doc) return;

    const dataSourceId = this.selectedDataSourceId();
    if (!dataSourceId) {
      this.snackBar.open(this.i18n.t('documentReviews.approve.noDataSource'), this.i18n.t('common.close'), {
        duration: 4000,
        panelClass: ['snackbar-error']
      });
      return;
    }

    const dialogRef = this.dialog.open(ConfirmDialogComponent, {
      data: {
        title: this.i18n.t('documentReviews.approve.title'),
        message: this.i18n.t('documentReviews.approve.message', { fileName: doc.fileName }),
        confirmLabel: this.i18n.t('documentReviews.approve.confirm'),
        confirmColor: 'primary'
      }
    });

    dialogRef.afterClosed().subscribe(confirmed => {
      if (!confirmed) return;
      this.isActing.set(true);
      this.reviewService.approveDocument(doc.id, dataSourceId).subscribe({
        next: () => {
          this.snackBar.open(this.i18n.t('documentReviews.messages.approved'), this.i18n.t('common.ok'), { duration: 3000 });
          this.router.navigate(['/document-reviews']);
        },
        error: () => {
          this.isActing.set(false);
          this.snackBar.open(this.i18n.t('documentReviews.messages.approveFailed'), this.i18n.t('common.close'), {
            duration: 4000,
            panelClass: ['snackbar-error']
          });
        }
      });
    });
  }

  toggleRejectForm(): void {
    this.showRejectForm.update(v => !v);
    if (!this.showRejectForm()) {
      this.rejectForm.reset();
    }
  }

  submitReject(): void {
    if (this.rejectForm.invalid) return;
    const doc = this.document();
    if (!doc) return;

    const reason = this.rejectForm.getRawValue().reason ?? '';
    this.isActing.set(true);
    this.reviewService.rejectDocument(doc.id, { reason }).subscribe({
      next: () => {
        this.snackBar.open(this.i18n.t('documentReviewDetail.messages.rejected'), this.i18n.t('common.ok'), { duration: 3000 });
        this.router.navigate(['/document-reviews']);
      },
      error: () => {
        this.isActing.set(false);
        this.snackBar.open(this.i18n.t('documentReviewDetail.messages.rejectFailed'), this.i18n.t('common.close'), {
          duration: 4000,
          panelClass: ['snackbar-error']
        });
      }
    });
  }

  formatFileSize(bytes: number): string {
    if (bytes < 1024) return `${bytes} B`;
    if (bytes < 1024 * 1024) return `${(bytes / 1024).toFixed(1)} KB`;
    return `${(bytes / 1024 / 1024).toFixed(1)} MB`;
  }

  onBack(): void {
    this.router.navigate(['/document-reviews']);
  }
}
