import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatDialogModule, MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { AdminI18nService } from '../../core/i18n/admin-i18n.service';

export interface ResolveIncidentDialogData {
  incidentId: number;
  userEmail: string;
}

@Component({
  selector: 'app-resolve-incident-dialog',
  standalone: true,
  imports: [FormsModule, MatDialogModule, MatButtonModule, MatFormFieldModule, MatInputModule],
  template: `
    <h2 mat-dialog-title>{{ i18n.t('incidents.resolve.title') }}</h2>
    <mat-dialog-content>
      <p>{{ i18n.t('incidents.resolve.message', { email: data.userEmail }) }}</p>
      <mat-form-field appearance="outline" class="full-width">
        <mat-label>{{ i18n.t('incidents.resolve.notePlaceholder') }}</mat-label>
        <textarea matInput [(ngModel)]="resolutionNote" rows="3"
          [placeholder]="i18n.t('incidents.resolve.notePlaceholder')">
        </textarea>
      </mat-form-field>
    </mat-dialog-content>
    <mat-dialog-actions align="end">
      <button mat-button [mat-dialog-close]="undefined">{{ i18n.t('common.cancel') }}</button>
      <button mat-raised-button color="warn" (click)="confirm()">
        {{ i18n.t('incidents.resolve.confirm') }}
      </button>
    </mat-dialog-actions>
  `,
  styles: ['.full-width { width: 100%; margin-top: 8px; }']
})
export class ResolveIncidentDialogComponent {
  readonly i18n = inject(AdminI18nService);
  readonly data = inject<ResolveIncidentDialogData>(MAT_DIALOG_DATA);
  private readonly dialogRef = inject(MatDialogRef<ResolveIncidentDialogComponent>);

  resolutionNote = '';

  confirm(): void {
    this.dialogRef.close(this.resolutionNote);
  }
}
