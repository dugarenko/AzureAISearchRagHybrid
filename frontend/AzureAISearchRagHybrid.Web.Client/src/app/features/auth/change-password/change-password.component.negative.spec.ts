import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { NoopAnimationsModule } from '@angular/platform-browser/animations';
import { MatSnackBar } from '@angular/material/snack-bar';
import { throwError } from 'rxjs';
import { ChangePasswordComponent } from './change-password.component';
import { AuthService } from '../../../core/services/auth.service';
import { ClientI18nService } from '../../../core/i18n/client-i18n.service';

describe('ChangePasswordComponent (Client) - negative', () => {
  let fixture: ComponentFixture<ChangePasswordComponent>;
  let component: ChangePasswordComponent;
  let authSpy: jasmine.SpyObj<AuthService>;
  let snackBarSpy: jasmine.SpyObj<MatSnackBar>;
  let routerSpy: jasmine.SpyObj<Router>;
  let i18nStub: Partial<ClientI18nService>;

  beforeEach(async () => {
    authSpy = jasmine.createSpyObj('AuthService', ['changePassword', 'clearAuthData']);
    snackBarSpy = jasmine.createSpyObj('MatSnackBar', ['open']);
    routerSpy = jasmine.createSpyObj('Router', ['navigate']);
    i18nStub = { t: (key: string) => key };

    await TestBed.configureTestingModule({
      imports: [ChangePasswordComponent, NoopAnimationsModule],
      providers: [
        provideRouter([]),
        { provide: AuthService, useValue: authSpy },
        { provide: MatSnackBar, useValue: snackBarSpy },
        { provide: Router, useValue: routerSpy },
        { provide: ClientI18nService, useValue: i18nStub }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(ChangePasswordComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should start with invalid form', () => {
    expect(component.form.invalid).toBeTrue();
  });

  it('should be invalid when currentPassword is empty', () => {
    component.form.setValue({ currentPassword: '', newPassword: 'NewPass1', confirmPassword: 'NewPass1' });
    expect(component.currentPasswordControl.hasError('required')).toBeTrue();
  });

  it('should be invalid when newPassword is too short', () => {
    component.form.setValue({ currentPassword: 'old', newPassword: 'Short1', confirmPassword: 'Short1' });
    expect(component.newPasswordControl.hasError('minlength')).toBeTrue();
  });

  it('should be invalid when newPassword has no uppercase', () => {
    component.form.setValue({ currentPassword: 'old', newPassword: 'nouppercase1', confirmPassword: 'nouppercase1' });
    expect(component.newPasswordControl.hasError('pattern')).toBeTrue();
  });

  it('should be invalid when newPassword has no digit', () => {
    component.form.setValue({ currentPassword: 'old', newPassword: 'NoDigitPass', confirmPassword: 'NoDigitPass' });
    expect(component.newPasswordControl.hasError('pattern')).toBeTrue();
  });

  it('should have passwordsMismatch error when passwords differ', () => {
    component.form.setValue({ currentPassword: 'old', newPassword: 'NewPass1', confirmPassword: 'Different1' });
    component.confirmPasswordControl.updateValueAndValidity();
    expect(component.confirmPasswordControl.hasError('passwordsMismatch')).toBeTrue();
  });

  describe('onSubmit()', () => {
    it('should not call changePassword when form is invalid', () => {
      component.onSubmit();
      expect(authSpy.changePassword).not.toHaveBeenCalled();
    });

    it('should mark all fields as touched on invalid submit', () => {
      component.onSubmit();
      expect(component.currentPasswordControl.touched).toBeTrue();
      expect(component.newPasswordControl.touched).toBeTrue();
    });

    it('should open error snackbar with API error message', () => {
      authSpy.changePassword.and.returnValue(throwError(() => new Error('Invalid current password')));
      component.form.setValue({ currentPassword: 'wrong', newPassword: 'NewPass1', confirmPassword: 'NewPass1' });
      component.onSubmit();
      expect(snackBarSpy.open).toHaveBeenCalledWith(
        'Invalid current password', 'OK', jasmine.objectContaining({ panelClass: jasmine.arrayContaining(['snack-error']) })
      );
    });

    it('should set isLoading to false after API error', () => {
      authSpy.changePassword.and.returnValue(throwError(() => new Error('error')));
      component.form.setValue({ currentPassword: 'wrong', newPassword: 'NewPass1', confirmPassword: 'NewPass1' });
      component.onSubmit();
      expect(component.isLoading()).toBeFalse();
    });

    it('should not clear auth data on API error', () => {
      authSpy.changePassword.and.returnValue(throwError(() => new Error('error')));
      component.form.setValue({ currentPassword: 'wrong', newPassword: 'NewPass1', confirmPassword: 'NewPass1' });
      component.onSubmit();
      expect(authSpy.clearAuthData).not.toHaveBeenCalled();
    });
  });
});
