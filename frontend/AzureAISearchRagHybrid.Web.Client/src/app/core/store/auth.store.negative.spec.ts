import { authStore } from './auth.store';

describe('authStore - negative', () => {
  const payload = {
    accessToken: 'access-token-123',
    refreshToken: 'refresh-token-456',
    userId: 42,
    email: 'user@test.com',
    roles: ['User', 'Admin']
  };

  beforeEach(() => {
    localStorage.clear();
    authStore.clearAuthentication();
  });

  afterEach(() => {
    localStorage.clear();
    authStore.clearAuthentication();
  });

  describe('initial state', () => {
    it('should be unauthenticated when localStorage is empty', () => {
      expect(authStore.isAuthenticated()).toBeFalse();
    });

    it('should have null accessToken initially', () => {
      expect(authStore.accessToken()).toBeNull();
    });

    it('should have null userId initially', () => {
      expect(authStore.userId()).toBeNull();
    });

    it('should have null email initially', () => {
      expect(authStore.email()).toBeNull();
    });

    it('should have empty roles array initially', () => {
      expect(authStore.roles()).toEqual([]);
    });
  });

  describe('clearAuthentication()', () => {
    beforeEach(() => {
      authStore.setAuthenticated(payload);
      authStore.clearAuthentication();
    });

    it('should set isAuthenticated to false', () => {
      expect(authStore.isAuthenticated()).toBeFalse();
    });

    it('should clear accessToken signal', () => {
      expect(authStore.accessToken()).toBeNull();
    });

    it('should clear userId signal', () => {
      expect(authStore.userId()).toBeNull();
    });

    it('should clear email signal', () => {
      expect(authStore.email()).toBeNull();
    });

    it('should clear roles signal', () => {
      expect(authStore.roles()).toEqual([]);
    });

    it('should remove all keys from localStorage', () => {
      expect(localStorage.getItem('rag_access_token')).toBeNull();
      expect(localStorage.getItem('rag_refresh_token')).toBeNull();
      expect(localStorage.getItem('rag_user_id')).toBeNull();
      expect(localStorage.getItem('rag_email')).toBeNull();
      expect(localStorage.getItem('rag_roles')).toBeNull();
    });
  });

  describe('getStoredRefreshToken()', () => {
    it('should return null when not authenticated', () => {
      expect(authStore.getStoredRefreshToken()).toBeNull();
    });
  });

  describe('hasRole()', () => {
    beforeEach(() => authStore.setAuthenticated(payload));

    it('should return false for a role the user does not have', () => {
      expect(authStore.hasRole('SuperAdmin')).toBeFalse();
    });

    it('should return false when not authenticated', () => {
      authStore.clearAuthentication();
      expect(authStore.hasRole('User')).toBeFalse();
    });
  });
});
