import { TestBed } from '@angular/core/testing';
import { provideRouter, UrlTree } from '@angular/router';
import { adminGuard } from './admin.guard';
import { AdminAuthService } from '../services/admin-auth.service';

describe('adminGuard - negative', () => {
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

  it('should redirect to /login when authenticated but not admin', () => {
    authServiceMock.isAuthenticated.and.returnValue(true);
    authServiceMock.isAdmin.and.returnValue(false);
    const result = runGuard() as UrlTree;
    expect(result instanceof UrlTree).toBeTrue();
    expect(result.toString()).toBe('/login');
  });

  it('should redirect to /login when not authenticated', () => {
    authServiceMock.isAuthenticated.and.returnValue(false);
    authServiceMock.isAdmin.and.returnValue(false);
    const result = runGuard() as UrlTree;
    expect(result instanceof UrlTree).toBeTrue();
    expect(result.toString()).toBe('/login');
  });

  it('should redirect to /login when not authenticated even if isAdmin returns true', () => {
    authServiceMock.isAuthenticated.and.returnValue(false);
    authServiceMock.isAdmin.and.returnValue(true);
    const result = runGuard() as UrlTree;
    expect(result instanceof UrlTree).toBeTrue();
  });
});
