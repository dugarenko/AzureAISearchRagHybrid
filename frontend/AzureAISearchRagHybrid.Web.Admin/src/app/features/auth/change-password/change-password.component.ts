import { Component, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { AbstractControl, FormBuilder, ReactiveFormsModule, ValidationErrors, Validators } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBar } from '@angular/material/snack-bar';
import { AdminAuthService } from '../../../core/services/admin-auth.service';
import { AdminI18nService } from '../../../core/i18n/admin-i18n.service';

function passwordsMatch(control: AbstractControl): ValidationErrors | null {
  const parent = control.parent;
  if (!parent) return null;
  return parent.get('newPassword')?.value === control.value ? null : { passwordsMismatch: true };
}

@Component({
  selector: 'app-change-password',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatIconModule,
    MatProgressSpinnerModule
  ],
  templateUrl: './change-password.component.html',
  styleUrl: './change-password.component.scss'
})
export class ChangePasswordComponent {
  private readonly authService = inject(AdminAuthService);
  private readonly router = inject(Router);
  private readonly fb = inject(FormBuilder);
  private readonly snackBar = inject(MatSnackBar);
  readonly i18n = inject(AdminI18nService);

  readonly isLoading = signal(false);
  readonly hideCurrentPassword = signal(true);
  readonly hideNewPassword = signal(true);
  readonly hideConfirmPassword = signal(true);

  readonly form = this.fb.group({
    currentPassword: ['', Validators.required],
    newPassword: ['', [
      Validators.required,
      Validators.minLength(8),
      Validators.pattern(/(?=.*[A-Z])(?=.*[a-z])(?=.*\d)/)
    ]],
    confirmPassword: ['', [Validators.required, passwordsMatch]]
  });

  get currentPasswordControl() { return this.form.controls.currentPassword; }
  get newPasswordControl() { return this.form.controls.newPassword; }
  get confirmPasswordControl() { return this.form.controls.confirmPassword; }

  onSubmit(): void {
    this.form.controls.confirmPassword.updateValueAndValidity();
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.isLoading.set(true);
    const { currentPassword, newPassword } = this.form.getRawValue();

    this.authService.changePassword({ currentPassword: currentPassword!, newPassword: newPassword! }).subscribe({
      next: () => {
        this.isLoading.set(false);
        this.snackBar.open(
          this.i18n.t('changePassword.messages.success'),
          this.i18n.t('common.close'),
          { duration: 4000, panelClass: ['snackbar-success'] }
        );
        this.authService.logout();
      },
      error: err => {
        this.isLoading.set(false);
        const detail = err.error?.detail || err.error?.errors?.['CurrentPassword']?.[0] || err.message;
        const message = detail || this.i18n.t('changePassword.messages.error');
        this.snackBar.open(message, this.i18n.t('common.close'), { duration: 5000, panelClass: ['snackbar-error'] });
      }
    });
  }

  toggleCurrentPassword(): void { this.hideCurrentPassword.update(v => !v); }
  toggleNewPassword(): void { this.hideNewPassword.update(v => !v); }
  toggleConfirmPassword(): void { this.hideConfirmPassword.update(v => !v); }

  onCancel(): void {
    this.router.navigate(['/dashboard']);
  }
}
