using AzureAISearchRagHybrid.Core.Entities;

namespace AzureAISearchRagHybrid.Core.Interfaces.Repositories;

/// <summary>
/// Repozytorium refresh tokenów używanych przy rotacji tokenów JWT.
/// </summary>
public interface IRefreshTokenRepository : IRepository
{
	/// <summary>Zwraca refresh token po jego wartości lub null gdy nie istnieje.</summary>
	Task<RefreshToken?> GetByTokenAsync(string token, CancellationToken cancellationToken = default);

	/// <summary>Dodaje nowy refresh token.</summary>
	Task AddAsync(RefreshToken token, CancellationToken cancellationToken = default);

	/// <summary>
	/// Oznacza token jako unieważniony i opcjonalnie zapisuje token który go zastąpił.
	/// </summary>
	Task RevokeAsync(string token, string? replacedByToken, CancellationToken cancellationToken = default);

	/// <summary>
	/// Unieważnia wszystkie refresh tokeny należące do danej rodziny (FamilyId).
	/// Używane przy wykryciu kradzieży tokenu.
	/// </summary>
	Task RevokeAllByFamilyAsync(Guid familyId, CancellationToken cancellationToken = default);

	/// <summary>
	/// Unieważnia wszystkie aktywne refresh tokeny użytkownika (wszystkie rodziny).
	/// Używane przy zmianie hasła lub ręcznym wymuszeniu re-loginu.
	/// </summary>
	Task RevokeAllByUserAsync(int userId, CancellationToken cancellationToken = default);
}
