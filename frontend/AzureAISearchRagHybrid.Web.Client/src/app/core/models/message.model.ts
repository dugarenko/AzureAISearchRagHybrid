import { MessageSource } from './source.model';

export interface ConversationMessage {
  id: number;
  conversationId: number;
  role: MessageRole;
  content: string;
  tokensUsed?: number;
  processingTimeMs?: number;
  createdAt: string;
  sources?: MessageSource[];
}

export enum MessageRole {
  User = 'User',
  Assistant = 'Assistant',
  System = 'System'
}
