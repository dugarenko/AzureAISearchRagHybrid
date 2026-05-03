import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatSlideToggleModule } from '@angular/material/slide-toggle';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MatTooltipModule } from '@angular/material/tooltip';
import { forkJoin } from 'rxjs';
import { AiModelsService } from '../../../core/services/ai-models.service';
import { AiModelDetail, AiModelTypeGroup } from '../../../core/models/ai-models.model';
import { AdminI18nService } from '../../../core/i18n/admin-i18n.service';

@Component({
  selector: 'app-ai-model-form',
  standalone: true,
  imports: [
    RouterModule,
    ReactiveFormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatSlideToggleModule,
    MatButtonModule,
    MatIconModule,
    MatProgressSpinnerModule,
    MatTooltipModule
  ],
  templateUrl: './ai-model-form.component.html',
  styleUrl: './ai-model-form.component.scss'
})
export class AiModelFormComponent implements OnInit {
  private readonly aiModelsService = inject(AiModelsService);
  private readonly fb = inject(FormBuilder);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly snackBar = inject(MatSnackBar);
  readonly i18n = inject(AdminI18nService);

  readonly isEdit = signal(false);
  readonly isLoading = signal(false);
  readonly isSaving = signal(false);
  readonly modelTypes = signal<AiModelTypeGroup[]>([]);

  readonly form = this.fb.group({
    name: ['', [Validators.required, Validators.maxLength(100)]],
    typeId: [0, [Validators.required, Validators.min(1)]],
    sortOrder: [0, [Validators.required, Validators.min(0)]],
    isActive: [true]
  });

  private editId: number | null = null;

  ngOnInit(): void {
    const idParam = this.route.snapshot.paramMap.get('id');
    if (idParam) {
      this.isEdit.set(true);
      this.editId = Number(idParam);
    }
    this.loadData();
  }

  loadData(): void {
    this.isLoading.set(true);

    if (this.isEdit() && this.editId) {
      forkJoin({
        types: this.aiModelsService.getAiModels(),
        all: this.aiModelsService.getAllAiModels()
      }).subscribe({
        next: ({ types, all }) => {
          this.modelTypes.set(types.types);
          const model = all.find(m => m.id === this.editId);
          if (model) {
            this.form.patchValue({
              name: model.name,
              typeId: model.typeId,
              sortOrder: model.sortOrder,
              isActive: model.isActive
            });
          }
          this.isLoading.set(false);
        },
        error: () => this.isLoading.set(false)
      });
    } else {
      this.aiModelsService.getAiModels().subscribe({
        next: data => { this.modelTypes.set(data.types); this.isLoading.set(false); },
        error: () => this.isLoading.set(false)
      });
    }
  }

  onSubmit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.isSaving.set(true);
    const values = this.form.getRawValue() as Partial<AiModelDetail>;

    const request = this.isEdit() && this.editId
      ? this.aiModelsService.updateAiModel(this.editId, values)
      : this.aiModelsService.createAiModel(values);

    request.subscribe({
      next: () => {
        this.isSaving.set(false);
        this.snackBar.open(
          this.isEdit() ? this.i18n.t('aiModels.form.messages.updated') : this.i18n.t('aiModels.form.messages.created'),
          this.i18n.t('common.ok'),
          { duration: 3000 }
        );
        this.router.navigate(['/ai-models']);
      },
      error: (err) => {
        this.isSaving.set(false);
        const msg = err?.error?.detail ?? this.i18n.t('aiModels.form.messages.saveFailed');
        this.snackBar.open(msg, this.i18n.t('common.close'), { duration: 5000, panelClass: ['snackbar-error'] });
      }
    });
  }
}
