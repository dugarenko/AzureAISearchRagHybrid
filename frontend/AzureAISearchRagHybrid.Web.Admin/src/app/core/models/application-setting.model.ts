export type ApplicationSettingValueType = 'String' | 'Boolean' | 'Integer' | 'Select';

export interface ApplicationSetting {
  id: number;
  key: string;
  value: string;
  valueType: ApplicationSettingValueType;
  description: string | null;
  modifiedAt: string | null;
  modifiedBy: string | null;
}
