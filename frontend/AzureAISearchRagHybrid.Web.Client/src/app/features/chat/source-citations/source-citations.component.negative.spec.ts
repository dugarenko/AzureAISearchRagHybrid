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

describe('SourceCitationsComponent - negative', () => {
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

  describe('truncateExcerpt()', () => {
    it('should return empty string for undefined', () => {
      expect(component.truncateExcerpt(undefined)).toBe('');
    });

    it('should return empty string for empty input', () => {
      expect(component.truncateExcerpt('')).toBe('');
    });
  });
});
