import {
  Component,
  signal,
  inject,
  OnInit,
  ChangeDetectionStrategy
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterModule } from '@angular/router';

import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatCardModule } from '@angular/material/card';
import { MatMenuModule } from '@angular/material/menu';
import { MatTooltipModule } from '@angular/material/tooltip';

import { AuthService } from '../../../core/services/auth.service';
import { ClientI18nService } from '../../../core/i18n/client-i18n.service';
import { ThemeName, ThemeService } from '../../../core/services/theme.service';

type ActivationState = 'loading' | 'success' | 'error';

@Component({
  selector: 'app-activate',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    CommonModule,
    RouterModule,
    MatButtonModule,
    MatIconModule,
    MatProgressSpinnerModule,
    MatCardModule,
    MatMenuModule,
    MatTooltipModule
  ],
  templateUrl: './activate.component.html',
  styleUrls: ['./activate.component.scss']
})
export class ActivateComponent implements OnInit {
  private readonly authService = inject(AuthService);
  private readonly route = inject(ActivatedRoute);
  readonly i18n = inject(ClientI18nService);
  private readonly themeService = inject(ThemeService);

  readonly state = signal<ActivationState>('loading');
  readonly errorMessage = signal<string | null>(null);
  readonly currentYear = new Date().getFullYear();

  readonly locales = this.i18n.supportedLocales;
  readonly currentLocale = this.i18n.currentLocale;
  readonly currentTheme = this.themeService.currentThemeName;

  ngOnInit(): void {
    const token = this.route.snapshot.queryParamMap.get('token');

    if (!token) {
      this.errorMessage.set(this.i18n.t('activate.errorMissingToken'));
      this.state.set('error');
      return;
    }

    this.authService.activateAccount(token).subscribe({
      next: () => this.state.set('success'),
      error: (err: Error) => {
        this.errorMessage.set(err.message || this.i18n.t('activate.errorDefault'));
        this.state.set('error');
      }
    });
  }

  selectLocale(locale: string): void {
    this.i18n.setLocale(locale);
  }

  selectTheme(theme: ThemeName): void {
    this.themeService.setTheme(theme);
  }

  getLocaleLabel(locale: string): string {
    return this.i18n.t(`language.${locale}`);
  }
}
