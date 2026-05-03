import { Component, OnInit, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { DatePipe } from '@angular/common';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatCardModule } from '@angular/material/card';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MatDialog } from '@angular/material/dialog';
import { PromptTemplateService } from '../../../core/services/prompt-template.service';
import { PromptTemplate } from '../../../core/models/prompt-template.model';
import { ConfirmDialogComponent } from '../../../shared/confirm-dialog/confirm-dialog.component';
import { AdminI18nService } from '../../../core/i18n/admin-i18n.service';

@Component({
  selector: 'app-prompt-templates-list',
  standalone: true,
  imports: [
    DatePipe,
    MatTableModule,
    MatButtonModule,
    MatIconModule,
    MatChipsModule,
    MatCardModule,
    MatTooltipModule,
    MatProgressSpinnerModule
  ],
  templateUrl: './prompt-templates-list.component.html',
  styleUrl: './prompt-templates-list.component.scss'
})
export class PromptTemplatesListComponent implements OnInit {
  private readonly promptTemplateService = inject(PromptTemplateService);
  private readonly router = inject(Router);
  private readonly snackBar = inject(MatSnackBar);
  private readonly dialog = inject(MatDialog);
  readonly i18n = inject(AdminI18nService);

  readonly templates = signal<PromptTemplate[]>([]);
  readonly isLoading = signal(false);

  readonly displayedColumns = ['name', 'description', 'isDefault', 'isActive', 'modifiedAt', 'actions'];

  ngOnInit(): void {
    this.loadTemplates();
  }

  loadTemplates(): void {
    this.isLoading.set(true);
    this.promptTemplateService.getPromptTemplates().subscribe({
      next: items => {
        this.templates.set(items);
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false)
    });
  }

  navigateToNew(): void {
    this.router.navigate(['/prompt-templates/new']);
  }

  navigateToEdit(id: number): void {
    this.router.navigate([`/prompt-templates/${id}/edit`]);
  }

  deleteTemplate(template: PromptTemplate): void {
    const dialogRef = this.dialog.open(ConfirmDialogComponent, {
      data: {
        title: this.i18n.t('promptTemplates.delete.title'),
        message: this.i18n.t('promptTemplates.delete.message', { name: template.name }),
        confirmLabel: this.i18n.t('common.delete'),
        confirmColor: 'warn'
      }
    });

    dialogRef.afterClosed().subscribe(confirmed => {
      if (!confirmed) return;
      this.promptTemplateService.deletePromptTemplate(template.id).subscribe({
        next: () => {
          this.snackBar.open(this.i18n.t('promptTemplates.messages.deleted'), this.i18n.t('common.ok'), { duration: 3000 });
          this.loadTemplates();
        },
        error: () => {
          this.snackBar.open(this.i18n.t('promptTemplates.messages.deleteFailed'), this.i18n.t('common.close'), {
            duration: 4000,
            panelClass: ['snackbar-error']
          });
        }
      });
    });
  }

  truncate(text: string, maxLength = 60): string {
    if (!text) return '';
    return text.length > maxLength ? `${text.substring(0, maxLength)}…` : text;
  }
}
