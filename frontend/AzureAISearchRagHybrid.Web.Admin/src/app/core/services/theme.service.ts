import { Injectable, signal } from '@angular/core';
import { ColorScheme } from '../models/color-scheme.model';

type ThemeName = 'light' | 'dark';

@Injectable({ providedIn: 'root' })
export class ThemeService {
  private readonly THEME_STORAGE_KEY = 'admin-theme';

  readonly currentThemeName = signal<ThemeName>('dark');

  initialize(): void {
    const stored = this.parseTheme(localStorage.getItem(this.THEME_STORAGE_KEY));
    this.applyThemeName(stored ?? 'dark');
  }

  selectTheme(scheme: ColorScheme): void {
    this.applyThemeName(scheme.isDark ? 'dark' : 'light');
  }

  private applyThemeName(name: ThemeName): void {
    document.body.setAttribute('data-theme', name);
    localStorage.setItem(this.THEME_STORAGE_KEY, name);
    this.currentThemeName.set(name);
  }

  private parseTheme(name: string | null | undefined): ThemeName | null {
    const normalized = name?.toLowerCase();
    if (normalized === 'dark') return 'dark';
    if (normalized === 'light') return 'light';
    return null;
  }
}
