import { Component, OnInit, inject, signal } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatSlideToggleModule } from '@angular/material/slide-toggle';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBar } from '@angular/material/snack-bar';
import { DataSourceService } from '../../../core/services/data-source.service';
import { DataSourceTypeService } from '../../../core/services/data-source-type.service';
import { DataSourceType } from '../../../core/models/data-source-type.model';
import { AdminI18nService } from '../../../core/i18n/admin-i18n.service';

@Component({
  selector: 'app-data-source-form',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatSlideToggleModule,
    MatButtonModule,
    MatIconModule,
    MatProgressSpinnerModule
  ],
  templateUrl: './data-source-form.component.html',
  styleUrl: './data-source-form.component.scss'
})
export class DataSourceFormComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly fb = inject(FormBuilder);
  private readonly dataSourceService = inject(DataSourceService);
  private readonly dataSourceTypeService = inject(DataSourceTypeService);
  private readonly snackBar = inject(MatSnackBar);
  readonly i18n = inject(AdminI18nService);

  readonly isEditMode = signal(false);
  readonly isLoading = signal(false);
  readonly isSaving = signal(false);
  readonly dataSourceTypes = signal<DataSourceType[]>([]);
  private editId: number | null = null;

  readonly form = this.fb.group({
    name: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(100)]],
    description: [''],
    dataSourceTypeId: [0, [Validators.required, Validators.min(1)]],
    configuration: [''],
    isActive: [true]
  });

  get nameControl() { return this.form.controls.name; }
  get typeIdControl() { return this.form.controls.dataSourceTypeId; }

  get showConfig(): boolean {
    const selectedId = this.form.value.dataSourceTypeId;
    const selectedType = this.dataSourceTypes().find(t => t.id === selectedId);
    return selectedType ? selectedType.name !== 'Manual' : false;
  }

  ngOnInit(): void {
    this.loadDataSourceTypes();

    const id = this.route.snapshot.params['id'];
    if (id) {
      this.isEditMode.set(true);
      this.editId = Number(id);
      this.loadDataSource(this.editId);
    }
  }

  private loadDataSourceTypes(): void {
    this.dataSourceTypeService.getDataSourceTypes().subscribe({
      next: types => {
        this.dataSourceTypes.set(types);
        if (!this.isEditMode() && types.length > 0) {
          const manual = types.find(t => t.name === 'Manual') ?? types[0];
          this.form.patchValue({ dataSourceTypeId: manual.id });
        }
      }
    });
  }

  private loadDataSource(id: number): void {
    this.isLoading.set(true);
    this.dataSourceService.getDataSource(id).subscribe({
      next: ds => {
        this.form.patchValue({
          name: ds.name,
          description: ds.description ?? '',
          dataSourceTypeId: ds.dataSourceTypeId,
          configuration: ds.configuration ?? '',
          isActive: ds.isActive
        });
        this.isLoading.set(false);
      },
      error: () => {
        this.isLoading.set(false);
        this.snackBar.open(this.i18n.t('dataSourceForm.messages.loadFailed'), this.i18n.t('common.close'), { duration: 4000 });
        this.router.navigate(['/data-sources']);
      }
    });
  }

  onSubmit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const { name, description, dataSourceTypeId, configuration, isActive } = this.form.getRawValue();
    const payload = {
      name: name!,
      description: description || undefined,
      dataSourceTypeId: dataSourceTypeId!,
      configuration: this.showConfig ? (configuration || undefined) : undefined,
      isActive: isActive ?? true
    };

    this.isSaving.set(true);

    const request$ = this.isEditMode()
      ? this.dataSourceService.updateDataSource(this.editId!, payload)
      : this.dataSourceService.createDataSource(payload);

    request$.subscribe({
      next: () => {
        this.isSaving.set(false);
        const msg = this.isEditMode() ? this.i18n.t('dataSourceForm.messages.updated') : this.i18n.t('dataSourceForm.messages.created');
        this.snackBar.open(msg, this.i18n.t('common.ok'), { duration: 3000 });
        this.router.navigate(['/data-sources']);
      },
      error: () => {
        this.isSaving.set(false);
        this.snackBar.open(this.i18n.t('dataSourceForm.messages.saveFailed'), this.i18n.t('common.close'), {
          duration: 4000,
          panelClass: ['snackbar-error']
        });
      }
    });
  }

  onCancel(): void {
    this.router.navigate(['/data-sources']);
  }
}
