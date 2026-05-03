import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { AdminI18nService } from '../i18n/admin-i18n.service';

export const localeInterceptor: HttpInterceptorFn = (req, next) => {
  const i18n = inject(AdminI18nService);
  const localized = req.clone({
    setHeaders: { 'Accept-Language': i18n.currentLocale() }
  });
  return next(localized);
};
