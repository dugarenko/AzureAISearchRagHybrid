import { ChangeDetectionStrategy, Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { Router } from '@angular/router';
import { UserSettingsService } from '../../../core/services/user-settings.service';
import { UserSettings } from '../../../core/models/user-settings.model';
import { ClientI18nService } from '../../../core/i18n/client-i18n.service';

@Component({
  selector: 'app-user-settings',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatIconModule,
    MatProgressSpinnerModule,
    MatSnackBarModule
  ],
  templateUrl: './user-settings.component.html',
  styleUrls: ['./user-settings.component.scss']
})
export class UserSettingsComponent implements OnInit {
  private readonly settingsService = inject(UserSettingsService);
  private readonly snackBar = inject(MatSnackBar);
  private readonly router = inject(Router);
  private readonly fb = inject(FormBuilder);
  readonly i18n = inject(ClientI18nService);

  readonly isLoading = signal(false);

  readonly settingsForm = this.fb.group({
    defaultConversationTitle: [this.i18n.t('settings.defaultConversationPlaceholder'), [Validators.required, Validators.maxLength(100)]],
    maxMessages: [50, [Validators.required, Validators.min(5), Validators.max(500)]]
  });

  ngOnInit(): void {
    this.settingsForm.patchValue(this.settingsService.settings());
  }

  onSubmit(): void {
    if (this.settingsForm.invalid || this.isLoading()) {
      return;
    }

    this.isLoading.set(true);
    const values = this.settingsForm.getRawValue() as UserSettings;

    try {
      this.settingsService.saveSettings(values);
      this.snackBar.open(this.i18n.t('settings.saved'), 'OK', {
        duration: 3000,
        panelClass: ['snack-success']
      });
    } catch {
      this.snackBar.open(this.i18n.t('settings.saveFailed'), 'OK', {
        duration: 4000,
        panelClass: ['snack-error']
      });
    } finally {
      this.isLoading.set(false);
    }
  }

  onBack(): void {
    this.router.navigate(['/chat']);
  }
}
