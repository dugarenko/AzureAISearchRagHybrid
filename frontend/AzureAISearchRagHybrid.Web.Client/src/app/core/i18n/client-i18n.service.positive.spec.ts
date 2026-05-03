import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { of } from 'rxjs';
import { ClientI18nService } from './client-i18n.service';
import { LocalizationService } from '../services/localization.service';

const STORAGE_KEY = 'client-language';

describe('ClientI18nService - positive', () => {
  let service: ClientI18nService;
  let localizationServiceSpy: jasmine.SpyObj<LocalizationService>;

  beforeEach(() => {
    localStorage.clear();
    document.documentElement.lang = '';

    localizationServiceSpy = jasmine.createSpyObj('LocalizationService', ['getSupportedCultures']);
    localizationServiceSpy.getSupportedCultures.and.returnValue(of([]));

    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: LocalizationService, useValue: localizationServiceSpy }
      ]
    });

    service = TestBed.inject(ClientI18nService);
  });

  afterEach(() => localStorage.clear());

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should have default locale "pl"', () => {
    expect(service.currentLocale()).toBe('pl');
  });

  describe('t()', () => {
    it('should return translated string for existing key', () => {
      const result = service.t('app.name');
      expect(result).toBeTruthy();
      expect(typeof result).toBe('string');
    });

    it('should interpolate {token} params', () => {
      const result = service.t('paginator.rangeLabel', {
        start: 1, end: 10, length: 100
      });
      expect(result).not.toContain('{start}');
      expect(result).not.toContain('{end}');
      expect(result).not.toContain('{length}');
    });

    it('should return translation in current locale after setLocale', () => {
      service.t('app.name');
      service.setLocale('en');
      const enResult = service.t('app.name');
      expect(typeof enResult).toBe('string');
      expect(enResult).toBeTruthy();
    });
  });

  describe('setLocale()', () => {
    it('should set locale to "en"', () => {
      service.setLocale('en');
      expect(service.currentLocale()).toBe('en');
    });

    it('should set locale to "de"', () => {
      service.setLocale('de');
      expect(service.currentLocale()).toBe('de');
    });

    it('should persist locale to localStorage', () => {
      service.setLocale('en');
      expect(localStorage.getItem(STORAGE_KEY)).toBe('en');
    });

    it('should update document.documentElement.lang', () => {
      service.setLocale('de');
      expect(document.documentElement.lang).toBe('de');
    });
  });

  describe('initialize()', () => {
    it('should apply locale from localStorage', () => {
      localStorage.setItem(STORAGE_KEY, 'en');
      service.initialize();
      expect(service.currentLocale()).toBe('en');
    });

    it('should fall back to browser locale when localStorage is empty', () => {
      service.initialize();
      expect(['pl', 'en', 'de']).toContain(service.currentLocale());
    });

    it('should persist applied locale to localStorage', () => {
      localStorage.setItem(STORAGE_KEY, 'de');
      service.initialize();
      expect(localStorage.getItem(STORAGE_KEY)).toBe('de');
    });
  });

  describe('loadSupportedLocales()', () => {
    it('should call localizationService.getSupportedCultures', () => {
      localizationServiceSpy.getSupportedCultures.and.returnValue(of(['pl', 'en']));
      service.loadSupportedLocales().subscribe();
      expect(localizationServiceSpy.getSupportedCultures).toHaveBeenCalled();
    });

    it('should update supportedLocales signal with returned cultures', () => {
      localizationServiceSpy.getSupportedCultures.and.returnValue(of(['pl', 'en', 'de']));
      service.loadSupportedLocales().subscribe();
      expect(service.supportedLocales()).toEqual(['pl', 'en', 'de']);
    });
  });
});
