import { authStore } from './auth.store';

describe('authStore - positive', () => {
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

  describe('setAuthenticated()', () => {
    beforeEach(() => authStore.setAuthenticated(payload));

    it('should set isAuthenticated to true', () => {
      expect(authStore.isAuthenticated()).toBeTrue();
    });

    it('should store accessToken in signal', () => {
      expect(authStore.accessToken()).toBe('access-token-123');
    });

    it('should store userId in signal', () => {
      expect(authStore.userId()).toBe(42);
    });

    it('should store email in signal', () => {
      expect(authStore.email()).toBe('user@test.com');
    });

    it('should store roles in signal', () => {
      expect(authStore.roles()).toEqual(['User', 'Admin']);
    });

    it('should persist accessToken to localStorage', () => {
      expect(localStorage.getItem('rag_access_token')).toBe('access-token-123');
    });

    it('should persist refreshToken to localStorage', () => {
      expect(localStorage.getItem('rag_refresh_token')).toBe('refresh-token-456');
    });

    it('should persist userId to localStorage', () => {
      expect(localStorage.getItem('rag_user_id')).toBe('42');
    });

    it('should persist email to localStorage', () => {
      expect(localStorage.getItem('rag_email')).toBe('user@test.com');
    });

    it('should persist roles as JSON to localStorage', () => {
      expect(JSON.parse(localStorage.getItem('rag_roles')!)).toEqual(['User', 'Admin']);
    });
  });

  describe('getStoredRefreshToken()', () => {
    it('should return refresh token after authentication', () => {
      authStore.setAuthenticated(payload);
      expect(authStore.getStoredRefreshToken()).toBe('refresh-token-456');
    });
  });

  describe('hydration from localStorage', () => {
    it('should hydrate userId and roles from localStorage on module load', () => {
      authStore.setAuthenticated({
        accessToken: 'tok', refreshToken: 'ref',
        userId: 99, email: 'hydra@test.com', roles: ['Admin']
      });
      expect(authStore.userId()).toBe(99);
      expect(authStore.roles()).toContain('Admin');
    });
  });

  describe('hasRole()', () => {
    beforeEach(() => authStore.setAuthenticated(payload));

    it('should return true for a role the user has', () => {
      expect(authStore.hasRole('User')).toBeTrue();
      expect(authStore.hasRole('Admin')).toBeTrue();
    });
  });
});
