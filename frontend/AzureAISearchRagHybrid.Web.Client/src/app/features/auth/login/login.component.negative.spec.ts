import { TestBed, ComponentFixture } from '@angular/core/testing';
import { signal } from '@angular/core';
import { of, throwError } from 'rxjs';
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

describe('LoginComponent - negative', () => {
  let component: LoginComponent;
  let fixture: ComponentFixture<LoginComponent>;
  let authServiceSpy: jasmine.SpyObj<AuthService>;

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
    fixture.detectChanges();
  });

  describe('form validation', () => {
    it('should be invalid when empty', () => {
      expect(component.form.invalid).toBeTrue();
    });

    it('should be invalid with malformed email', () => {
      component.form.setValue({ email: 'not-email', password: 'haslo123' });
      expect(component.emailControl.errors?.['email']).toBeTruthy();
    });

    it('should be invalid when password shorter than 6 chars', () => {
      component.form.setValue({ email: 'user@test.com', password: '123' });
      expect(component.passwordControl.errors?.['minlength']).toBeTruthy();
    });
  });

  describe('onSubmit()', () => {
    it('should not call login when form is invalid', () => {
      component.onSubmit();
      expect(authServiceSpy.login).not.toHaveBeenCalled();
    });

    it('should mark all fields as touched when form is invalid', () => {
      component.onSubmit();
      expect(component.emailControl.touched).toBeTrue();
    });

    it('should set errorMessage on login failure', () => {
      authServiceSpy.login.and.returnValue(throwError(() => new Error('Invalid credentials')));
      component.form.setValue(validFormValue);
      component.onSubmit();
      expect(component.errorMessage()).toBe('Invalid credentials');
    });

    it('should clear isLoading on login failure', () => {
      authServiceSpy.login.and.returnValue(throwError(() => new Error('Error')));
      component.form.setValue(validFormValue);
      component.onSubmit();
      expect(component.isLoading()).toBeFalse();
    });
  });
});
