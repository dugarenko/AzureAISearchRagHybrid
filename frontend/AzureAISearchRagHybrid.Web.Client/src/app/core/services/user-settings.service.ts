import { Injectable, signal } from '@angular/core';
import {
  UserSettings,
  DEFAULT_USER_SETTINGS
} from '../models/user-settings.model';

const STORAGE_KEY = 'rag_user_settings';

@Injectable({ providedIn: 'root' })
export class UserSettingsService {
  private readonly _settings = signal<UserSettings>(this.loadSettings());

  readonly settings = this._settings.asReadonly();

  private loadSettings(): UserSettings {
    try {
      const raw = localStorage.getItem(STORAGE_KEY);
      if (!raw) return { ...DEFAULT_USER_SETTINGS };
      return { ...DEFAULT_USER_SETTINGS, ...JSON.parse(raw) };
    } catch {
      return { ...DEFAULT_USER_SETTINGS };
    }
  }

  saveSettings(settings: UserSettings): void {
    localStorage.setItem(STORAGE_KEY, JSON.stringify(settings));
    this._settings.set({ ...settings });
  }

  update(partial: Partial<UserSettings>): void {
    const updated = {
      ...this._settings(),
      ...partial
    };
    this.saveSettings(updated);
  }
}
