import { Component, OnInit, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSlideToggleModule } from '@angular/material/slide-toggle';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatSnackBar } from '@angular/material/snack-bar';
import { ApplicationSettingsService } from '../../core/services/application-settings.service';
import { ApplicationSetting } from '../../core/models/application-setting.model';
import { AdminI18nService } from '../../core/i18n/admin-i18n.service';

@Component({
  selector: 'app-app-settings',
  standalone: true,
  imports: [
    DatePipe,
    MatTableModule,
    MatButtonModule,
    MatIconModule,
    MatInputModule,
    MatFormFieldModule,
    MatProgressSpinnerModule,
    MatSlideToggleModule,
    MatTooltipModule
  ],
  templateUrl: './app-settings.component.html',
  styleUrl: './app-settings.component.scss'
})
export class AppSettingsComponent implements OnInit {
  private readonly settingsService = inject(ApplicationSettingsService);
  private readonly snackBar = inject(MatSnackBar);
  readonly i18n = inject(AdminI18nService);

  readonly settings    = signal<ApplicationSetting[]>([]);
  readonly isLoading   = signal(false);
  readonly editingId   = signal<number | null>(null);
  readonly editValue   = signal('');
  readonly isSaving    = signal(false);
  readonly editError   = signal<string | null>(null);

  readonly displayedColumns = ['key', 'description', 'value', 'modifiedAt', 'actions'];

  ngOnInit(): void {
    this.loadSettings();
  }

  isBooleanSetting(setting: ApplicationSetting): boolean {
    return setting.valueType === 'Boolean';
  }

  isIntegerSetting(setting: ApplicationSetting): boolean {
    return setting.valueType === 'Integer';
  }

  getDisplayValue(setting: ApplicationSetting): string {
    if (setting.valueType === 'Boolean') {
      return setting.value === 'true'
        ? this.i18n.t('appSettings.value.enabled')
        : this.i18n.t('appSettings.value.disabled');
    }
    return setting.value;
  }

  loadSettings(): void {
    this.isLoading.set(true);
    this.settingsService.getAll().subscribe({
      next: data => {
        this.settings.set(data);
        this.isLoading.set(false);
      },
      error: () => {
        this.isLoading.set(false);
        this.snackBar.open(
          this.i18n.t('appSettings.messages.loadFailed'),
          this.i18n.t('common.close'),
          { duration: 4000, panelClass: ['snackbar-error'] }
        );
      }
    });
  }

  startEdit(setting: ApplicationSetting): void {
    this.editingId.set(setting.id);
    this.editValue.set(setting.value);
    this.editError.set(null);
  }

  cancelEdit(): void {
    this.editingId.set(null);
    this.editValue.set('');
    this.editError.set(null);
  }

  saveEdit(setting: ApplicationSetting): void {
    const value = this.editValue().trim();

    const error = this.validateValue(setting, value);
    if (error) {
      this.editError.set(error);
      return;
    }
    this.editError.set(null);
    this.isSaving.set(true);

    this.settingsService.update(setting.id, value).subscribe({
      next: updated => {
        this.settings.update(list =>
          list.map(s => s.id === updated.id ? updated : s)
        );
        this.editingId.set(null);
        this.editValue.set('');
        this.isSaving.set(false);
        this.snackBar.open(
          this.i18n.t('appSettings.messages.saved'),
          this.i18n.t('common.ok'),
          { duration: 3000 }
        );
      },
      error: () => {
        this.isSaving.set(false);
        this.snackBar.open(
          this.i18n.t('appSettings.messages.saveFailed'),
          this.i18n.t('common.close'),
          { duration: 4000, panelClass: ['snackbar-error'] }
        );
      }
    });
  }

  onInputChange(value: string): void {
    this.editValue.set(value);
    this.editError.set(null);
  }

  private validateValue(setting: ApplicationSetting, value: string): string | null {
    switch (setting.valueType) {
      case 'Boolean':
        if (value !== 'true' && value !== 'false') {
          return this.i18n.t('appSettings.edit.invalidBoolean');
        }
        break;
      case 'Integer': {
        const n = parseInt(value, 10);
        if (isNaN(n) || n <= 0 || String(n) !== value) {
          return this.i18n.t('appSettings.edit.invalidInteger');
        }
        break;
      }
    }
    return null;
  }
}
