import { TestBed } from '@angular/core/testing';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { HttpClient } from '@angular/common/http';
import { MatSnackBar } from '@angular/material/snack-bar';
import { provideAnimationsAsync } from '@angular/platform-browser/animations/async';
import { errorInterceptor } from './error.interceptor';
import { AdminI18nService } from '../i18n/admin-i18n.service';

describe('errorInterceptor (Admin) - negative', () => {
  let httpMock: HttpTestingController;
  let http: HttpClient;
  let snackBarSpy: jasmine.SpyObj<MatSnackBar>;

  const i18nMock = { t: (key: string) => key };

  beforeEach(() => {
    snackBarSpy = jasmine.createSpyObj('MatSnackBar', ['open']);

    TestBed.configureTestingModule({
      providers: [
        provideAnimationsAsync(),
        provideHttpClient(withInterceptors([errorInterceptor])),
        provideHttpClientTesting(),
        { provide: MatSnackBar,      useValue: snackBarSpy },
        { provide: AdminI18nService, useValue: i18nMock }
      ]
    });

    httpMock = TestBed.inject(HttpTestingController);
    http     = TestBed.inject(HttpClient);
  });

  afterEach(() => httpMock.verify());

  const triggerError = (status: number, body: any = { message: null }) => {
    http.get('/api/test').subscribe({ error: () => {} });
    httpMock.expectOne('/api/test').flush(body, { status, statusText: 'Error' });
  };

  describe('status 500', () => {
    it('should open snackbar', () => {
      triggerError(500);
      expect(snackBarSpy.open).toHaveBeenCalled();
    });

    it('should show error.server when error body has no message', () => {
      triggerError(500);
      expect(snackBarSpy.open).toHaveBeenCalledWith(
        'error.server', 'common.close', jasmine.objectContaining({ duration: 5000 })
      );
    });

    it('should show error.message when present in body', () => {
      triggerError(500, { message: 'Custom server error' });
      expect(snackBarSpy.open).toHaveBeenCalledWith(
        'Custom server error', 'common.close', jasmine.any(Object)
      );
    });
  });

  describe('status 400', () => {
    it('should open snackbar', () => {
      triggerError(400);
      expect(snackBarSpy.open).toHaveBeenCalled();
    });

    it('should show error.badRequest when no message in body', () => {
      triggerError(400);
      expect(snackBarSpy.open).toHaveBeenCalledWith(
        'error.badRequest', 'common.close', jasmine.any(Object)
      );
    });

    it('should show body message when present', () => {
      triggerError(400, { message: 'Validation failed' });
      expect(snackBarSpy.open).toHaveBeenCalledWith(
        'Validation failed', 'common.close', jasmine.any(Object)
      );
    });
  });

  describe('status 404', () => {
    it('should show error.notFound', () => {
      triggerError(404);
      expect(snackBarSpy.open).toHaveBeenCalledWith(
        'error.notFound', 'common.close', jasmine.any(Object)
      );
    });
  });

  describe('status 0', () => {
    it('should show error.connection', () => {
      triggerError(0);
      expect(snackBarSpy.open).toHaveBeenCalledWith(
        'error.connection', 'common.close', jasmine.any(Object)
      );
    });
  });

  describe('status 401', () => {
    it('should not open snackbar', () => {
      triggerError(401);
      expect(snackBarSpy.open).not.toHaveBeenCalled();
    });
  });

  describe('status 403', () => {
    it('should not open snackbar', () => {
      triggerError(403);
      expect(snackBarSpy.open).not.toHaveBeenCalled();
    });
  });

  describe('status 503', () => {
    it('should not open snackbar', () => {
      triggerError(503);
      expect(snackBarSpy.open).not.toHaveBeenCalled();
    });
  });

  it('should rethrow the error regardless of status', () => {
    let caughtStatus: number | undefined;
    http.get('/api/test').subscribe({ error: e => (caughtStatus = e.status) });
    httpMock.expectOne('/api/test').flush({}, { status: 500, statusText: 'Error' });
    expect(caughtStatus).toBe(500);
  });
});
