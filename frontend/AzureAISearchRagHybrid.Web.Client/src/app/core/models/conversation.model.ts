export interface Conversation {
  id: number;
  title: string;
  modelName?: string;
  createdAt: string;
  modifiedAt?: string;
  messageCount?: number;
}

export interface ConversationDetail extends Conversation {
  messages: import('./message.model').ConversationMessage[];
}

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}
