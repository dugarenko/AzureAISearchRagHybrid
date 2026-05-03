import { TestBed, ComponentFixture } from '@angular/core/testing';
import { signal } from '@angular/core';
import { of } from 'rxjs';
import { Router } from '@angular/router';
import { provideRouter } from '@angular/router';
import { provideAnimationsAsync } from '@angular/platform-browser/animations/async';
import { LoginComponent } from './login.component';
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

describe('LoginComponent - positive', () => {
  let component: LoginComponent;
  let fixture: ComponentFixture<LoginComponent>;
  let authServiceSpy: jasmine.SpyObj<AuthService>;
  let router: Router;

  const validFormValue = { email: 'user@test.com', password: 'haslo123' };

  beforeEach(async () => {
    authServiceSpy = jasmine.createSpyObj('AuthService', ['login']);

    await TestBed.configureTestingModule({
      imports: [LoginComponent],
      providers: [
        provideRouter([]),
        provideAnimationsAsync(),
        { provide: AuthService, useValue: authServiceSpy },
        { provide: ClientI18nService, useValue: i18nMock },
        { provide: ThemeService, useValue: themeMock }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(LoginComponent);
    component = fixture.componentInstance;
    router = TestBed.inject(Router);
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
    it('should call i18n.setLocale with given locale', () => {
      component.selectLocale('en');
      expect(i18nMock.setLocale).toHaveBeenCalledWith('en');
    });
  });

  describe('selectTheme()', () => {
    it('should call themeService.setTheme with given theme', () => {
      component.selectTheme('dark');
      expect(themeMock.setTheme).toHaveBeenCalledWith('dark');
    });
  });

  describe('getLocaleLabel()', () => {
    it('should return translation for locale key', () => {
      const result = component.getLocaleLabel('pl');
      expect(result).toBe('language.pl');
    });
  });

  describe('togglePassword()', () => {
    it('should toggle hidePassword signal', () => {
      expect(component.hidePassword()).toBeTrue();
      component.togglePassword();
      expect(component.hidePassword()).toBeFalse();
      component.togglePassword();
      expect(component.hidePassword()).toBeTrue();
    });
  });

  describe('onSubmit()', () => {
    beforeEach(() => {
      authServiceSpy.login.and.returnValue(of({
        accessToken: 'tok', refreshToken: 'ref',
        expiresIn: 3600, userId: 1, email: 'user@test.com', roles: []
      }));
      component.form.setValue(validFormValue);
    });

    it('should call authService.login with form values', () => {
      component.onSubmit();
      expect(authServiceSpy.login).toHaveBeenCalledWith({
        email: 'user@test.com', password: 'haslo123'
      });
    });

    it('should navigate to /chat on successful login', () => {
      const navigateSpy = spyOn(router, 'navigate');
      component.onSubmit();
      expect(navigateSpy).toHaveBeenCalledWith(['/chat']);
    });

    it('should clear isLoading after successful login', () => {
      component.onSubmit();
      expect(component.isLoading()).toBeFalse();
    });
  });
});
