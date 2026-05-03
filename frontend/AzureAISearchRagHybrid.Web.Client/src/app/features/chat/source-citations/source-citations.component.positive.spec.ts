import { TestBed, ComponentFixture } from '@angular/core/testing';
import { signal } from '@angular/core';
import { of } from 'rxjs';
import { provideAnimationsAsync } from '@angular/platform-browser/animations/async';
import { SourceCitationsComponent } from './source-citations.component';
import { ClientI18nService } from '../../../core/i18n/client-i18n.service';

const i18nMock = {
  t: (key: string) => key,
  setLocale: jasmine.createSpy('setLocale'),
  supportedLocales: signal(['pl', 'en', 'de'] as readonly string[]),
  currentLocale: signal<'pl' | 'en' | 'de'>('pl'),
  loadSupportedLocales: () => of([]),
  initialize: () => {}
};

describe('SourceCitationsComponent - positive', () => {
  let component: SourceCitationsComponent;
  let fixture: ComponentFixture<SourceCitationsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [SourceCitationsComponent],
      providers: [
        provideAnimationsAsync(),
        { provide: ClientI18nService, useValue: i18nMock }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(SourceCitationsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  describe('formatScore()', () => {
    it('should format 0.85 as "85%"', () => {
      expect(component.formatScore(0.85)).toBe('85%');
    });

    it('should format 1.0 as "100%"', () => {
      expect(component.formatScore(1.0)).toBe('100%');
    });

    it('should format 0.0 as "0%"', () => {
      expect(component.formatScore(0.0)).toBe('0%');
    });

    it('should round 0.856 to "86%"', () => {
      expect(component.formatScore(0.856)).toBe('86%');
    });

    it('should round 0.854 to "85%"', () => {
      expect(component.formatScore(0.854)).toBe('85%');
    });
  });

  describe('truncateExcerpt()', () => {
    it('should return text as-is when shorter than default maxLength (200)', () => {
      expect(component.truncateExcerpt('krotki tekst')).toBe('krotki tekst');
    });

    it('should not truncate text of exactly 200 characters', () => {
      const exactText = 'a'.repeat(200);
      expect(component.truncateExcerpt(exactText)).toBe(exactText);
    });

    it('should truncate text longer than 200 characters and append ellipsis', () => {
      const longText = 'a'.repeat(250);
      const result = component.truncateExcerpt(longText);
      expect(result).toBe('a'.repeat(200) + '…');
      expect(result.length).toBe(201);
    });

    it('should use custom maxLength', () => {
      expect(component.truncateExcerpt('hello world', 5)).toBe('hello…');
    });
  });
});
