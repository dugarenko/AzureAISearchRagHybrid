import { TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { adminGuard } from './admin.guard';
import { AdminAuthService } from '../services/admin-auth.service';

describe('adminGuard - positive', () => {
  let authServiceMock: { isAuthenticated: jasmine.Spy; isAdmin: jasmine.Spy };

  beforeEach(async () => {
    authServiceMock = {
      isAuthenticated: jasmine.createSpy('isAuthenticated'),
      isAdmin:         jasmine.createSpy('isAdmin')
    };

    await TestBed.configureTestingModule({
      providers: [
        provideRouter([]),
        { provide: AdminAuthService, useValue: authServiceMock }
      ]
    }).compileComponents();
  });

  const runGuard = () =>
    TestBed.runInInjectionContext(() => adminGuard({} as any, {} as any));

  it('should return true when authenticated AND is admin', () => {
    authServiceMock.isAuthenticated.and.returnValue(true);
    authServiceMock.isAdmin.and.returnValue(true);
    expect(runGuard()).toBeTrue();
  });

  it('should call isAuthenticated', () => {
    authServiceMock.isAuthenticated.and.returnValue(true);
    authServiceMock.isAdmin.and.returnValue(true);
    runGuard();
    expect(authServiceMock.isAuthenticated).toHaveBeenCalled();
  });

  it('should call isAdmin only when authenticated', () => {
    authServiceMock.isAuthenticated.and.returnValue(true);
    authServiceMock.isAdmin.and.returnValue(true);
    runGuard();
    expect(authServiceMock.isAdmin).toHaveBeenCalled();
  });
});
