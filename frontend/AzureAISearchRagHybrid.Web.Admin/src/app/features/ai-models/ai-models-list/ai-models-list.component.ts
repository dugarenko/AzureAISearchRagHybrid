import { Component, OnInit, inject, signal } from '@angular/core';
import { RouterModule } from '@angular/router';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatTooltipModule } from '@angular/material/tooltip';
import { AiModelsService } from '../../../core/services/ai-models.service';
import { AiModelDetail } from '../../../core/models/ai-models.model';
import { ConfirmDialogComponent } from '../../../shared/confirm-dialog/confirm-dialog.component';
import { AdminI18nService } from '../../../core/i18n/admin-i18n.service';

@Component({
  selector: 'app-ai-models-list',
  standalone: true,
  imports: [
    RouterModule,
    MatTableModule,
    MatButtonModule,
    MatIconModule,
    MatChipsModule,
    MatProgressSpinnerModule,
    MatDialogModule,
    MatTooltipModule
  ],
  templateUrl: './ai-models-list.component.html',
  styleUrl: './ai-models-list.component.scss'
})
export class AiModelsListComponent implements OnInit {
  private readonly aiModelsService = inject(AiModelsService);
  private readonly snackBar = inject(MatSnackBar);
  private readonly dialog = inject(MatDialog);
  readonly i18n = inject(AdminI18nService);

  readonly models = signal<AiModelDetail[]>([]);
  readonly isLoading = signal(false);

  readonly displayedColumns = ['name', 'typeName', 'isActive', 'sortOrder', 'actions'];

  ngOnInit(): void {
    this.loadModels();
  }

  loadModels(): void {
    this.isLoading.set(true);
    this.aiModelsService.getAllAiModels().subscribe({
      next: data => { this.models.set(data); this.isLoading.set(false); },
      error: () => this.isLoading.set(false)
    });
  }

  deleteModel(model: AiModelDetail): void {
    const ref = this.dialog.open(ConfirmDialogComponent, {
      data: {
        title: this.i18n.t('aiModels.delete.title'),
        message: this.i18n.t('aiModels.delete.message', { name: model.name })
      }
    });

    ref.afterClosed().subscribe(confirmed => {
      if (!confirmed) return;
      this.aiModelsService.deleteAiModel(model.id).subscribe({
        next: () => {
          this.models.update(list => list.filter(m => m.id !== model.id));
          this.snackBar.open(this.i18n.t('aiModels.messages.deleted', { name: model.name }), this.i18n.t('common.ok'), { duration: 3000 });
        },
        error: (err) => {
          const msg = err?.error?.detail ?? this.i18n.t('aiModels.messages.deleteFailed');
          this.snackBar.open(msg, this.i18n.t('common.close'), { duration: 5000, panelClass: ['snackbar-error'] });
        }
      });
    });
  }
}
