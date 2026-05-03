import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { NoopAnimationsModule } from '@angular/platform-browser/animations';
import { MatSnackBar } from '@angular/material/snack-bar';
import { of } from 'rxjs';
import { ChangePasswordComponent } from './change-password.component';
import { AdminAuthService } from '../../../core/services/admin-auth.service';
import { AdminI18nService } from '../../../core/i18n/admin-i18n.service';

describe('ChangePasswordComponent (Admin) - positive', () => {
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

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should start with hidden passwords', () => {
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

  it('toggleCurrentPassword() should flip hideCurrentPassword', () => {
    component.toggleCurrentPassword();
    expect(component.hideCurrentPassword()).toBeFalse();
    component.toggleCurrentPassword();
    expect(component.hideCurrentPassword()).toBeTrue();
  });

  it('toggleNewPassword() should flip hideNewPassword', () => {
    component.toggleNewPassword();
    expect(component.hideNewPassword()).toBeFalse();
  });

  it('toggleConfirmPassword() should flip hideConfirmPassword', () => {
    component.toggleConfirmPassword();
    expect(component.hideConfirmPassword()).toBeFalse();
  });

  it('should call changePassword with correct payload', () => {
    authSpy.changePassword.and.returnValue(of(undefined));
    component.form.setValue({ currentPassword: 'OldPass1', newPassword: 'NewPass1', confirmPassword: 'NewPass1' });
    component.onSubmit();
    expect(authSpy.changePassword).toHaveBeenCalledWith({ currentPassword: 'OldPass1', newPassword: 'NewPass1' });
  });

  it('should open success snackbar on success', () => {
    authSpy.changePassword.and.returnValue(of(undefined));
    component.form.setValue({ currentPassword: 'OldPass1', newPassword: 'NewPass1', confirmPassword: 'NewPass1' });
    component.onSubmit();
    expect(snackBarSpy.open).toHaveBeenCalledWith(
      jasmine.any(String), jasmine.any(String), jasmine.objectContaining({ panelClass: jasmine.arrayContaining(['snackbar-success']) })
    );
  });

  it('should call logout after successful change', () => {
    authSpy.changePassword.and.returnValue(of(undefined));
    component.form.setValue({ currentPassword: 'OldPass1', newPassword: 'NewPass1', confirmPassword: 'NewPass1' });
    component.onSubmit();
    expect(authSpy.logout).toHaveBeenCalled();
  });

  it('should set isLoading to false after success', () => {
    authSpy.changePassword.and.returnValue(of(undefined));
    component.form.setValue({ currentPassword: 'OldPass1', newPassword: 'NewPass1', confirmPassword: 'NewPass1' });
    component.onSubmit();
    expect(component.isLoading()).toBeFalse();
  });

  it('should navigate to /dashboard on cancel', () => {
    component.onCancel();
    expect(routerSpy.navigate).toHaveBeenCalledWith(['/dashboard']);
  });
});
