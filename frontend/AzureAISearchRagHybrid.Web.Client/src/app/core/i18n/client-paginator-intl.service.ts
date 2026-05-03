import { Injectable, effect, inject } from '@angular/core';
import { MatPaginatorIntl } from '@angular/material/paginator';
import { ClientI18nService } from './client-i18n.service';

@Injectable()
export class ClientPaginatorIntl extends MatPaginatorIntl {
  private readonly i18n = inject(ClientI18nService);

  constructor() {
    super();
    effect(() => {
      this.i18n.currentLocale();
      this.updateLabels();
    });
  }

  override getRangeLabel = (page: number, pageSize: number, length: number): string => {
    if (length === 0) {
      return this.i18n.t('paginator.rangeEmpty');
    }
    const start = page * pageSize + 1;
    const end = Math.min((page + 1) * pageSize, length);
    return this.i18n.t('paginator.rangeLabel', { start, end, total: length });
  };

  private updateLabels(): void {
    this.itemsPerPageLabel = this.i18n.t('paginator.itemsPerPage');
    this.nextPageLabel     = this.i18n.t('paginator.nextPage');
    this.previousPageLabel = this.i18n.t('paginator.previousPage');
    this.firstPageLabel    = this.i18n.t('paginator.firstPage');
    this.lastPageLabel     = this.i18n.t('paginator.lastPage');
    this.changes.next();
  }
}
