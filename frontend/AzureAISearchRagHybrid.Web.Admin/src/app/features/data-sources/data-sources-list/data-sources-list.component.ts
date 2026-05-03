import { Component, OnInit, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { DatePipe } from '@angular/common';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatCardModule } from '@angular/material/card';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MatDialog } from '@angular/material/dialog';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { DataSourceService } from '../../../core/services/data-source.service';
import { ImportJobService } from '../../../core/services/import-job.service';
import { DataSource } from '../../../core/models/data-source.model';
import { ConfirmDialogComponent } from '../../../shared/confirm-dialog/confirm-dialog.component';
import { AdminI18nService } from '../../../core/i18n/admin-i18n.service';

@Component({
  selector: 'app-data-sources-list',
  standalone: true,
  imports: [
    DatePipe,
    MatTableModule,
    MatButtonModule,
    MatIconModule,
    MatChipsModule,
    MatCardModule,
    MatPaginatorModule,
    MatTooltipModule,
    MatProgressSpinnerModule
  ],
  templateUrl: './data-sources-list.component.html',
  styleUrl: './data-sources-list.component.scss'
})
export class DataSourcesListComponent implements OnInit {
  private readonly dataSourceService = inject(DataSourceService);
  private readonly importJobService = inject(ImportJobService);
  private readonly router = inject(Router);
  private readonly snackBar = inject(MatSnackBar);
  private readonly dialog = inject(MatDialog);
  readonly i18n = inject(AdminI18nService);

  readonly dataSources = signal<DataSource[]>([]);
  readonly isLoading = signal(false);
  readonly pageSize = signal(10);
  readonly pageIndex = signal(0);

  readonly displayedColumns = ['name', 'type', 'status', 'documentCount', 'modifiedAt', 'actions'];

  ngOnInit(): void {
    this.loadDataSources();
  }

  loadDataSources(): void {
    this.isLoading.set(true);
    this.dataSourceService.getDataSources().subscribe({
      next: items => {
        this.dataSources.set(items);
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false)
    });
  }

  get pagedData(): DataSource[] {
    const start = this.pageIndex() * this.pageSize();
    return this.dataSources().slice(start, start + this.pageSize());
  }

  onPageChange(event: PageEvent): void {
    this.pageIndex.set(event.pageIndex);
    this.pageSize.set(event.pageSize);
  }

  navigateToNew(): void {
    this.router.navigate(['/data-sources/new']);
  }

  navigateToEdit(id: number): void {
    this.router.navigate([`/data-sources/${id}/edit`]);
  }

  startImport(id: number): void {
    this.importJobService.startImportJob(id).subscribe({
      next: () => {
        this.snackBar.open(this.i18n.t('dataSources.messages.importStarted'), this.i18n.t('common.ok'), { duration: 3000 });
        this.router.navigate(['/import-jobs']);
      },
      error: () => {
        this.snackBar.open(this.i18n.t('dataSources.messages.importFailed'), this.i18n.t('common.close'), {
          duration: 4000,
          panelClass: ['snackbar-error']
        });
      }
    });
  }

  deleteDataSource(item: DataSource): void {
    const dialogRef = this.dialog.open(ConfirmDialogComponent, {
      data: {
        title: this.i18n.t('dataSources.delete.title'),
        message: this.i18n.t('dataSources.delete.message', { name: item.name }),
        confirmLabel: this.i18n.t('common.delete'),
        confirmColor: 'warn'
      }
    });

    dialogRef.afterClosed().subscribe(confirmed => {
      if (!confirmed) return;
      this.dataSourceService.deleteDataSource(item.id).subscribe({
        next: () => {
          this.snackBar.open(this.i18n.t('dataSources.messages.deleted'), this.i18n.t('common.ok'), { duration: 3000 });
          this.loadDataSources();
        },
        error: () => {
          this.snackBar.open(this.i18n.t('dataSources.messages.deleteFailed'), this.i18n.t('common.close'), {
            duration: 4000,
            panelClass: ['snackbar-error']
          });
        }
      });
    });
  }
}
