import { AdminTranslationKey } from '../i18n/admin-translations';

export interface ImportJobItem {
  id: number;
  externalId: string;
  title?: string;
  status: ImportJobItemStatus;
  errorMessage?: string;
  processingTimeMs?: number;
  sourceDocumentId?: number;
  createdAt: string;
}

export enum ImportJobItemStatus {
  Pending    = 'Pending',
  Processing = 'Processing',
  Completed  = 'Completed',
  Failed     = 'Failed',
  Skipped    = 'Skipped'
}

export const IMPORT_JOB_ITEM_STATUS_CSS: Record<ImportJobItemStatus, string> = {
  [ImportJobItemStatus.Pending]:    'status-pending',
  [ImportJobItemStatus.Processing]: 'status-running',
  [ImportJobItemStatus.Completed]:  'status-completed',
  [ImportJobItemStatus.Failed]:     'status-failed',
  [ImportJobItemStatus.Skipped]:    'status-partial'
};

export interface ImportJob {
  id: number;
  dataSourceId: number;
  dataSourceName: string;
  status: ImportJobStatus;
  totalItems: number;
  processedItems: number;
  failedItems: number;
  skippedItems: number;
  progressPercent: number;
  startedAt?: string;
  completedAt?: string;
  errorMessage?: string;
  isCompleted: boolean;
  createdAt: string;
  items: ImportJobItem[];
}

export enum ImportJobStatus {
  Pending = 'Pending',
  Running = 'Running',
  Completed = 'Completed',
  Failed = 'Failed',
  PartiallyCompleted = 'PartiallyCompleted',
  Cancelled = 'Cancelled'
}

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

export const IMPORT_JOB_STATUS_LABEL_KEYS: Record<ImportJobStatus, AdminTranslationKey> = {
  [ImportJobStatus.Pending]: 'importStatus.pending',
  [ImportJobStatus.Running]: 'importStatus.running',
  [ImportJobStatus.Completed]: 'importStatus.completed',
  [ImportJobStatus.Failed]: 'importStatus.failed',
  [ImportJobStatus.PartiallyCompleted]: 'importStatus.partial',
  [ImportJobStatus.Cancelled]: 'importStatus.cancelled'
};

export const IMPORT_JOB_STATUS_CSS: Record<ImportJobStatus, string> = {
  [ImportJobStatus.Pending]: 'status-pending',
  [ImportJobStatus.Running]: 'status-running',
  [ImportJobStatus.Completed]: 'status-completed',
  [ImportJobStatus.Failed]: 'status-failed',
  [ImportJobStatus.PartiallyCompleted]: 'status-partial',
  [ImportJobStatus.Cancelled]: 'status-cancelled'
};
