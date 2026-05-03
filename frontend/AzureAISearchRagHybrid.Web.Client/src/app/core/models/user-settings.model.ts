export interface UserSettings {
  defaultConversationTitle: string;
  maxMessages: number;
}

export const DEFAULT_USER_SETTINGS: UserSettings = {
  defaultConversationTitle: '',
  maxMessages: 50
};
