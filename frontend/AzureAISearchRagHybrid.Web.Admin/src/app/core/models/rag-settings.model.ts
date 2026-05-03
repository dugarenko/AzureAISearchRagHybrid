export interface RagSettings {
  id: number;
  name: string;
  chunkSize: number;
  chunkOverlap: number;
  topK: number;
  temperature: number;
  maxTokens: number;
  embeddingModelId: number;
  embeddingModelName: string;
  chatModelId: number;
  chatModelName: string;
  searchIndexId: number;
  searchIndexName: string;
  isDefault: boolean;
  createdAt: string;
  modifiedAt?: string;
}
