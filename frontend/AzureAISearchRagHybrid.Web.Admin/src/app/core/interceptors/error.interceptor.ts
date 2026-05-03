import { inject } from '@angular/core';
import { HttpInterceptorFn } from '@angular/common/http';
import { MatSnackBar } from '@angular/material/snack-bar';
import { catchError, throwError } from 'rxjs';
import { AdminI18nService } from '../i18n/admin-i18n.service';

export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const snackBar = inject(MatSnackBar);
  const i18n = inject(AdminI18nService);

  return next(req).pipe(
    catchError(error => {
      if (error.status === 500) {
        const message = error.error?.message || i18n.t('error.server');
        snackBar.open(message, i18n.t('common.close'), {
          duration: 5000,
          panelClass: ['snackbar-error']
        });
      } else if (error.status === 400) {
        const message = error.error?.message || i18n.t('error.badRequest');
        snackBar.open(message, i18n.t('common.close'), {
          duration: 4000,
          panelClass: ['snackbar-warn']
        });
      } else if (error.status === 404) {
        snackBar.open(i18n.t('error.notFound'), i18n.t('common.close'), {
          duration: 3000,
          panelClass: ['snackbar-warn']
        });
      } else if (error.status === 0) {
        snackBar.open(i18n.t('error.connection'), i18n.t('common.close'), {
          duration: 5000,
          panelClass: ['snackbar-error']
        });
      }

      return throwError(() => error);
    })
  );
};
