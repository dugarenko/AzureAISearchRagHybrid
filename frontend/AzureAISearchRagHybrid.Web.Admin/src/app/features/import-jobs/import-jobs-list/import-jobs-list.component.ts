import { Component, OnInit, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { DatePipe } from '@angular/common';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { interval, switchMap, EMPTY } from 'rxjs';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatCardModule } from '@angular/material/card';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatSelectModule } from '@angular/material/select';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatSnackBar } from '@angular/material/snack-bar';
import { FormsModule } from '@angular/forms';
import { ImportJobService } from '../../../core/services/import-job.service';
import { DataSourceService } from '../../../core/services/data-source.service';
import { DataSource } from '../../../core/models/data-source.model';
import {
  ImportJob,
  ImportJobStatus,
  IMPORT_JOB_STATUS_LABEL_KEYS,
  IMPORT_JOB_STATUS_CSS
} from '../../../core/models/import-job.model';
import { AdminI18nService } from '../../../core/i18n/admin-i18n.service';

@Component({
  selector: 'app-import-jobs-list',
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
    MatProgressBarModule,
    MatProgressSpinnerModule,
    MatTooltipModule
  ],
  templateUrl: './import-jobs-list.component.html',
  styleUrl: './import-jobs-list.component.scss'
})
export class ImportJobsListComponent implements OnInit {
  private readonly importJobService = inject(ImportJobService);
  private readonly dataSourceService = inject(DataSourceService);
  private readonly router = inject(Router);
  private readonly snackBar = inject(MatSnackBar);
  private readonly destroyRef = takeUntilDestroyed();
  readonly i18n = inject(AdminI18nService);

  readonly jobs = signal<ImportJob[]>([]);
  readonly totalCount = signal(0);
  readonly isLoading = signal(false);
  readonly isStarting = signal(false);
  // '' = brak filtra (wszystkie); używamy pustego stringa zamiast null
  // bo Angular Material mat-select ma problemy z null jako wartością opcji
  readonly statusFilter = signal<ImportJobStatus | ''>('');
  readonly pageIndex = signal(0);
  readonly pageSize = signal(10);

  readonly dataSources = signal<DataSource[]>([]);
  readonly selectedDataSourceId = signal<number | null>(null);

  readonly displayedColumns = ['dataSourceName', 'status', 'progress', 'counts', 'createdAt', 'actions'];
  readonly IMPORT_JOB_STATUS_CSS = IMPORT_JOB_STATUS_CSS;
  readonly statusOptions = signal<Array<{ value: ImportJobStatus | ''; label: string }>>([]);

  ngOnInit(): void {
    this.refreshStatusOptions();
    this.loadJobs();
    this.loadDataSources();
    this.setupAutoRefresh();
  }

  loadDataSources(): void {
    this.dataSourceService.getDataSources().subscribe({
      next: items => {
        this.dataSources.set(items);
        // Automatycznie zaznacz pierwsze źródło danych jeśli żadne nie jest wybrane
        if (!this.selectedDataSourceId() && items.length > 0) {
          this.selectedDataSourceId.set(items[0].id);
        }
      }
    });
  }

  startImport(): void {
    const id = this.selectedDataSourceId();
    if (!id) return;
    this.isStarting.set(true);
    this.importJobService.startImportJob(id).subscribe({
      next: () => {
        this.isStarting.set(false);
        this.snackBar.open(this.i18n.t('importJobs.messages.started'), this.i18n.t('common.ok'), { duration: 3000 });
        this.pageIndex.set(0);
        this.loadJobs();
      },
      error: () => {
        this.isStarting.set(false);
        this.snackBar.open(this.i18n.t('importJobs.messages.startFailed'), this.i18n.t('common.close'), {
          duration: 4000,
          panelClass: ['snackbar-error']
        });
      }
    });
  }

