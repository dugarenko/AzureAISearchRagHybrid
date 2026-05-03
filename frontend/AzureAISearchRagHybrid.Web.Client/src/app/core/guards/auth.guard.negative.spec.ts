import { TestBed } from '@angular/core/testing';
import { Router, UrlTree } from '@angular/router';
import { authGuard } from './auth.guard';
import { AuthService } from '../services/auth.service';

describe('authGuard - negative', () => {
  let authServiceSpy: jasmine.SpyObj<AuthService>;
  let routerSpy: jasmine.SpyObj<Router>;

  beforeEach(() => {
    authServiceSpy = jasmine.createSpyObj('AuthService', ['isAuthenticated']);
    routerSpy = jasmine.createSpyObj('Router', ['createUrlTree', 'navigate']);
    routerSpy.createUrlTree.and.callFake((commands: any[]) => ({ commands }) as unknown as UrlTree);

    TestBed.configureTestingModule({
      providers: [
        { provide: AuthService, useValue: authServiceSpy },
        { provide: Router, useValue: routerSpy }
      ]
    });
  });

  const runGuard = () =>
    TestBed.runInInjectionContext(() => authGuard({} as any, {} as any));

  it('should redirect to /login when the user is not authenticated', () => {
    authServiceSpy.isAuthenticated.and.returnValue(false);
    runGuard();
    expect(routerSpy.createUrlTree).toHaveBeenCalledWith(['/login']);
  });

  it('should return a UrlTree (not true) when not authenticated', () => {
    authServiceSpy.isAuthenticated.and.returnValue(false);
    const result = runGuard();
    expect(result).not.toBeTrue();
  });
});
