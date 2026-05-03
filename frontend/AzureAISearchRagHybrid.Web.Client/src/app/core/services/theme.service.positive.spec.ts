import { TestBed } from '@angular/core/testing';
import { ThemeService } from './theme.service';

const STORAGE_KEY = 'client-theme';

describe('ThemeService - positive', () => {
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

  it('should expose dark theme as initial signal value', () => {
    expect(service.currentThemeName()).toBe('dark');
  });

  describe('initialize()', () => {
    it('should apply dark theme when nothing is stored', () => {
      service.initialize();
      expect(service.currentThemeName()).toBe('dark');
      expect(document.body.getAttribute('data-theme')).toBe('dark');
    });

    it('should apply dark theme from localStorage', () => {
      localStorage.setItem(STORAGE_KEY, 'dark');
      service.initialize();
      expect(service.currentThemeName()).toBe('dark');
      expect(document.body.getAttribute('data-theme')).toBe('dark');
    });

    it('should apply light theme from localStorage', () => {
      localStorage.setItem(STORAGE_KEY, 'light');
      service.initialize();
      expect(service.currentThemeName()).toBe('light');
      expect(document.body.getAttribute('data-theme')).toBe('light');
    });
  });

  describe('setTheme()', () => {
    it('should update the signal to dark', () => {
      service.setTheme('dark');
      expect(service.currentThemeName()).toBe('dark');
    });

    it('should update the signal to light', () => {
      service.setTheme('dark');
      service.setTheme('light');
      expect(service.currentThemeName()).toBe('light');
    });

    it('should set data-theme attribute on body', () => {
      service.setTheme('dark');
      expect(document.body.getAttribute('data-theme')).toBe('dark');
    });

    it('should persist theme to localStorage', () => {
      service.setTheme('dark');
      expect(localStorage.getItem(STORAGE_KEY)).toBe('dark');
    });
  });
});
