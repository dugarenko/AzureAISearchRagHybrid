import { AdminTranslationKey } from '../i18n/admin-translations';

export interface DocumentReviewSummary {
  id: number;
  fileName: string;
  fileSizeBytes: number;
  contentType: string;
  statusCode: number;
  status: string;
  uploadedByUserId: number;
  uploadedByEmail: string;
  createdAt: string;
}

export interface DocumentReviewDetail extends DocumentReviewSummary {
  rawContent: string;
  rejectionReason: string | null;
  reviewedByUserId: number | null;
  reviewedByEmail: string | null;
  reviewedAt: string | null;
  sourceDocumentId: number | null;
}

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
}

export interface RejectDocumentRequest {
  reason: string;
}

export const DOCUMENT_REVIEW_STATUS_LABEL_KEYS: Record<string, AdminTranslationKey> = {
  AwaitingReview: 'documentStatus.awaitingReview',
  Approved: 'documentStatus.approved',
  Rejected: 'documentStatus.rejected',
  Indexing: 'documentStatus.indexing',
  Indexed: 'documentStatus.indexed',
  IndexFailed: 'documentStatus.indexFailed'
};

export const DOCUMENT_REVIEW_STATUS_CSS: Record<string, string> = {
  AwaitingReview: 'status-pending',
  Approved: 'status-approved',
  Rejected: 'status-rejected',
  Indexing: 'status-indexing',
  Indexed: 'status-indexed',
  IndexFailed: 'status-failed'
};
