import { TestBed } from '@angular/core/testing';
import { UserSettingsService } from './user-settings.service';
import { DEFAULT_USER_SETTINGS } from '../models/user-settings.model';

const STORAGE_KEY = 'rag_user_settings';

describe('UserSettingsService - negative', () => {
  let service: UserSettingsService;

  beforeEach(() => {
    localStorage.clear();
    TestBed.configureTestingModule({});
    service = TestBed.inject(UserSettingsService);
  });

  afterEach(() => localStorage.clear());

  it('should return default settings when localStorage is empty', () => {
    expect(service.settings()).toEqual(DEFAULT_USER_SETTINGS);
  });

  describe('loading from localStorage', () => {
    it('should fall back to defaults on malformed JSON in localStorage', () => {
      localStorage.setItem(STORAGE_KEY, 'not-valid-json{{{');
      TestBed.resetTestingModule();
      TestBed.configureTestingModule({});
      const freshService = TestBed.inject(UserSettingsService);
      expect(freshService.settings()).toEqual(DEFAULT_USER_SETTINGS);
    });
  });
});
