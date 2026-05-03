import { TestBed, ComponentFixture } from '@angular/core/testing';
import { signal } from '@angular/core';
import { of, throwError } from 'rxjs';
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

describe('RegisterComponent - negative', () => {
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

  describe('form validation', () => {
    it('should be invalid when empty', () => {
      expect(component.form.invalid).toBeTrue();
    });

    it('should be invalid when email format is wrong', () => {
      component.form.setValue({ ...validFormValue, email: 'not-an-email' });
      expect(component.emailControl.errors?.['email']).toBeTruthy();
    });

    it('should be invalid when password is shorter than 6 characters', () => {
      component.form.setValue({ ...validFormValue, password: '123', confirmPassword: '123' });
      expect(component.passwordControl.errors?.['minlength']).toBeTruthy();
    });

    it('should be invalid when firstName is empty', () => {
      component.form.setValue({ ...validFormValue, firstName: '' });
      expect(component.firstNameControl.errors?.['required']).toBeTruthy();
    });

    it('should be invalid when lastName is empty', () => {
      component.form.setValue({ ...validFormValue, lastName: '' });
      expect(component.lastNameControl.errors?.['required']).toBeTruthy();
    });
  });

  describe('passwordsMatchValidator', () => {
    it('should set passwordsMismatch error when passwords differ', () => {
      component.form.setValue({ ...validFormValue, confirmPassword: 'different_password' });
      expect(component.form.errors?.['passwordsMismatch']).toBeTrue();
    });
  });

  describe('onSubmit()', () => {
    it('should not call register when form is invalid', () => {
      component.onSubmit();
      expect(authServiceSpy.register).not.toHaveBeenCalled();
    });

    it('should mark all fields as touched when form is invalid', () => {
      component.onSubmit();
      expect(component.emailControl.touched).toBeTrue();
    });

    it('should set errorMessage on registration failure', () => {
      authServiceSpy.register.and.returnValue(throwError(() => new Error('Email already exists')));
      component.form.setValue(validFormValue);
      component.onSubmit();
      expect(component.errorMessage()).toBe('Email already exists');
    });

    it('should clear isLoading after failure', () => {
      authServiceSpy.register.and.returnValue(throwError(() => new Error('Error')));
      component.form.setValue(validFormValue);
      component.onSubmit();
      expect(component.isLoading()).toBeFalse();
    });
  });
});
