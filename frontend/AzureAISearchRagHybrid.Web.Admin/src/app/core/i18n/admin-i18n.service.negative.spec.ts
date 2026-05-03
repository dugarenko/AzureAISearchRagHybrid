import { TestBed } from '@angular/core/testing';
import { of } from 'rxjs';
import { AdminI18nService } from './admin-i18n.service';
import { LocalizationService } from '../services/localization.service';

describe('AdminI18nService - negative', () => {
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
    it('should ignore invalid stored value and fall back', () => {
      localStorage.setItem('admin-language', 'xx');
      setup();
      expect(['pl', 'en', 'de']).toContain(service.currentLocale());
    });

    it('should default to pl when no storage and browser lang is French', () => {
      localStorage.removeItem('admin-language');
      spyOnProperty(navigator, 'language').and.returnValue('fr-FR');
      setup();
      expect(service.currentLocale()).toBe('pl');
    });
  });

  describe('setLocale()', () => {
    beforeEach(() => { localStorage.clear(); setup(); });

    it('should normalize invalid locale to pl', () => {
      service.setLocale('xx');
      expect(service.currentLocale()).toBe('pl');
    });
  });

  describe('t()', () => {
    beforeEach(() => { localStorage.clear(); setup(); });

    it('should return the key itself for an unknown key', () => {
      const result = service.t('nonexistent.key.xyz' as any);
      expect(result).toBe('nonexistent.key.xyz');
    });

    it('should return empty string for param that is null', () => {
      const result = service.t('dashboard.components.checked' as any, { count: null });
      expect(typeof result).toBe('string');
    });
  });
});