  private refreshStatusOptions(): void {
    this.statusOptions.set([
      { value: '', label: this.i18n.t('importJobs.filter.all') },
      { value: ImportJobStatus.Pending, label: this.i18n.t(IMPORT_JOB_STATUS_LABEL_KEYS[ImportJobStatus.Pending]) },
      { value: ImportJobStatus.Running, label: this.i18n.t(IMPORT_JOB_STATUS_LABEL_KEYS[ImportJobStatus.Running]) },
      { value: ImportJobStatus.Completed, label: this.i18n.t(IMPORT_JOB_STATUS_LABEL_KEYS[ImportJobStatus.Completed]) },
      { value: ImportJobStatus.Failed, label: this.i18n.t(IMPORT_JOB_STATUS_LABEL_KEYS[ImportJobStatus.Failed]) },
      { value: ImportJobStatus.PartiallyCompleted, label: this.i18n.t(IMPORT_JOB_STATUS_LABEL_KEYS[ImportJobStatus.PartiallyCompleted]) },
      { value: ImportJobStatus.Cancelled, label: this.i18n.t(IMPORT_JOB_STATUS_LABEL_KEYS[ImportJobStatus.Cancelled]) }
    ]);
  }

  private setupAutoRefresh(): void {
    // Odświeżaj co 3s gdy są joby w stanie Pending lub Running
    interval(3000)
      .pipe(
        this.destroyRef,
        switchMap(() => {
          const hasActive = this.jobs().some(j =>
            j.status === ImportJobStatus.Running || j.status === ImportJobStatus.Pending
          );
          return hasActive ? this.importJobService.getImportJobs(this.buildParams()) : EMPTY;
        })
      )
      .subscribe(result => {
        this.jobs.set(result.items);
        this.totalCount.set(result.totalCount);
      });
  }

  private buildParams() {
    const status = this.statusFilter();
    return {
      page: this.pageIndex() + 1,
      pageSize: this.pageSize(),
      status: status !== '' ? status : undefined
    };
  }

  loadJobs(): void {
    this.isLoading.set(true);
    this.importJobService.getImportJobs(this.buildParams()).subscribe({
      next: result => {
        this.jobs.set(result.items);
        this.totalCount.set(result.totalCount);
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false)
    });
  }

  onStatusFilterChange(value: ImportJobStatus | ''): void {
    this.statusFilter.set(value);
    this.onFilterChange();
  }

  onFilterChange(): void {
    this.pageIndex.set(0);
    this.loadJobs();
  }

  onPageChange(event: PageEvent): void {
    this.pageIndex.set(event.pageIndex);
    this.pageSize.set(event.pageSize);
    this.loadJobs();
  }

  viewDetail(id: number): void {
    this.router.navigate([`/import-jobs/${id}`]);
  }

  cancelJob(id: number): void {
    this.importJobService.cancelImportJob(id).subscribe({
      next: () => {
        this.snackBar.open(this.i18n.t('importJobs.messages.cancelled'), this.i18n.t('common.ok'), { duration: 3000 });
        this.loadJobs();
      },
      error: () => {
        this.snackBar.open(this.i18n.t('importJobs.messages.cancelFailed'), this.i18n.t('common.close'), {
          duration: 4000,
          panelClass: ['snackbar-error']
        });
      }
    });
  }

  isRunning(job: ImportJob): boolean {
    return job.status === ImportJobStatus.Running;
  }

  isNothingToImport(job: ImportJob): boolean {
    return job.totalItems === 0 && job.status === ImportJobStatus.Completed;
  }

  getJobStatusLabel(job: ImportJob): string {
    return this.i18n.t(IMPORT_JOB_STATUS_LABEL_KEYS[job.status]);
  }

  getJobStatusCss(job: ImportJob): string {
    return IMPORT_JOB_STATUS_CSS[job.status];
  }

  getFailedCountLabel(failedCount: number): string {
    return this.i18n.t('importJobs.table.failedCount', { count: failedCount });
  }

  getSkippedCountLabel(skippedCount: number): string {
    return this.i18n.t('importJobs.table.skippedCount', { count: skippedCount });
  }
}
