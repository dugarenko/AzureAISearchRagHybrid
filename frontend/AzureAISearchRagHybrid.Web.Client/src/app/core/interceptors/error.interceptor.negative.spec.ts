import { TestBed } from '@angular/core/testing';
import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { MatSnackBar } from '@angular/material/snack-bar';
import { errorInterceptor } from './error.interceptor';

describe('errorInterceptor - negative', () => {
  let httpMock: HttpTestingController;
  let httpClient: HttpClient;
  let snackBarSpy: jasmine.SpyObj<MatSnackBar>;

  beforeEach(() => {
    snackBarSpy = jasmine.createSpyObj('MatSnackBar', ['open']);

    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(withInterceptors([errorInterceptor])),
        provideHttpClientTesting(),
        { provide: MatSnackBar, useValue: snackBarSpy }
      ]
    });

    httpMock = TestBed.inject(HttpTestingController);
    httpClient = TestBed.inject(HttpClient);
  });

  afterEach(() => httpMock.verify());

  const triggerError = (status: number) => {
    httpClient.get('/api/test').subscribe({ error: () => {} });
    httpMock.expectOne('/api/test').flush({}, { status, statusText: 'Error' });
  };

  it('should NOT open snackBar on 401 (handled by authInterceptor)', () => {
    triggerError(401);
    expect(snackBarSpy.open).not.toHaveBeenCalled();
  });

  it('should show "Brak połączenia z serwerem" on status 0', () => {
    triggerError(0);
    expect(snackBarSpy.open).toHaveBeenCalledWith(
      'Brak połączenia z serwerem', 'Zamknij', jasmine.any(Object)
    );
  });

  it('should show "Brak uprawnień" message on status 403', () => {
    triggerError(403);
    expect(snackBarSpy.open).toHaveBeenCalledWith(
      'Brak uprawnień do wykonania tej operacji', 'Zamknij', jasmine.any(Object)
    );
  });

  it('should show "Nie znaleziono zasobu" on status 404', () => {
    triggerError(404);
    expect(snackBarSpy.open).toHaveBeenCalledWith(
      'Nie znaleziono zasobu', 'Zamknij', jasmine.any(Object)
    );
  });

  it('should show "Nieprawidłowe dane" message on status 422', () => {
    triggerError(422);
    expect(snackBarSpy.open).toHaveBeenCalledWith(
      'Nieprawidłowe dane żądania', 'Zamknij', jasmine.any(Object)
    );
  });

  it('should show "Błąd serwera" message on status 500', () => {
    triggerError(500);
    expect(snackBarSpy.open).toHaveBeenCalledWith(
      'Błąd serwera. Spróbuj ponownie później', 'Zamknij', jasmine.any(Object)
    );
  });

  it('should show "Błąd serwera" message on status 503', () => {
    triggerError(503);
    expect(snackBarSpy.open).toHaveBeenCalledWith(
      'Błąd serwera. Spróbuj ponownie później', 'Zamknij', jasmine.any(Object)
    );
  });

  it('should show generic message for unhandled status codes', () => {
    triggerError(418);
    expect(snackBarSpy.open).toHaveBeenCalledWith(
      'Wystąpił nieoczekiwany błąd', 'Zamknij', jasmine.any(Object)
    );
  });

  it('should open snackBar with 5000ms duration', () => {
    triggerError(404);
    expect(snackBarSpy.open).toHaveBeenCalledWith(
      jasmine.any(String), 'Zamknij',
      jasmine.objectContaining({ duration: 5000 })
    );
  });
});
