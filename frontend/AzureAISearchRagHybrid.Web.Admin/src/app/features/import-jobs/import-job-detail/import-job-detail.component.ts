import { Component, OnInit, inject, signal } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { DatePipe } from '@angular/common';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { interval, switchMap, EMPTY } from 'rxjs';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatDividerModule } from '@angular/material/divider';
import { MatTableModule } from '@angular/material/table';
import { MatTooltipModule } from '@angular/material/tooltip';
import { ImportJobService } from '../../../core/services/import-job.service';
import {
  ImportJob,
  ImportJobStatus,
  ImportJobItemStatus,
  IMPORT_JOB_STATUS_LABEL_KEYS,
  IMPORT_JOB_STATUS_CSS,
  IMPORT_JOB_ITEM_STATUS_CSS
} from '../../../core/models/import-job.model';
import { AdminI18nService } from '../../../core/i18n/admin-i18n.service';

@Component({
  selector: 'app-import-job-detail',
  standalone: true,
  imports: [
    DatePipe,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatChipsModule,
    MatProgressBarModule,
    MatProgressSpinnerModule,
    MatDividerModule,
    MatTableModule,
    MatTooltipModule
  ],
  templateUrl: './import-job-detail.component.html',
  styleUrl: './import-job-detail.component.scss'
})
export class ImportJobDetailComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly importJobService = inject(ImportJobService);
  private readonly destroyRef = takeUntilDestroyed();
  readonly i18n = inject(AdminI18nService);

  readonly job = signal<ImportJob | null>(null);
  readonly isLoading = signal(false);
  readonly IMPORT_JOB_STATUS_CSS = IMPORT_JOB_STATUS_CSS;
  readonly IMPORT_JOB_ITEM_STATUS_CSS = IMPORT_JOB_ITEM_STATUS_CSS;
  readonly itemColumns = ['title', 'status', 'errorMessage', 'processingTimeMs'];

  private jobId = 0;

  ngOnInit(): void {
    this.jobId = Number(this.route.snapshot.params['id']);
    if (this.jobId) {
      this.loadJob(this.jobId);
      this.setupAutoRefresh();
    }
  }

  private loadJob(id: number): void {
    this.isLoading.set(true);
    this.importJobService.getImportJob(id).subscribe({
      next: job => {
        this.job.set(job);
        this.isLoading.set(false);
      },
      error: () => {
        this.isLoading.set(false);
        this.router.navigate(['/import-jobs']);
      }
    });
  }

  private setupAutoRefresh(): void {
    interval(3000)
      .pipe(
        this.destroyRef,
        switchMap(() => {
          const current = this.job();
          if (!current || current.isCompleted) return EMPTY;
          return this.importJobService.getImportJob(this.jobId);
        })
      )
      .subscribe(job => this.job.set(job));
  }

  isFailed(job: ImportJob): boolean {
    return job.status === ImportJobStatus.Failed;
  }

  isNothingToImport(job: ImportJob): boolean {
    return job.totalItems === 0 && job.isCompleted;
  }

  getItemStatusCss(status: ImportJobItemStatus): string {
    return IMPORT_JOB_ITEM_STATUS_CSS[status] ?? '';
  }

  getItemStatusLabel(status: ImportJobItemStatus): string {
    return status;
  }

  formatMs(ms?: number): string {
    if (!ms) return '—';
    return ms < 1000 ? `${ms} ms` : `${(ms / 1000).toFixed(1)} s`;
  }

  isRunning(job: ImportJob): boolean {
    return job.status === ImportJobStatus.Running;
  }

  getJobStatusLabel(job: ImportJob): string {
    return this.i18n.t(IMPORT_JOB_STATUS_LABEL_KEYS[job.status]);
  }

  getJobStatusCss(job: ImportJob): string {
    return IMPORT_JOB_STATUS_CSS[job.status];
  }

  goBack(): void {
    this.router.navigate(['/import-jobs']);
  }
}
