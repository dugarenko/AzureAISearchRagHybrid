import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatSliderModule } from '@angular/material/slider';
import { MatSlideToggleModule } from '@angular/material/slide-toggle';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MatDividerModule } from '@angular/material/divider';
import { MatChipsModule } from '@angular/material/chips';
import { MatDialogModule, MatDialog } from '@angular/material/dialog';
import { MatTooltipModule } from '@angular/material/tooltip';
import { forkJoin } from 'rxjs';
import { RagSettingsService } from '../../core/services/rag-settings.service';
import { AiModelsService } from '../../core/services/ai-models.service';
import { SearchIndexService } from '../../core/services/search-index.service';
import { RagSettings } from '../../core/models/rag-settings.model';
import { AiModelItem } from '../../core/models/ai-models.model';
import { SearchIndex } from '../../core/models/search-index.model';
import { ConfirmDialogComponent } from '../../shared/confirm-dialog/confirm-dialog.component';
import { AdminI18nService } from '../../core/i18n/admin-i18n.service';

@Component({
  selector: 'app-rag-settings',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatSliderModule,
    MatSlideToggleModule,
    MatButtonModule,
    MatIconModule,
    MatProgressSpinnerModule,
    MatDividerModule,
    MatChipsModule,
    MatDialogModule,
    MatTooltipModule
  ],
  templateUrl: './rag-settings.component.html',
  styleUrl: './rag-settings.component.scss'
})
export class RagSettingsComponent implements OnInit {
  private readonly ragSettingsService = inject(RagSettingsService);
  private readonly aiModelsService = inject(AiModelsService);
  private readonly searchIndexService = inject(SearchIndexService);
  private readonly fb = inject(FormBuilder);
  private readonly snackBar = inject(MatSnackBar);
  private readonly dialog = inject(MatDialog);
  readonly i18n = inject(AdminI18nService);

  readonly settings = signal<RagSettings[]>([]);
  readonly selectedSetting = signal<RagSettings | null>(null);
  readonly isLoading = signal(false);
  readonly isSaving = signal(false);
  readonly isCreating = signal(false);
  readonly isDeleting = signal(false);

  readonly embeddingModels = signal<AiModelItem[]>([]);
  readonly chatModels = signal<AiModelItem[]>([]);
  readonly searchIndexes = signal<SearchIndex[]>([]);

  readonly newProfileForm = this.fb.group({
    name: ['', [Validators.required, Validators.maxLength(200)]]
  });

  readonly form = this.fb.group({
    name: ['', [Validators.required]],
    chunkSize: [512, [Validators.required, Validators.min(100), Validators.max(4000)]],
    chunkOverlap: [50, [Validators.required, Validators.min(0), Validators.max(500)]],
    topK: [5, [Validators.required, Validators.min(1), Validators.max(20)]],
    temperature: [0.7, [Validators.required, Validators.min(0), Validators.max(2)]],
    maxTokens: [1000, [Validators.required, Validators.min(1)]],
    embeddingModelId: [0, [Validators.required, Validators.min(1)]],
    chatModelId: [0, [Validators.required, Validators.min(1)]],
    searchIndexId: [0, [Validators.required, Validators.min(1)]],
    isDefault: [false]
  });

  ngOnInit(): void {
    this.loadData();
  }

  loadData(): void {
    this.isLoading.set(true);
    forkJoin({
      settings: this.ragSettingsService.getRagSettings(),
      models: this.aiModelsService.getAiModels(),
      indexes: this.searchIndexService.getSearchIndexes()
    }).subscribe({
      next: ({ settings, models, indexes }) => {
        this.chatModels.set(models.types.find(t => t.typeName === 'chat')?.models ?? []);
        this.embeddingModels.set(models.types.find(t => t.typeName === 'embedding')?.models ?? []);
        this.searchIndexes.set(indexes.filter(i => i.isActive));
        this.settings.set(settings);
        if (settings.length > 0) {
          this.selectSetting(settings.find(s => s.isDefault) ?? settings[0]);
        }
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false)
    });
  }

  selectSetting(setting: RagSettings): void {
    this.selectedSetting.set(setting);
    this.isCreating.set(false);
    this.form.patchValue({
      name: setting.name,
      chunkSize: setting.chunkSize,
      chunkOverlap: setting.chunkOverlap,
      topK: setting.topK,
      temperature: setting.temperature,
      maxTokens: setting.maxTokens,
      embeddingModelId: setting.embeddingModelId,
      chatModelId: setting.chatModelId,
      searchIndexId: setting.searchIndexId,
      isDefault: setting.isDefault
    });
  }

