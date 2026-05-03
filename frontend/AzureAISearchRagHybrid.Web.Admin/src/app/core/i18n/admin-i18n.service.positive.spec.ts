import { TestBed } from '@angular/core/testing';
import { of } from 'rxjs';
import { AdminI18nService } from './admin-i18n.service';
import { LocalizationService } from '../services/localization.service';

describe('AdminI18nService - positive', () => {
  let service: AdminI18nService;
  let localizationMock: jasmine.SpyObj<LocalizationService>;

  const setup = () => {
    localizationMock = jasmine.createSpyObj('LocalizationService', ['getSupportedCultures']);
    localizationMock.getSupportedCultures.and.returnValue(of(['pl', 'en', 'de']));

    TestBed.configureTestingModule({
      providers: [
        { provide: LocalizationService, useValue: localizationMock }
      ]
    });

    service = TestBed.inject(AdminI18nService);
  };

  afterEach(() => {
    localStorage.clear();
    TestBed.resetTestingModule();
  });

  describe('initial locale', () => {
    it('should use stored locale from localStorage', () => {
      localStorage.setItem('admin-language', 'en');
      setup();
      expect(service.currentLocale()).toBe('en');
    });

    it('should use stored "de" locale from localStorage', () => {
      localStorage.setItem('admin-language', 'de');
      setup();
      expect(service.currentLocale()).toBe('de');
    });

    it('should default to en when browser lang starts with "en"', () => {
      localStorage.removeItem('admin-language');
      spyOnProperty(navigator, 'language').and.returnValue('en-US');
      setup();
      expect(service.currentLocale()).toBe('en');
    });

    it('should default to de when browser lang starts with "de"', () => {
      localStorage.removeItem('admin-language');
      spyOnProperty(navigator, 'language').and.returnValue('de-DE');
      setup();
      expect(service.currentLocale()).toBe('de');
    });
  });

  describe('setLocale()', () => {
    beforeEach(() => { localStorage.clear(); setup(); });

    it('should change currentLocale to en', () => {
      service.setLocale('en');
      expect(service.currentLocale()).toBe('en');
    });

    it('should change currentLocale to de', () => {
      service.setLocale('de');
      expect(service.currentLocale()).toBe('de');
    });

    it('should persist locale to localStorage', () => {
      service.setLocale('en');
      expect(localStorage.getItem('admin-language')).toBe('en');
    });
  });

  describe('t()', () => {
    beforeEach(() => { localStorage.clear(); setup(); });

    it('should return a non-empty string for a valid key', () => {
      const result = service.t('common.close' as any);
      expect(typeof result).toBe('string');
      expect(result.length).toBeGreaterThan(0);
    });

    it('should interpolate params into template', () => {
      const result = service.t('dashboard.components.checked' as any, { count: 5 });
      expect(result).toContain('5');
    });
  });

  describe('initialize()', () => {
    beforeEach(() => { localStorage.clear(); setup(); });

    it('should be a no-op (does not throw)', () => {
      expect(() => service.initialize()).not.toThrow();
    });

    it('should not change currentLocale', () => {
      localStorage.setItem('admin-language', 'en');
      const localeBefore = service.currentLocale();
      service.initialize();
      expect(service.currentLocale()).toBe(localeBefore);
    });
  });

  describe('loadSupportedLocales()', () => {
    beforeEach(() => { localStorage.clear(); setup(); });

    it('should call localizationService.getSupportedCultures', () => {
      service.loadSupportedLocales().subscribe();
      expect(localizationMock.getSupportedCultures).toHaveBeenCalled();
    });

    it('should update supportedLocales signal with returned cultures', () => {
      localizationMock.getSupportedCultures.and.returnValue(of(['pl', 'en', 'de', 'fr']));
      service.loadSupportedLocales().subscribe();
      expect(service.supportedLocales()).toEqual(['pl', 'en', 'de', 'fr']);
    });

    it('should return an Observable of strings', (done) => {
      service.loadSupportedLocales().subscribe(cultures => {
        expect(Array.isArray(cultures)).toBeTrue();
        done();
      });
    });
  });
});
