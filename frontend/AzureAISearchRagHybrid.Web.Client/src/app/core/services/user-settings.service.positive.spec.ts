import { TestBed } from '@angular/core/testing';
import { UserSettingsService } from './user-settings.service';
import { DEFAULT_USER_SETTINGS, UserSettings } from '../models/user-settings.model';

const STORAGE_KEY = 'rag_user_settings';

describe('UserSettingsService - positive', () => {
  let service: UserSettingsService;

  beforeEach(() => {
    localStorage.clear();
    TestBed.configureTestingModule({});
    service = TestBed.inject(UserSettingsService);
  });

  afterEach(() => localStorage.clear());

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  describe('saveSettings()', () => {
    it('should persist settings to localStorage', () => {
      const newSettings: UserSettings = { ...DEFAULT_USER_SETTINGS, maxMessages: 100 };
      service.saveSettings(newSettings);
      const stored = JSON.parse(localStorage.getItem(STORAGE_KEY)!);
      expect(stored).toEqual(newSettings);
    });

    it('should update the settings signal', () => {
      const newSettings: UserSettings = { ...DEFAULT_USER_SETTINGS, maxMessages: 100 };
      service.saveSettings(newSettings);
      expect(service.settings().maxMessages).toBe(100);
    });
  });

  describe('update()', () => {
    it('should merge partial update with existing settings', () => {
      service.update({ maxMessages: 200 });
      expect(service.settings().maxMessages).toBe(200);
      expect(service.settings().defaultConversationTitle).toBe(DEFAULT_USER_SETTINGS.defaultConversationTitle);
    });

    it('should persist merged settings to localStorage', () => {
      service.update({ maxMessages: 200 });
      const stored = JSON.parse(localStorage.getItem(STORAGE_KEY)!);
      expect(stored.maxMessages).toBe(200);
    });
  });

  describe('loading from localStorage', () => {
    it('should load saved settings on init', () => {
      localStorage.setItem(STORAGE_KEY, JSON.stringify({ ...DEFAULT_USER_SETTINGS, maxMessages: 99 }));
      TestBed.resetTestingModule();
      TestBed.configureTestingModule({});
      const freshService = TestBed.inject(UserSettingsService);
      expect(freshService.settings().maxMessages).toBe(99);
    });

    it('should merge stored values with defaults (missing keys get default)', () => {
      localStorage.setItem(STORAGE_KEY, JSON.stringify({ maxMessages: 77 }));
      TestBed.resetTestingModule();
      TestBed.configureTestingModule({});
      const freshService = TestBed.inject(UserSettingsService);
      expect(freshService.settings().maxMessages).toBe(77);
      expect(freshService.settings().defaultConversationTitle).toBe(DEFAULT_USER_SETTINGS.defaultConversationTitle);
    });
  });
});
