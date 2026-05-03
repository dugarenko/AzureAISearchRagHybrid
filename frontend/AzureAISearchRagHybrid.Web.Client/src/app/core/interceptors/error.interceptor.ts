import { HttpInterceptorFn, HttpErrorResponse } from '@angular/common/http';
import { inject } from '@angular/core';
import { MatSnackBar } from '@angular/material/snack-bar';
import { catchError, throwError } from 'rxjs';

export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const snackBar = inject(MatSnackBar);

  return next(req).pipe(
    catchError((error: HttpErrorResponse) => {
      if (error.status === 401) {
        return throwError(() => error);
      }

      let message = 'Wystąpił nieoczekiwany błąd';

      if (error.status === 0) {
        message = 'Brak połączenia z serwerem';
      } else if (error.status === 403) {
        message = 'Brak uprawnień do wykonania tej operacji';
      } else if (error.status === 404) {
        message = 'Nie znaleziono zasobu';
      } else if (error.status === 422) {
        message = 'Nieprawidłowe dane żądania';
      } else if (error.status >= 500) {
        message = 'Błąd serwera. Spróbuj ponownie później';
      } else if (error?.error?.message) {
        message = error.error.message;
      }

      snackBar.open(message, 'Zamknij', {
        duration: 5000,
        panelClass: ['error-snackbar'],
        horizontalPosition: 'end',
        verticalPosition: 'top'
      });

      return throwError(() => error);
    })
  );
};
