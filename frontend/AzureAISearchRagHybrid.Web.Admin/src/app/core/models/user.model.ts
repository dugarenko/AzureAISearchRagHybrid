export interface UserSummary {
  id: number;
  email: string;
  firstName: string;
  lastName: string;
  isActive: boolean;
  isBlocked: boolean;
  createdAt: string;
  roles: string[];
}

export type UserStatus = 'active' | 'blocked' | 'inactive';

export function getUserStatus(user: UserSummary): UserStatus {
  if (user.isBlocked) return 'blocked';
  if (!user.isActive) return 'inactive';
  return 'active';
}

export const USER_STATUS_CSS: Record<UserStatus, string> = {
  active: 'chip-active',
  blocked: 'status-rejected',
  inactive: 'chip-inactive'
};
