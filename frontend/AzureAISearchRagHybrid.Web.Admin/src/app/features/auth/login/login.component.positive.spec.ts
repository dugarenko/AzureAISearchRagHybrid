import { TestBed, ComponentFixture } from '@angular/core/testing';
import { signal } from '@angular/core';
import { of } from 'rxjs';
import { provideRouter } from '@angular/router';
import { Router } from '@angular/router';
import { provideAnimationsAsync } from '@angular/platform-browser/animations/async';
import { MatSnackBar } from '@angular/material/snack-bar';
import { LoginComponent } from './login.component';
import { AdminAuthService } from '../../../core/services/admin-auth.service';
import { AdminI18nService } from '../../../core/i18n/admin-i18n.service';
import { ThemeService } from '../../../core/services/theme.service';
import { ColorScheme } from '../../../core/models/color-scheme.model';

const loginResponse = {
  accessToken: 'tok', tokenType: 'Bearer', expiresIn: 3600,
  userId: 1, email: 'admin@test.com', fullName: 'Admin', roles: ['Admin']
};

const lightScheme: ColorScheme = {
  name: 'light', displayName: 'Light',
  primaryColor: '#000', accentColor: '#000', sidenavColor: '#fff',
  isDark: false
};

const darkScheme: ColorScheme = {
  name: 'dark', displayName: 'Dark',
  primaryColor: '#fff', accentColor: '#fff', sidenavColor: '#000',
  isDark: true
};

const i18nMock = {
  t:                   (key: string) => key,
  setLocale:           jasmine.createSpy('setLocale'),
  supportedLocales:    signal(['pl', 'en', 'de'] as readonly string[]),
  currentLocale:       signal<string>('pl'),
  loadSupportedLocales: () => of([]),
  initialize:          () => {}
};

const themeMock = {
  currentThemeName: signal<'light' | 'dark'>('light'),
  selectTheme:      jasmine.createSpy('selectTheme'),
  initialize:       jasmine.createSpy('initialize')
};

describe('LoginComponent (Admin) - positive', () => {
  let component: LoginComponent;
  let fixture: ComponentFixture<LoginComponent>;
  let authServiceSpy: jasmine.SpyObj<AdminAuthService>;
  let snackBarSpy: jasmine.SpyObj<MatSnackBar>;
  let router: Router;

  const validFormValue = { email: 'admin@test.com', password: 'pass1234' };

  beforeEach(async () => {
    authServiceSpy = jasmine.createSpyObj('AdminAuthService', [
      'login', 'logout', 'isAuthenticated', 'isAdmin', 'getToken'
    ]);
    snackBarSpy = jasmine.createSpyObj('MatSnackBar', ['open']);
    authServiceSpy.getToken.and.returnValue(null);

    await TestBed.configureTestingModule({
      imports: [LoginComponent],
      providers: [
        provideRouter([]),
        provideAnimationsAsync(),
        { provide: AdminAuthService, useValue: authServiceSpy },
        { provide: AdminI18nService, useValue: i18nMock },
        { provide: ThemeService,     useValue: themeMock },
        { provide: MatSnackBar,      useValue: snackBarSpy }
      ]
    }).compileComponents();

    fixture   = TestBed.createComponent(LoginComponent);
    component = fixture.componentInstance;
    router    = TestBed.inject(Router);
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  describe('form validation', () => {
    it('should be valid with correct email and password', () => {
      component.form.setValue(validFormValue);
      expect(component.form.valid).toBeTrue();
    });
  });

  describe('selectLocale()', () => {
    it('should call i18n.setLocale', () => {
      component.selectLocale('en');
      expect(i18nMock.setLocale).toHaveBeenCalledWith('en');
    });
  });

  describe('selectTheme()', () => {
    it('should call themeService.selectTheme', () => {
      component.selectTheme(darkScheme);
      expect(themeMock.selectTheme).toHaveBeenCalledWith(darkScheme);
    });
  });

  describe('getLocaleLabel()', () => {
    it('should return translation key for locale', () => {
      expect(component.getLocaleLabel('pl')).toBe('language.pl');
    });
  });

  describe('getThemeDisplayName()', () => {
    it('should return toolbar.theme.dark for dark scheme', () => {
      expect(component.getThemeDisplayName(darkScheme)).toBe('toolbar.theme.dark');
    });

    it('should return toolbar.theme.light for light scheme', () => {
      expect(component.getThemeDisplayName(lightScheme)).toBe('toolbar.theme.light');
    });
  });

  describe('isSchemeSelected()', () => {
    it('should return true for light when currentTheme is light', () => {
      expect(component.isSchemeSelected(lightScheme)).toBeTrue();
    });
  });

  describe('togglePassword()', () => {
    it('should toggle hidePassword from true to false', () => {
      expect(component.hidePassword()).toBeTrue();
      component.togglePassword();
      expect(component.hidePassword()).toBeFalse();
    });

    it('should toggle back to true on second call', () => {
      component.togglePassword();
      component.togglePassword();
      expect(component.hidePassword()).toBeTrue();
    });
  });

  describe('onSubmit()', () => {
    it('should call authService.login with form values', () => {
      authServiceSpy.login.and.returnValue(of(loginResponse));
      authServiceSpy.isAdmin.and.returnValue(true);
      component.form.setValue(validFormValue);
      component.onSubmit();
      expect(authServiceSpy.login).toHaveBeenCalledWith({
        email: 'admin@test.com', password: 'pass1234'
      });
    });

    it('should navigate to /dashboard when isAdmin returns true', () => {
      authServiceSpy.login.and.returnValue(of(loginResponse));
      authServiceSpy.isAdmin.and.returnValue(true);
      const navSpy = spyOn(router, 'navigate');
      component.form.setValue(validFormValue);
      component.onSubmit();
      expect(navSpy).toHaveBeenCalledWith(['/dashboard']);
    });

    it('should clear isLoading after successful login', () => {
      authServiceSpy.login.and.returnValue(of(loginResponse));
      authServiceSpy.isAdmin.and.returnValue(true);
      component.form.setValue(validFormValue);
      component.onSubmit();
      expect(component.isLoading()).toBeFalse();
    });
  });
});
