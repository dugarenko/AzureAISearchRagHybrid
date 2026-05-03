/** Lightweight item used in dropdowns (active models only, grouped by type). */
export interface AiModelItem {
  id: number;
  name: string;
}

export interface AiModelTypeGroup {
  id: number;
  typeName: string;
  models: AiModelItem[];
}

export interface AiModels {
  types: AiModelTypeGroup[];
}

/** Full detail model used in the admin CRUD management list. */
export interface AiModelDetail {
  id: number;
  name: string;
  isActive: boolean;
  sortOrder: number;
  typeId: number;
  typeName: string;
  createdAt: string;
}
