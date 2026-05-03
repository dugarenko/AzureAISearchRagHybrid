import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { AbstractControl, FormBuilder, ReactiveFormsModule, ValidationErrors, Validators } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBar } from '@angular/material/snack-bar';
import { AuthService } from '../../../core/services/auth.service';
import { ClientI18nService } from '../../../core/i18n/client-i18n.service';

function passwordsMatchValidator(control: AbstractControl): ValidationErrors | null {
  const parent = control.parent;
  if (!parent) return null;
  return parent.get('newPassword')?.value === control.value ? null : { passwordsMismatch: true };
}

@Component({
  selector: 'app-change-password',
  changeDetection: ChangeDetectionStrategy.OnPush,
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
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);
  private readonly fb = inject(FormBuilder);
  private readonly snackBar = inject(MatSnackBar);
  readonly i18n = inject(ClientI18nService);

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
    confirmPassword: ['', [Validators.required, passwordsMatchValidator]]
  });

  get currentPasswordControl() { return this.form.controls.currentPassword; }
  get newPasswordControl() { return this.form.controls.newPassword; }
  get confirmPasswordControl() { return this.form.controls.confirmPassword; }

  toggleCurrentPassword(): void { this.hideCurrentPassword.update(v => !v); }
  toggleNewPassword(): void { this.hideNewPassword.update(v => !v); }
  toggleConfirmPassword(): void { this.hideConfirmPassword.update(v => !v); }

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
          'OK',
          { duration: 4000, panelClass: ['snack-success'] }
        );
        this.authService.clearAuthData();
        this.router.navigate(['/login']);
      },
      error: (err: Error) => {
        this.isLoading.set(false);
        const message = err.message || this.i18n.t('changePassword.messages.error');
        this.snackBar.open(message, 'OK', { duration: 5000, panelClass: ['snack-error'] });
      }
    });
  }

  onBack(): void {
    this.router.navigate(['/chat']);
  }
}
