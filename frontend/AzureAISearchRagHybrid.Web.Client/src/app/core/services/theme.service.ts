import { Injectable, signal } from '@angular/core';

export type ThemeName = 'light' | 'dark';

@Injectable({ providedIn: 'root' })
export class ThemeService {
  private readonly STORAGE_KEY = 'client-theme';
  readonly currentThemeName = signal<ThemeName>('dark');

  initialize(): void {
    const effectiveTheme = this.parseTheme(localStorage.getItem(this.STORAGE_KEY)) ?? 'dark';
    this.applyThemeName(effectiveTheme);
  }

  setTheme(theme: ThemeName): void {
    const normalized = this.normalizeTheme(theme) ?? 'dark';
    this.applyThemeName(normalized);
  }

  private applyThemeName(theme: ThemeName): void {
    document.body.setAttribute('data-theme', theme);
    this.currentThemeName.set(theme);
    localStorage.setItem(this.STORAGE_KEY, theme);
  }

  private normalizeTheme(value: string | null | undefined): ThemeName | null {
    return this.parseTheme(value);
  }

  private parseTheme(value: string | null | undefined): ThemeName | null {
    const normalized = value?.toLowerCase();
    if (normalized === 'dark') {
      return 'dark';
    }
    if (normalized === 'light') {
      return 'light';
    }
    return null;
  }
}
