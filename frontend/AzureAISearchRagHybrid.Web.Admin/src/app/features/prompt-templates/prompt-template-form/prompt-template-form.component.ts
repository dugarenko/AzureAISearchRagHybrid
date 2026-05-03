import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSlideToggleModule } from '@angular/material/slide-toggle';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatDividerModule } from '@angular/material/divider';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MatDialog } from '@angular/material/dialog';
import { PromptTemplateService } from '../../../core/services/prompt-template.service';
import {
  PromptPreviewDialogComponent
} from '../../../shared/prompt-preview-dialog/prompt-preview-dialog.component';
import { AdminI18nService } from '../../../core/i18n/admin-i18n.service';

@Component({
  selector: 'app-prompt-template-form',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatSlideToggleModule,
    MatButtonModule,
    MatIconModule,
    MatProgressSpinnerModule,
    MatDividerModule
  ],
  templateUrl: './prompt-template-form.component.html',
  styleUrl: './prompt-template-form.component.scss'
})
export class PromptTemplateFormComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly fb = inject(FormBuilder);
  private readonly promptTemplateService = inject(PromptTemplateService);
  private readonly snackBar = inject(MatSnackBar);
  private readonly dialog = inject(MatDialog);
  readonly i18n = inject(AdminI18nService);

  readonly isEditMode = signal(false);
  readonly isLoading = signal(false);
  readonly isSaving = signal(false);
  private editId: number | null = null;

  readonly form = this.fb.group({
    name: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(100)]],
    description: [''],
    systemPrompt: ['', [Validators.required, Validators.minLength(10)]],
    contextTemplate: ['', [Validators.required, Validators.minLength(10)]],
    isDefault: [false],
    isActive: [true]
  });

  readonly systemPromptLength = computed(() => this.form.value.systemPrompt?.length ?? 0);
  readonly contextTemplateLength = computed(() => this.form.value.contextTemplate?.length ?? 0);

  get nameControl() { return this.form.controls.name; }
  get systemPromptControl() { return this.form.controls.systemPrompt; }
  get contextTemplateControl() { return this.form.controls.contextTemplate; }

  ngOnInit(): void {
    const id = this.route.snapshot.params['id'];
    if (id) {
      this.isEditMode.set(true);
      this.editId = Number(id);
      this.loadTemplate(this.editId);
    }

    this.form.valueChanges.subscribe(() => {});
  }

  private loadTemplate(id: number): void {
    this.isLoading.set(true);
    this.promptTemplateService.getPromptTemplate(id).subscribe({
      next: t => {
        this.form.patchValue({
          name: t.name,
          description: t.description ?? '',
          systemPrompt: t.systemPrompt,
          contextTemplate: t.contextTemplate,
          isDefault: t.isDefault,
          isActive: t.isActive
        });
        this.isLoading.set(false);
      },
      error: () => {
        this.isLoading.set(false);
        this.snackBar.open(this.i18n.t('promptTemplateForm.messages.loadFailed'), this.i18n.t('common.close'), { duration: 4000 });
        this.router.navigate(['/prompt-templates']);
      }
    });
  }

  onSubmit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const { name, description, systemPrompt, contextTemplate, isDefault, isActive } = this.form.getRawValue();
    const payload = { name: name!, description: description || undefined, systemPrompt: systemPrompt!, contextTemplate: contextTemplate!, isDefault: isDefault ?? false, isActive: isActive ?? true };

    this.isSaving.set(true);

    const request$ = this.isEditMode()
      ? this.promptTemplateService.updatePromptTemplate(this.editId!, payload)
      : this.promptTemplateService.createPromptTemplate(payload);

    request$.subscribe({
      next: () => {
        this.isSaving.set(false);
        const msg = this.isEditMode() ? this.i18n.t('promptTemplateForm.messages.updated') : this.i18n.t('promptTemplateForm.messages.created');
        this.snackBar.open(msg, this.i18n.t('common.ok'), { duration: 3000 });
        this.router.navigate(['/prompt-templates']);
      },
      error: () => {
        this.isSaving.set(false);
        this.snackBar.open(this.i18n.t('promptTemplateForm.messages.saveFailed'), this.i18n.t('common.close'), {
          duration: 4000,
          panelClass: ['snackbar-error']
        });
      }
    });
  }

  openPreview(): void {
    this.dialog.open(PromptPreviewDialogComponent, {
      data: {
        name: this.form.value.name ?? this.i18n.t('promptTemplates.preview.fallbackName'),
        systemPrompt: this.form.value.systemPrompt ?? '',
        contextTemplate: this.form.value.contextTemplate ?? ''
      },
      maxWidth: '750px',
      width: '90vw'
    });
  }

  onCancel(): void {
    this.router.navigate(['/prompt-templates']);
  }
}
