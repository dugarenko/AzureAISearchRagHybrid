import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { NoopAnimationsModule } from '@angular/platform-browser/animations';
import { MatSnackBar } from '@angular/material/snack-bar';
import { throwError } from 'rxjs';
import { ChangePasswordComponent } from './change-password.component';
import { AdminAuthService } from '../../../core/services/admin-auth.service';
import { AdminI18nService } from '../../../core/i18n/admin-i18n.service';

describe('ChangePasswordComponent (Admin) - negative', () => {
  let fixture: ComponentFixture<ChangePasswordComponent>;
  let component: ChangePasswordComponent;
  let authSpy: jasmine.SpyObj<AdminAuthService>;
  let snackBarSpy: jasmine.SpyObj<MatSnackBar>;
  let routerSpy: jasmine.SpyObj<Router>;
  let i18nStub: Partial<AdminI18nService>;

  beforeEach(async () => {
    authSpy     = jasmine.createSpyObj('AdminAuthService', ['changePassword', 'logout']);
    snackBarSpy = jasmine.createSpyObj('MatSnackBar', ['open']);
    routerSpy   = jasmine.createSpyObj('Router', ['navigate']);
    i18nStub    = { t: (key: string) => key };

    await TestBed.configureTestingModule({
      imports: [ChangePasswordComponent, NoopAnimationsModule],
      providers: [
        provideRouter([]),
        { provide: AdminAuthService, useValue: authSpy },
        { provide: MatSnackBar,      useValue: snackBarSpy },
        { provide: Router,           useValue: routerSpy },
        { provide: AdminI18nService, useValue: i18nStub }
      ]
    }).compileComponents();

    fixture   = TestBed.createComponent(ChangePasswordComponent);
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

  it('should be invalid when newPassword is shorter than 8 chars', () => {
    component.form.setValue({ currentPassword: 'Old', newPassword: 'Short1', confirmPassword: 'Short1' });
    expect(component.newPasswordControl.hasError('minlength')).toBeTrue();
  });

  it('should be invalid when newPassword has no digit', () => {
    component.form.setValue({ currentPassword: 'Old', newPassword: 'NoDigitPass', confirmPassword: 'NoDigitPass' });
    expect(component.newPasswordControl.hasError('pattern')).toBeTrue();
  });

  it('should have passwordsMismatch error when passwords differ', () => {
    component.form.setValue({ currentPassword: 'Old', newPassword: 'NewPass1', confirmPassword: 'Different1' });
    component.confirmPasswordControl.updateValueAndValidity();
    expect(component.confirmPasswordControl.hasError('passwordsMismatch')).toBeTrue();
  });

  it('should not call changePassword when form is invalid', () => {
    component.onSubmit();
    expect(authSpy.changePassword).not.toHaveBeenCalled();
  });

  it('should mark form as touched when submitted invalid', () => {
    component.onSubmit();
    expect(component.currentPasswordControl.touched).toBeTrue();
  });

  it('should open error snackbar on API error', () => {
    authSpy.changePassword.and.returnValue(throwError(() => new Error('Aktualne hasło jest nieprawidłowe.')));
    component.form.setValue({ currentPassword: 'wrong', newPassword: 'NewPass1', confirmPassword: 'NewPass1' });
    component.onSubmit();
    expect(snackBarSpy.open).toHaveBeenCalledWith(
      'Aktualne hasło jest nieprawidłowe.', jasmine.any(String), jasmine.objectContaining({ panelClass: jasmine.arrayContaining(['snackbar-error']) })
    );
  });

  it('should set isLoading to false after API error', () => {
    authSpy.changePassword.and.returnValue(throwError(() => new Error('błąd')));
    component.form.setValue({ currentPassword: 'wrong', newPassword: 'NewPass1', confirmPassword: 'NewPass1' });
    component.onSubmit();
    expect(component.isLoading()).toBeFalse();
  });

  it('should not call logout on API error', () => {
    authSpy.changePassword.and.returnValue(throwError(() => new Error('błąd')));
    component.form.setValue({ currentPassword: 'wrong', newPassword: 'NewPass1', confirmPassword: 'NewPass1' });
    component.onSubmit();
    expect(authSpy.logout).not.toHaveBeenCalled();
  });
});
