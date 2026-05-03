import { signal, computed } from '@angular/core';
import { AuthState } from '../models/auth.model';

const STORAGE_KEY_TOKEN = 'rag_access_token';
const STORAGE_KEY_REFRESH = 'rag_refresh_token';
const STORAGE_KEY_USER_ID = 'rag_user_id';
const STORAGE_KEY_EMAIL = 'rag_email';
const STORAGE_KEY_ROLES = 'rag_roles';

function loadInitialState(): AuthState {
  const token = localStorage.getItem(STORAGE_KEY_TOKEN);
  const userIdRaw = localStorage.getItem(STORAGE_KEY_USER_ID);
  const email = localStorage.getItem(STORAGE_KEY_EMAIL);
  const rolesRaw = localStorage.getItem(STORAGE_KEY_ROLES);

  return {
    isAuthenticated: !!token,
    accessToken: token,
    userId: userIdRaw ? parseInt(userIdRaw, 10) : null,
    email,
    roles: rolesRaw ? JSON.parse(rolesRaw) : []
  };
}

const _state = signal<AuthState>(loadInitialState());

export const authStore = {
  state: _state.asReadonly(),
  isAuthenticated: computed(() => _state().isAuthenticated),
  accessToken: computed(() => _state().accessToken),
  userId: computed(() => _state().userId),
  email: computed(() => _state().email),
  roles: computed(() => _state().roles),

  setAuthenticated(payload: {
    accessToken: string;
    refreshToken: string;
    userId: number;
    email: string;
    roles: string[];
  }): void {
    localStorage.setItem(STORAGE_KEY_TOKEN, payload.accessToken);
    localStorage.setItem(STORAGE_KEY_REFRESH, payload.refreshToken);
    localStorage.setItem(STORAGE_KEY_USER_ID, String(payload.userId));
    localStorage.setItem(STORAGE_KEY_EMAIL, payload.email);
    localStorage.setItem(STORAGE_KEY_ROLES, JSON.stringify(payload.roles));

    _state.set({
      isAuthenticated: true,
      accessToken: payload.accessToken,
      userId: payload.userId,
      email: payload.email,
      roles: payload.roles
    });
  },

  clearAuthentication(): void {
    localStorage.removeItem(STORAGE_KEY_TOKEN);
    localStorage.removeItem(STORAGE_KEY_REFRESH);
    localStorage.removeItem(STORAGE_KEY_USER_ID);
    localStorage.removeItem(STORAGE_KEY_EMAIL);
    localStorage.removeItem(STORAGE_KEY_ROLES);

    _state.set({
      isAuthenticated: false,
      accessToken: null,
      userId: null,
      email: null,
      roles: []
    });
  },

  getStoredRefreshToken(): string | null {
    return localStorage.getItem(STORAGE_KEY_REFRESH);
  },

  hasRole(role: string): boolean {
    return _state().roles.includes(role);
  }
};
