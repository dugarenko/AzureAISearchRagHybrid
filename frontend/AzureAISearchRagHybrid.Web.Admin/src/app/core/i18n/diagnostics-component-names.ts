import { AdminTranslationKey } from './admin-translations';

const DIAGNOSTICS_COMPONENT_NAME_KEYS: Readonly<Record<string, AdminTranslationKey>> = {
  AzureAISearch: 'diagnostics.component.azureAiSearch',
  AzureOpenAI: 'diagnostics.component.azureOpenAi'
};

export function resolveDiagnosticsComponentNameKey(componentName: string): AdminTranslationKey | null {
  return DIAGNOSTICS_COMPONENT_NAME_KEYS[componentName] ?? null;
}
