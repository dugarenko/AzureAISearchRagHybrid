export interface PromptTemplate {
  id: number;
  name: string;
  description?: string;
  systemPrompt: string;
  contextTemplate: string;
  isDefault: boolean;
  isActive: boolean;
  createdAt: string;
  modifiedAt?: string;
}
