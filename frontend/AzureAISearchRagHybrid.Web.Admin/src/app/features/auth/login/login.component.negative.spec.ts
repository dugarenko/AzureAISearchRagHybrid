import { TestBed, ComponentFixture } from '@angular/core/testing';
import { signal } from '@angular/core';
import { of, throwError } from 'rxjs';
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

describe('LoginComponent (Admin) - negative', () => {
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

  describe('form validation', () => {
    it('should be invalid when empty', () => {
      expect(component.form.invalid).toBeTrue();
    });

    it('should be invalid with malformed email', () => {
      component.form.setValue({ email: 'not-email', password: 'pass1234' });
      expect(component.emailControl.errors?.['email']).toBeTruthy();
    });

    it('should be invalid when password shorter than 4 chars', () => {
      component.form.setValue({ email: 'admin@test.com', password: 'ab' });
      expect(component.passwordControl.errors?.['minlength']).toBeTruthy();
    });
  });

  describe('isSchemeSelected()', () => {
    it('should return false for dark when currentTheme is light', () => {
      expect(component.isSchemeSelected(darkScheme)).toBeFalse();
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
      expect(component.passwordControl.touched).toBeTrue();
    });

    it('should call logout and show snackbar when isAdmin returns false', () => {
      authServiceSpy.login.and.returnValue(of(loginResponse));
      authServiceSpy.isAdmin.and.returnValue(false);
      component.form.setValue(validFormValue);
      component.onSubmit();
      expect(authServiceSpy.logout).toHaveBeenCalled();
      expect(snackBarSpy.open).toHaveBeenCalledWith(
        'login.errors.accessDenied', 'common.close', jasmine.any(Object)
      );
    });

    it('should not navigate to /dashboard when isAdmin returns false', () => {
      authServiceSpy.login.and.returnValue(of(loginResponse));
      authServiceSpy.isAdmin.and.returnValue(false);
      const navSpy = spyOn(router, 'navigate');
      component.form.setValue(validFormValue);
      component.onSubmit();
      expect(navSpy).not.toHaveBeenCalledWith(['/dashboard']);
    });

    it('should show snackbar on login error', () => {
      authServiceSpy.login.and.returnValue(throwError(() => ({ error: { message: 'Bad credentials' } })));
      component.form.setValue(validFormValue);
      component.onSubmit();
      expect(snackBarSpy.open).toHaveBeenCalledWith(
        'Bad credentials', 'common.close', jasmine.any(Object)
      );
    });

    it('should fall back to i18n key when error has no message', () => {
      authServiceSpy.login.and.returnValue(throwError(() => ({ error: null })));
      component.form.setValue(validFormValue);
      component.onSubmit();
      expect(snackBarSpy.open).toHaveBeenCalledWith(
        'login.errors.invalidCredentials', 'common.close', jasmine.any(Object)
      );
    });

    it('should clear isLoading after login error', () => {
      authServiceSpy.login.and.returnValue(throwError(() => new Error('Error')));
      component.form.setValue(validFormValue);
      component.onSubmit();
      expect(component.isLoading()).toBeFalse();
    });
  });
});
