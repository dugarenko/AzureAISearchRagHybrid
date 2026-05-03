export interface SearchIndex {
  id: number;
  name: string;
  isActive: boolean;
  sortOrder: number;
  indexSchema: string;
  createdAt: string;
  modifiedAt?: string;
}