  startCreating(): void {
    this.isCreating.set(true);
    this.newProfileForm.reset({ name: '' });
  }

  cancelCreating(): void {
    this.isCreating.set(false);
  }

  createProfile(): void {
    if (this.newProfileForm.invalid) {
      this.newProfileForm.markAllAsTouched();
      return;
    }

    const defaultSetting = this.selectedSetting();
    const name = this.newProfileForm.value.name!.trim();

    const newSettings = {
      name,
      chunkSize: defaultSetting?.chunkSize ?? 800,
      chunkOverlap: defaultSetting?.chunkOverlap ?? 100,
      topK: defaultSetting?.topK ?? 5,
      temperature: defaultSetting?.temperature ?? 0.7,
      maxTokens: defaultSetting?.maxTokens ?? 2000,
      embeddingModelId: defaultSetting?.embeddingModelId ?? this.embeddingModels()[0]?.id ?? 0,
      chatModelId: defaultSetting?.chatModelId ?? this.chatModels()[0]?.id ?? 0,
      searchIndexId: defaultSetting?.searchIndexId ?? this.searchIndexes()[0]?.id ?? 0,
      isDefault: false
    };

    this.isSaving.set(true);
    this.ragSettingsService.createRagSettings(newSettings).subscribe({
      next: created => {
        this.isSaving.set(false);
        this.isCreating.set(false);
        this.settings.update(list => [...list, created]);
        this.selectSetting(created);
        this.snackBar.open(this.i18n.t('ragSettings.messages.profileCreated', { name: created.name }), this.i18n.t('common.ok'), { duration: 3000 });
      },
      error: () => {
        this.isSaving.set(false);
        this.snackBar.open(this.i18n.t('ragSettings.messages.createFailed'), this.i18n.t('common.close'), {
          duration: 4000, panelClass: ['snackbar-error']
        });
      }
    });
  }

  deleteProfile(setting: RagSettings): void {
    if (setting.isDefault) {
      this.snackBar.open(this.i18n.t('ragSettings.messages.cannotDeleteDefault'), this.i18n.t('common.ok'), { duration: 4000 });
      return;
    }

    const ref = this.dialog.open(ConfirmDialogComponent, {
      data: {
        title: this.i18n.t('ragSettings.delete.title'),
        message: this.i18n.t('ragSettings.delete.message', { name: setting.name })
      }
    });

    ref.afterClosed().subscribe(confirmed => {
      if (!confirmed) return;
      this.isDeleting.set(true);
      this.ragSettingsService.deleteRagSettings(setting.id).subscribe({
        next: () => {
          this.isDeleting.set(false);
          const remaining = this.settings().filter(s => s.id !== setting.id);
          this.settings.set(remaining);
          if (this.selectedSetting()?.id === setting.id) {
            if (remaining.length > 0) this.selectSetting(remaining[0]);
            else this.selectedSetting.set(null);
          }
          this.snackBar.open(this.i18n.t('ragSettings.messages.profileDeleted', { name: setting.name }), this.i18n.t('common.ok'), { duration: 3000 });
        },
        error: () => {
          this.isDeleting.set(false);
          this.snackBar.open(this.i18n.t('ragSettings.messages.deleteFailed'), this.i18n.t('common.close'), {
            duration: 4000, panelClass: ['snackbar-error']
          });
        }
      });
    });
  }

  onSubmit(): void {
    if (this.form.invalid || !this.selectedSetting()) {
      this.form.markAllAsTouched();
      return;
    }

    this.isSaving.set(true);
    const values = this.form.getRawValue() as unknown as Partial<RagSettings>;

    this.ragSettingsService.updateRagSettings(this.selectedSetting()!.id, values).subscribe({
      next: updated => {
        this.isSaving.set(false);
        this.selectedSetting.set(updated);
        this.settings.update(list =>
          list.map(s => s.id === updated.id ? updated : s)
        );
        this.snackBar.open(this.i18n.t('ragSettings.messages.saved'), this.i18n.t('common.ok'), { duration: 3000 });
      },
      error: () => {
        this.isSaving.set(false);
        this.snackBar.open(this.i18n.t('ragSettings.messages.saveFailed'), this.i18n.t('common.close'), {
          duration: 4000,
          panelClass: ['snackbar-error']
        });
      }
    });
  }

  formatSliderLabel(value: number): string {
    return `${value}`;
  }
}
