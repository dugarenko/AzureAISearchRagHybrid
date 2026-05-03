import { TestBed, ComponentFixture } from '@angular/core/testing';
import { signal } from '@angular/core';
import { of } from 'rxjs';
import { ActivatedRoute } from '@angular/router';
import { provideRouter } from '@angular/router';
import { provideAnimationsAsync } from '@angular/platform-browser/animations/async';
import { ActivateComponent } from './activate.component';
import { AuthService } from '../../../core/services/auth.service';
import { ClientI18nService } from '../../../core/i18n/client-i18n.service';
import { ThemeService } from '../../../core/services/theme.service';

const i18nMock = {
  t: (key: string) => key,
  setLocale: jasmine.createSpy('setLocale'),
  supportedLocales: signal(['pl', 'en', 'de'] as readonly string[]),
  currentLocale: signal<'pl' | 'en' | 'de'>('pl'),
  loadSupportedLocales: () => of([]),
  initialize: () => {}
};

const themeMock = {
  currentThemeName: signal<'light' | 'dark'>('light'),
  setTheme: jasmine.createSpy('setTheme'),
  initialize: jasmine.createSpy('initialize')
};

const createActivatedRouteMock = (token: string | null) => ({
  snapshot: {
    queryParamMap: {
      get: (key: string) => key === 'token' ? token : null
    }
  }
});

describe('ActivateComponent - positive', () => {
  let component: ActivateComponent;
  let fixture: ComponentFixture<ActivateComponent>;
  let authServiceSpy: jasmine.SpyObj<AuthService>;

  const setupComponent = async (token: string | null) => {
    authServiceSpy = jasmine.createSpyObj('AuthService', ['activateAccount']);

    await TestBed.configureTestingModule({
      imports: [ActivateComponent],
      providers: [
        provideRouter([]),
        provideAnimationsAsync(),
        { provide: AuthService, useValue: authServiceSpy },
        { provide: ClientI18nService, useValue: i18nMock },
        { provide: ThemeService, useValue: themeMock },
        { provide: ActivatedRoute, useValue: createActivatedRouteMock(token) }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(ActivateComponent);
    component = fixture.componentInstance;
  };

  it('should create', async () => {
    await setupComponent('some-token');
    authServiceSpy.activateAccount.and.returnValue(of(undefined));
    fixture.detectChanges();
    expect(component).toBeTruthy();
  });

  describe('selectLocale()', () => {
    it('should call i18n.setLocale', async () => {
      await setupComponent('tok');
      authServiceSpy.activateAccount.and.returnValue(of(undefined));
      fixture.detectChanges();
      component.selectLocale('en');
      expect(i18nMock.setLocale).toHaveBeenCalledWith('en');
    });
  });

  describe('selectTheme()', () => {
    it('should call themeService.setTheme', async () => {
      await setupComponent('tok');
      authServiceSpy.activateAccount.and.returnValue(of(undefined));
      fixture.detectChanges();
      component.selectTheme('dark');
      expect(themeMock.setTheme).toHaveBeenCalledWith('dark');
    });
  });

  describe('getLocaleLabel()', () => {
    it('should return translation for locale key', async () => {
      await setupComponent('tok');
      authServiceSpy.activateAccount.and.returnValue(of(undefined));
      fixture.detectChanges();
      expect(component.getLocaleLabel('pl')).toBe('language.pl');
    });
  });

  describe('when token is valid and activation succeeds', () => {
    beforeEach(async () => {
      await setupComponent('valid-token-123');
      authServiceSpy.activateAccount.and.returnValue(of(undefined));
      fixture.detectChanges();
    });

    it('should call authService.activateAccount with the token', () => {
      expect(authServiceSpy.activateAccount).toHaveBeenCalledWith('valid-token-123');
    });

    it('should set state to "success"', () => {
      expect(component.state()).toBe('success');
    });

    it('should not set errorMessage', () => {
      expect(component.errorMessage()).toBeNull();
    });
  });
});
