import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { of } from 'rxjs';
import { ClientI18nService } from './client-i18n.service';
import { LocalizationService } from '../services/localization.service';

describe('ClientI18nService - negative', () => {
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

  describe('t()', () => {
    it('should return the key itself when translation is missing', () => {
      expect(service.t('non.existent.key')).toBe('non.existent.key');
    });

    it('should replace null/undefined params with empty string', () => {
      const result = service.t('paginator.rangeLabel', {
        start: null, end: undefined, length: 50
      });
      expect(result).not.toContain('{start}');
      expect(result).not.toContain('{end}');
    });
  });

  describe('setLocale()', () => {
    it('should fall back to "pl" for unsupported locale', () => {
      service.setLocale('fr');
      expect(service.currentLocale()).toBe('pl');
    });
  });
});
