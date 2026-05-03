import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSlideToggleModule } from '@angular/material/slide-toggle';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MatTooltipModule } from '@angular/material/tooltip';
import { SearchIndexService } from '../../../core/services/search-index.service';
import { SearchIndex } from '../../../core/models/search-index.model';
import { AdminI18nService } from '../../../core/i18n/admin-i18n.service';

@Component({
  selector: 'app-search-index-form',
  standalone: true,
  imports: [
    RouterModule,
    ReactiveFormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatSlideToggleModule,
    MatButtonModule,
    MatIconModule,
    MatProgressSpinnerModule,
    MatTooltipModule
  ],
  templateUrl: './search-index-form.component.html',
  styleUrl: './search-index-form.component.scss'
})
export class SearchIndexFormComponent implements OnInit {
  private readonly searchIndexService = inject(SearchIndexService);
  private readonly fb = inject(FormBuilder);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly snackBar = inject(MatSnackBar);
  readonly i18n = inject(AdminI18nService);

  readonly isEdit = signal(false);
  readonly isLoading = signal(false);
  readonly isSaving = signal(false);

  readonly form = this.fb.group({
    name: ['', [Validators.required, Validators.maxLength(200)]],
    sortOrder: [0, [Validators.required, Validators.min(0)]],
    isActive: [true],
    indexSchema: ['']
  });

  private editId: number | null = null;

  ngOnInit(): void {
    const idParam = this.route.snapshot.paramMap.get('id');
    if (idParam) {
      this.isEdit.set(true);
      this.editId = Number(idParam);
      this.loadIndex();
    }
  }

  loadIndex(): void {
    this.isLoading.set(true);
    this.searchIndexService.getSearchIndex(this.editId!).subscribe({
      next: idx => {
        this.form.patchValue({
          name: idx.name,
          sortOrder: idx.sortOrder,
          isActive: idx.isActive,
          indexSchema: idx.indexSchema ?? ''
        });
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false)
    });
  }

  onSubmit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.isSaving.set(true);
    const values = this.form.getRawValue() as Partial<SearchIndex>;

    const request = this.isEdit() && this.editId
      ? this.searchIndexService.updateSearchIndex(this.editId, values)
      : this.searchIndexService.createSearchIndex(values);

    request.subscribe({
      next: () => {
        this.isSaving.set(false);
        this.snackBar.open(
          this.isEdit() ? this.i18n.t('searchIndexes.form.messages.updated') : this.i18n.t('searchIndexes.form.messages.created'),
          this.i18n.t('common.ok'),
          { duration: 3000 }
        );
        this.router.navigate(['/search-indexes']);
      },
      error: (err) => {
        this.isSaving.set(false);
        const msg = err?.error?.detail ?? this.i18n.t('searchIndexes.form.messages.saveFailed');
        this.snackBar.open(msg, this.i18n.t('common.close'), { duration: 5000, panelClass: ['snackbar-error'] });
      }
    });
  }
}
