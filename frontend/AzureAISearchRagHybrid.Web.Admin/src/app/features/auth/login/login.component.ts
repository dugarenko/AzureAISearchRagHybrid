import { Component, OnInit, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatMenuModule } from '@angular/material/menu';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MatTooltipModule } from '@angular/material/tooltip';
import { AdminAuthService } from '../../../core/services/admin-auth.service';
import { AdminI18nService } from '../../../core/i18n/admin-i18n.service';
import { AdminTranslationKey } from '../../../core/i18n/admin-translations';
import { ThemeService } from '../../../core/services/theme.service';
import { ColorScheme } from '../../../core/models/color-scheme.model';

const LOGIN_THEME_OPTIONS: ReadonlyArray<ColorScheme> = [
  {
    name: 'light',
    displayName: 'Light',
    primaryColor: '#2563EB',
    accentColor: '#0891B2',
    sidenavColor: '#F8FAFC',
    isDark: false
  },
  {
    name: 'dark',
    displayName: 'Dark',
    primaryColor: '#60A5FA',
    accentColor: '#22D3EE',
    sidenavColor: '#0B1220',
    isDark: true
  }
];

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatIconModule,
    MatProgressSpinnerModule,
    MatMenuModule,
    MatTooltipModule
  ],
  templateUrl: './login.component.html',
  styleUrl: './login.component.scss'
})
export class LoginComponent implements OnInit {
  private readonly authService = inject(AdminAuthService);
  private readonly router = inject(Router);
  private readonly fb = inject(FormBuilder);
  private readonly snackBar = inject(MatSnackBar);
  readonly i18n = inject(AdminI18nService);
  readonly themeService = inject(ThemeService);

  readonly isLoading = signal(false);
  readonly hidePassword = signal(true);
  readonly locales = this.i18n.supportedLocales;
  readonly currentLocale = this.i18n.currentLocale;
  readonly currentTheme = this.themeService.currentThemeName;
  readonly themeOptions = LOGIN_THEME_OPTIONS;

  readonly form = this.fb.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, Validators.minLength(4)]]
  });

  get emailControl() { return this.form.controls.email; }
  get passwordControl() { return this.form.controls.password; }

  ngOnInit(): void {
    this.i18n.loadSupportedLocales().subscribe();
    this.themeService.initialize();
    this.i18n.initialize();
  }

  selectTheme(scheme: ColorScheme): void {
    this.themeService.selectTheme(scheme);
  }

  selectLocale(locale: string): void {
    this.i18n.setLocale(locale);
  }

  getLocaleLabel(locale: string): string {
    return this.i18n.t(`language.${locale}` as AdminTranslationKey);
  }

  getThemeDisplayName(scheme: ColorScheme): string {
    const key: AdminTranslationKey = scheme.isDark ? 'toolbar.theme.dark' : 'toolbar.theme.light';
    return this.i18n.t(key);
  }

  isSchemeSelected(scheme: ColorScheme): boolean {
    return scheme.isDark ? this.currentTheme() === 'dark' : this.currentTheme() === 'light';
  }

  onSubmit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.isLoading.set(true);
    const { email, password } = this.form.getRawValue();

    this.authService.login({ email: email!, password: password! }).subscribe({
      next: () => {
        this.isLoading.set(false);
        if (!this.authService.isAdmin()) {
          this.authService.logout();
          this.snackBar.open(
            this.i18n.t('login.errors.accessDenied'),
            this.i18n.t('common.close'),
            { duration: 5000, panelClass: ['snackbar-error'] }
          );
          return;
        }
        this.router.navigate(['/dashboard']);
      },
      error: err => {
        this.isLoading.set(false);
        const message = err.error?.message || this.i18n.t('login.errors.invalidCredentials');
        this.snackBar.open(message, this.i18n.t('common.close'), { duration: 4000, panelClass: ['snackbar-error'] });
      }
    });
  }

  togglePassword(): void {
    this.hidePassword.update(v => !v);
  }
}
