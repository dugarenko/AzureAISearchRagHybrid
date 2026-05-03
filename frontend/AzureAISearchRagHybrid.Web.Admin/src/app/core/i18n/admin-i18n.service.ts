import { Injectable, inject, signal } from '@angular/core';
import { Observable, tap } from 'rxjs';
import { ADMIN_TRANSLATIONS, AdminLocale, AdminTranslationKey } from './admin-translations';
import { LocalizationService } from '../services/localization.service';

@Injectable({ providedIn: 'root' })
export class AdminI18nService {
  private readonly STORAGE_KEY = 'admin-language';
  private readonly localizationService = inject(LocalizationService);
  private readonly locale = signal<AdminLocale>('pl');
  readonly supportedLocales = signal<readonly string[]>(['pl', 'en', 'de']);

  constructor() {
    const saved = localStorage.getItem(this.STORAGE_KEY);
    if (saved === 'pl' || saved === 'en' || saved === 'de') {
      this.locale.set(saved);
    } else {
      const browserLanguage = navigator.language.toLowerCase();
      if (browserLanguage.startsWith('de')) {
        this.locale.set('de');
      } else if (browserLanguage.startsWith('en')) {
        this.locale.set('en');
      } else {
        this.locale.set('pl');
      }
    }
  }

  readonly currentLocale = this.locale.asReadonly();

  loadSupportedLocales(): Observable<string[]> {
    return this.localizationService.getSupportedCultures().pipe(
      tap(cultures => this.supportedLocales.set(cultures))
    );
  }

  initialize(): void {
  }

  t(key: AdminTranslationKey, params?: Record<string, string | number | null | undefined>): string {
    const currentLocale = this.locale();
    const template = ADMIN_TRANSLATIONS[currentLocale][key]
      ?? ADMIN_TRANSLATIONS.pl[key]
      ?? key;

    return this.interpolate(template, params);
  }

  setLocale(locale: string): void {
    const normalized = this.normalizeLocale(locale);
    this.setLocaleInternal(normalized);
  }

  private setLocaleInternal(locale: AdminLocale): void {
    this.locale.set(locale);
    localStorage.setItem(this.STORAGE_KEY, locale);
  }

  private normalizeLocale(value: string | null | undefined): AdminLocale {
    return this.parseLocale(value) ?? 'pl';
  }

  private parseLocale(value: string | null | undefined): AdminLocale | null {
    const normalized = value?.toLowerCase();
    if (!normalized) {
      return null;
    }
    const supported = this.supportedLocales();
    if (supported.includes(normalized) && (normalized === 'pl' || normalized === 'en' || normalized === 'de')) {
      return normalized;
    }
    return null;
  }

  private interpolate(
    template: string,
    params?: Record<string, string | number | null | undefined>
  ): string {
    if (!params) {
      return template;
    }

    return template.replace(/\{(\w+)\}/g, (_, token: string) => {
      const value = params[token];
      return value === null || value === undefined ? '' : String(value);
    });
  }
}
