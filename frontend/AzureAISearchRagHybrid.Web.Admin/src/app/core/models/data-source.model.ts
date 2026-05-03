export interface DataSource {
  id: number;
  name: string;
  description?: string;
  dataSourceTypeId: number;
  dataSourceTypeName: string;
  dataSourceTypeDisplayName: string;
  isActive: boolean;
  createdAt: string;
  modifiedAt?: string;
  documentCount?: number;
  configuration?: string;
}

export interface DataSourcePagedResult {
  items: DataSource[];
  totalCount: number;
  page: number;
  pageSize: number;
}

export interface CreateDataSourceRequest {
  name: string;
  description?: string;
  dataSourceTypeId: number;
  isActive?: boolean;
  configuration?: string;
}
