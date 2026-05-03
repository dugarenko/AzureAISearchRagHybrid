export interface DataSourceType {
  id: number;
  name: string;
  displayName: string;
  description?: string;
  isActive: boolean;
  sortOrder: number;
}
