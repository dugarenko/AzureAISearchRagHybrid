import { Component, OnInit, inject, signal } from '@angular/core';
import { RouterModule } from '@angular/router';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatChipsModule } from '@angular/material/chips';
import { MatTooltipModule } from '@angular/material/tooltip';
import { SearchIndexService } from '../../../core/services/search-index.service';
import { SearchIndex } from '../../../core/models/search-index.model';
import { ConfirmDialogComponent } from '../../../shared/confirm-dialog/confirm-dialog.component';
import { AdminI18nService } from '../../../core/i18n/admin-i18n.service';

@Component({
  selector: 'app-search-indexes-list',
  standalone: true,
  imports: [
    RouterModule,
    MatTableModule,
    MatButtonModule,
    MatIconModule,
    MatProgressSpinnerModule,
    MatDialogModule,
    MatChipsModule,
    MatTooltipModule
  ],
  templateUrl: './search-indexes-list.component.html',
  styleUrl: './search-indexes-list.component.scss'
})
export class SearchIndexesListComponent implements OnInit {
  private readonly searchIndexService = inject(SearchIndexService);
  private readonly snackBar = inject(MatSnackBar);
  private readonly dialog = inject(MatDialog);
  readonly i18n = inject(AdminI18nService);

  readonly indexes = signal<SearchIndex[]>([]);
  readonly isLoading = signal(false);

  readonly displayedColumns = ['name', 'isActive', 'sortOrder', 'actions'];

  ngOnInit(): void {
    this.loadIndexes();
  }

  loadIndexes(): void {
    this.isLoading.set(true);
    this.searchIndexService.getSearchIndexes().subscribe({
      next: data => { this.indexes.set(data); this.isLoading.set(false); },
      error: () => this.isLoading.set(false)
    });
  }

  deleteIndex(index: SearchIndex): void {
    const ref = this.dialog.open(ConfirmDialogComponent, {
      data: {
        title: this.i18n.t('searchIndexes.delete.title'),
        message: this.i18n.t('searchIndexes.delete.message', { name: index.name })
      }
    });

    ref.afterClosed().subscribe(confirmed => {
      if (!confirmed) return;
      this.searchIndexService.deleteSearchIndex(index.id).subscribe({
        next: () => {
          this.indexes.update(list => list.filter(i => i.id !== index.id));
          this.snackBar.open(this.i18n.t('searchIndexes.messages.deleted', { name: index.name }), this.i18n.t('common.ok'), { duration: 3000 });
        },
        error: (err) => {
          const msg = err?.error?.detail ?? this.i18n.t('searchIndexes.messages.deleteFailed');
          this.snackBar.open(msg, this.i18n.t('common.close'), { duration: 5000, panelClass: ['snackbar-error'] });
        }
      });
    });
  }
}
