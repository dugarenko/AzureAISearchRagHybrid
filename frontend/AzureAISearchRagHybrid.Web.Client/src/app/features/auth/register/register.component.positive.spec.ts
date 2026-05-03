import { TestBed, ComponentFixture } from '@angular/core/testing';
import { signal } from '@angular/core';
import { of } from 'rxjs';
import { provideRouter } from '@angular/router';
import { provideAnimationsAsync } from '@angular/platform-browser/animations/async';
import { RegisterComponent } from './register.component';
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

describe('RegisterComponent - positive', () => {
  let component: RegisterComponent;
  let fixture: ComponentFixture<RegisterComponent>;
  let authServiceSpy: jasmine.SpyObj<AuthService>;

  const validFormValue = {
    firstName: 'Jan',
    lastName: 'Kowalski',
    email: 'jan@test.com',
    password: 'haslo123',
    confirmPassword: 'haslo123'
  };

  beforeEach(async () => {
    authServiceSpy = jasmine.createSpyObj('AuthService', ['register']);

    await TestBed.configureTestingModule({
      imports: [RegisterComponent],
      providers: [
        provideRouter([]),
        provideAnimationsAsync(),
        { provide: AuthService, useValue: authServiceSpy },
        { provide: ClientI18nService, useValue: i18nMock },
        { provide: ThemeService, useValue: themeMock }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(RegisterComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  describe('form validation', () => {
    it('should be valid with correct values and matching passwords', () => {
      component.form.setValue(validFormValue);
      expect(component.form.valid).toBeTrue();
    });
  });

  describe('passwordsMatchValidator', () => {
    it('should have no error when passwords match', () => {
      component.form.setValue(validFormValue);
      expect(component.form.errors).toBeNull();
    });

    it('should have no error when both password fields are empty', () => {
      component.form.setValue({ ...validFormValue, password: '', confirmPassword: '' });
      expect(component.form.errors?.['passwordsMismatch']).toBeFalsy();
    });
  });

  describe('selectLocale()', () => {
    it('should call i18n.setLocale with given locale', () => {
      component.selectLocale('de');
      expect(i18nMock.setLocale).toHaveBeenCalledWith('de');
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
      expect(component.getLocaleLabel('en')).toBe('language.en');
    });
  });

  describe('togglePasswordVisibility()', () => {
    it('should toggle hidePassword from true to false', () => {
      expect(component.hidePassword()).toBeTrue();
      component.togglePasswordVisibility();
      expect(component.hidePassword()).toBeFalse();
    });

    it('should toggle hidePassword back to true on second call', () => {
      component.togglePasswordVisibility();
      component.togglePasswordVisibility();
      expect(component.hidePassword()).toBeTrue();
    });
  });

  describe('toggleConfirmPasswordVisibility()', () => {
    it('should toggle hideConfirmPassword', () => {
      expect(component.hideConfirmPassword()).toBeTrue();
      component.toggleConfirmPasswordVisibility();
      expect(component.hideConfirmPassword()).toBeFalse();
    });
  });

  describe('onSubmit()', () => {
    beforeEach(() => {
      authServiceSpy.register.and.returnValue(of({ email: 'jan@test.com', message: 'ok' }));
      component.form.setValue(validFormValue);
    });

    it('should call authService.register with form values', () => {
      component.onSubmit();
      expect(authServiceSpy.register).toHaveBeenCalledWith({
        firstName: 'Jan',
        lastName: 'Kowalski',
        email: 'jan@test.com',
        password: 'haslo123'
      });
    });

    it('should set registeredEmail signal on success', () => {
      component.onSubmit();
      expect(component.registeredEmail()).toBe('jan@test.com');
    });

    it('should clear isLoading after success', () => {
      component.onSubmit();
      expect(component.isLoading()).toBeFalse();
    });
  });
});
