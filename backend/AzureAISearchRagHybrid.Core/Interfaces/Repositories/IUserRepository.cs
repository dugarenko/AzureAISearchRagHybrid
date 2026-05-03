using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;

namespace AzureAISearchRagHybrid.Core.Interfaces.Repositories;

/// <summary>
/// Repozytorium agregatu <see cref="User"/>.
/// </summary>
public interface IUserRepository : IRepository
{
	/// <summary>Zwraca użytkownika po identyfikatorze lub null jeśli nie istnieje.</summary>
	Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

	/// <summary>Zwraca użytkownika po adresie e-mail lub null jeśli nie istnieje.</summary>
	Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);

	/// <summary>
	/// Zwraca użytkownika z eagerly załadowanymi rolami.
	/// </summary>
	Task<User?> GetWithRolesAsync(int id, CancellationToken cancellationToken = default);

	/// <summary>
	/// Zwraca użytkownika z eagerly załadowanymi ustawieniami.
	/// </summary>
	Task<User?> GetWithSettingsAsync(int id, CancellationToken cancellationToken = default);

	/// <summary>Zwraca stronicowaną listę użytkowników.</summary>
	Task<PagedResult<User>> GetAllAsync(
		int page,
		int pageSize,
		bool includeInactive = false,
		CancellationToken cancellationToken = default);

	/// <summary>Dodaje nowego użytkownika.</summary>
	Task<User> AddAsync(User user, CancellationToken cancellationToken = default);
	/// <summary>Aktualizuje dane użytkownika.</summary>
	Task UpdateAsync(User user, CancellationToken cancellationToken = default);

	/// <summary>
	/// Miękko usuwa użytkownika (ustawia IsDeleted = true i IsActive = false).
	/// </summary>
	Task DeleteAsync(int id, CancellationToken cancellationToken = default);

	/// <summary>
	/// Blokuje lub odblokowuje użytkownika poprzez flagę IsBlocked.
	/// </summary>
	Task SetBlockedAsync(int id, bool isBlocked, string modifiedBy, DateTime modifiedAt, CancellationToken cancellationToken = default);

	/// <summary>Sprawdza, czy podany adres e-mail jest już zajęty.</summary>
	Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default);

	/// <summary>Sprawdza, czy użytkownik o podanym id istnieje.</summary>
	Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);

	/// <summary>
	/// Zwraca użytkownika pasującego do podanego tokenu aktywacyjnego, niezależnie od statusu IsActive.
	/// </summary>
	Task<User?> GetByActivationTokenAsync(string token, CancellationToken cancellationToken = default);

	/// <summary>
	/// Returns all role names assigned to the user.
	/// </summary>
	Task<IReadOnlyList<string>> GetRoleNamesAsync(int userId, CancellationToken cancellationToken = default);
}
