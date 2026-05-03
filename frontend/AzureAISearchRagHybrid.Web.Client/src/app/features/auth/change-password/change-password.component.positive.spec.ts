import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { NoopAnimationsModule } from '@angular/platform-browser/animations';
import { MatSnackBar } from '@angular/material/snack-bar';
import { of } from 'rxjs';
import { ChangePasswordComponent } from './change-password.component';
import { AuthService } from '../../../core/services/auth.service';
import { ClientI18nService } from '../../../core/i18n/client-i18n.service';

describe('ChangePasswordComponent (Client) - positive', () => {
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

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should start with all passwords hidden', () => {
    expect(component.hideCurrentPassword()).toBeTrue();
    expect(component.hideNewPassword()).toBeTrue();
    expect(component.hideConfirmPassword()).toBeTrue();
  });

  it('should start with isLoading false', () => {
    expect(component.isLoading()).toBeFalse();
  });

  it('should be valid when all fields are correctly filled', () => {
    component.form.setValue({
      currentPassword: 'OldPass1',
      newPassword: 'NewPass1x',
      confirmPassword: 'NewPass1x'
    });
    expect(component.form.valid).toBeTrue();
  });

  it('should clear passwordsMismatch error when passwords match', () => {
    component.form.setValue({ currentPassword: 'old', newPassword: 'NewPass1', confirmPassword: 'NewPass1' });
    component.confirmPasswordControl.updateValueAndValidity();
    expect(component.confirmPasswordControl.hasError('passwordsMismatch')).toBeFalse();
  });

  it('toggleCurrentPassword() should flip signal', () => {
    component.toggleCurrentPassword();
    expect(component.hideCurrentPassword()).toBeFalse();
    component.toggleCurrentPassword();
    expect(component.hideCurrentPassword()).toBeTrue();
  });

  it('toggleNewPassword() should flip signal', () => {
    component.toggleNewPassword();
    expect(component.hideNewPassword()).toBeFalse();
  });

  it('toggleConfirmPassword() should flip signal', () => {
    component.toggleConfirmPassword();
    expect(component.hideConfirmPassword()).toBeFalse();
  });

  describe('onSubmit()', () => {
    beforeEach(() => {
      authSpy.changePassword.and.returnValue(of(undefined));
      component.form.setValue({ currentPassword: 'OldPass1', newPassword: 'NewPass1', confirmPassword: 'NewPass1' });
    });

    it('should call changePassword with correct payload', () => {
      component.onSubmit();
      expect(authSpy.changePassword).toHaveBeenCalledWith({ currentPassword: 'OldPass1', newPassword: 'NewPass1' });
    });

    it('should open success snackbar on success', () => {
      component.onSubmit();
      expect(snackBarSpy.open).toHaveBeenCalledWith(
        jasmine.any(String), 'OK', jasmine.objectContaining({ panelClass: jasmine.arrayContaining(['snack-success']) })
      );
    });

    it('should clear auth data on success', () => {
      component.onSubmit();
      expect(authSpy.clearAuthData).toHaveBeenCalled();
    });

    it('should navigate to /login on success', () => {
      component.onSubmit();
      expect(routerSpy.navigate).toHaveBeenCalledWith(['/login']);
    });

    it('should set isLoading to false after success', () => {
      component.onSubmit();
      expect(component.isLoading()).toBeFalse();
    });
  });

  it('should navigate to /chat on back', () => {
    component.onBack();
    expect(routerSpy.navigate).toHaveBeenCalledWith(['/chat']);
  });
});
