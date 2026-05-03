import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideRouter } from '@angular/router';
import { of } from 'rxjs';
import { AppComponent } from './app.component';
import { ClientI18nService } from './core/i18n/client-i18n.service';
import { ThemeService } from './core/services/theme.service';

describe('AppComponent - positive', () => {
  let themeServiceSpy: jasmine.SpyObj<ThemeService>;
  let i18nServiceSpy: jasmine.SpyObj<ClientI18nService>;

  beforeEach(async () => {
    themeServiceSpy = jasmine.createSpyObj('ThemeService', ['initialize', 'setTheme']);
    i18nServiceSpy = jasmine.createSpyObj('ClientI18nService', [
      'initialize', 'setLocale', 'loadSupportedLocales', 't'
    ]);
    i18nServiceSpy.loadSupportedLocales.and.returnValue(of([]));

    await TestBed.configureTestingModule({
      imports: [AppComponent],
      providers: [
        provideRouter([]),
        provideHttpClient(),
        { provide: ThemeService, useValue: themeServiceSpy },
        { provide: ClientI18nService, useValue: i18nServiceSpy }
      ]
    }).compileComponents();
  });

  it('should create the app', () => {
    const fixture = TestBed.createComponent(AppComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });

  it('should call loadSupportedLocales on ngOnInit', () => {
    const fixture = TestBed.createComponent(AppComponent);
    fixture.detectChanges();
    expect(i18nServiceSpy.loadSupportedLocales).toHaveBeenCalled();
  });

  it('should call themeService.initialize on ngOnInit', () => {
    const fixture = TestBed.createComponent(AppComponent);
    fixture.detectChanges();
    expect(themeServiceSpy.initialize).toHaveBeenCalled();
  });

  it('should call i18nService.initialize on ngOnInit', () => {
    const fixture = TestBed.createComponent(AppComponent);
    fixture.detectChanges();
    expect(i18nServiceSpy.initialize).toHaveBeenCalled();
  });
});
