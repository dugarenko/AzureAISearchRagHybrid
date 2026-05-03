import { TestBed, ComponentFixture } from '@angular/core/testing';
import { signal } from '@angular/core';
import { of, throwError } from 'rxjs';
import { ActivatedRoute } from '@angular/router';
import { provideRouter } from '@angular/router';
import { provideAnimationsAsync } from '@angular/platform-browser/animations/async';
import { ActivateComponent } from './activate.component';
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

const createActivatedRouteMock = (token: string | null) => ({
  snapshot: {
    queryParamMap: {
      get: (key: string) => key === 'token' ? token : null
    }
  }
});

describe('ActivateComponent - negative', () => {
  let component: ActivateComponent;
  let fixture: ComponentFixture<ActivateComponent>;
  let authServiceSpy: jasmine.SpyObj<AuthService>;

  const setupComponent = async (token: string | null) => {
    authServiceSpy = jasmine.createSpyObj('AuthService', ['activateAccount']);

    await TestBed.configureTestingModule({
      imports: [ActivateComponent],
      providers: [
        provideRouter([]),
        provideAnimationsAsync(),
        { provide: AuthService, useValue: authServiceSpy },
        { provide: ClientI18nService, useValue: i18nMock },
        { provide: ThemeService, useValue: themeMock },
        { provide: ActivatedRoute, useValue: createActivatedRouteMock(token) }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(ActivateComponent);
    component = fixture.componentInstance;
  };

  describe('when token is missing in query params', () => {
    beforeEach(async () => {
      await setupComponent(null);
      fixture.detectChanges();
    });

    it('should set state to "error"', () => {
      expect(component.state()).toBe('error');
    });

    it('should set errorMessage', () => {
      expect(component.errorMessage()).toBeTruthy();
    });

    it('should not call authService.activateAccount', () => {
      expect(authServiceSpy.activateAccount).not.toHaveBeenCalled();
    });
  });

  describe('when activation fails', () => {
    beforeEach(async () => {
      await setupComponent('expired-token');
      authServiceSpy.activateAccount.and.returnValue(
        throwError(() => new Error('Token expired'))
      );
      fixture.detectChanges();
    });

    it('should set state to "error"', () => {
      expect(component.state()).toBe('error');
    });

    it('should set errorMessage from error', () => {
      expect(component.errorMessage()).toBe('Token expired');
    });
  });
});
