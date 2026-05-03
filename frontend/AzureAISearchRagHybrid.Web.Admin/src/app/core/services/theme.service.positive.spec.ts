import { TestBed } from '@angular/core/testing';
import { ThemeService } from './theme.service';
import { ColorScheme } from '../models/color-scheme.model';

const STORAGE_KEY = 'admin-theme';

const lightScheme: ColorScheme = {
  name: 'light', displayName: 'Light',
  primaryColor: '#000', accentColor: '#000', sidenavColor: '#fff',
  isDark: false
};

const darkScheme: ColorScheme = {
  name: 'dark', displayName: 'Dark',
  primaryColor: '#fff', accentColor: '#fff', sidenavColor: '#000',
  isDark: true
};

describe('ThemeService (Admin) - positive', () => {
  let service: ThemeService;

  beforeEach(() => {
    localStorage.clear();
    document.body.removeAttribute('data-theme');
    TestBed.configureTestingModule({});
    service = TestBed.inject(ThemeService);
  });

  afterEach(() => {
    localStorage.clear();
    document.body.removeAttribute('data-theme');
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should have "dark" as default currentThemeName', () => {
    expect(service.currentThemeName()).toBe('dark');
  });

  describe('initialize()', () => {
    it('should apply "dark" when nothing is stored', () => {
      service.initialize();
      expect(service.currentThemeName()).toBe('dark');
      expect(document.body.getAttribute('data-theme')).toBe('dark');
    });

    it('should apply "dark" from localStorage', () => {
      localStorage.setItem(STORAGE_KEY, 'dark');
      service.initialize();
      expect(service.currentThemeName()).toBe('dark');
    });

    it('should apply "light" from localStorage', () => {
      localStorage.setItem(STORAGE_KEY, 'light');
      service.initialize();
      expect(service.currentThemeName()).toBe('light');
      expect(document.body.getAttribute('data-theme')).toBe('light');
    });
  });

  describe('selectTheme()', () => {
    it('should set theme to "dark" when scheme.isDark is true', () => {
      service.selectTheme(darkScheme);
      expect(service.currentThemeName()).toBe('dark');
    });

    it('should set theme to "light" when scheme.isDark is false', () => {
      service.selectTheme(darkScheme);
      service.selectTheme(lightScheme);
      expect(service.currentThemeName()).toBe('light');
    });

    it('should update data-theme attribute on body', () => {
      service.selectTheme(darkScheme);
      expect(document.body.getAttribute('data-theme')).toBe('dark');
    });

    it('should persist theme to localStorage', () => {
      service.selectTheme(darkScheme);
      expect(localStorage.getItem(STORAGE_KEY)).toBe('dark');
    });
  });
});
