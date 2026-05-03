export interface DocumentUpload {
  id: number;
  fileName: string;
  fileSizeBytes: number;
  contentType: string;
  statusCode: number;
  status: string;
  rejectionReason: string | null;
  sourceDocumentId: number | null;
  createdAt: string;
  reviewedAt: string | null;
}

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
}

export interface UploadDocumentRequest {
  fileName: string;
  fileSizeBytes: number;
  contentType: string;
  content: string;
}

export const DOCUMENT_STATUS_LABELS: Record<string, string> = {
  AwaitingReview: 'Czeka na weryfikację',
  Approved: 'Zatwierdzone',
  Rejected: 'Odrzucone',
  Indexing: 'Indeksowanie',
  Indexed: 'Zaindeksowane',
  IndexFailed: 'Błąd indeksowania'
};

export const DOCUMENT_STATUS_COLORS: Record<string, 'primary' | 'accent' | 'warn'> = {
  AwaitingReview: 'accent',
  Approved: 'primary',
  Rejected: 'warn',
  Indexing: 'primary',
  Indexed: 'primary',
  IndexFailed: 'warn'
};
