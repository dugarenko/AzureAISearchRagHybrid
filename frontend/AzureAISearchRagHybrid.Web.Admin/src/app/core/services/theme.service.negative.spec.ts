import { TestBed } from '@angular/core/testing';
import { ThemeService } from './theme.service';

const STORAGE_KEY = 'admin-theme';

describe('ThemeService (Admin) - negative', () => {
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

  describe('initialize()', () => {
    it('should fall back to "dark" for unknown value in localStorage', () => {
      localStorage.setItem(STORAGE_KEY, 'unknown');
      service.initialize();
      expect(service.currentThemeName()).toBe('dark');
    });
  });
});
