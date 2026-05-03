using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;

namespace AzureAISearchRagHybrid.Core.Interfaces.Repositories;

/// <summary>
/// Repozytorium konwersacji (<see cref="Conversation"/>).
/// </summary>
public interface IConversationRepository : IRepository
{
	/// <summary>Zwraca konwersację po identyfikatorze lub null.</summary>
	Task<Conversation?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

	/// <summary>
	/// Zwraca konwersację z eagerly załadowanymi wiadomościami.
	/// </summary>
	Task<Conversation?> GetWithMessagesAsync(int conversationId, CancellationToken cancellationToken = default);

	/// <summary>
	/// Zwraca stronicowaną listę konwersacji użytkownika (od najnowszej).
	/// </summary>
	Task<PagedResult<Conversation>> GetByUserIdAsync(
		int userId,
		int page,
		int pageSize,
		CancellationToken cancellationToken = default);

	/// <summary>Zwraca listę wszystkich konwersacji.</summary>
	Task<IReadOnlyList<Conversation>> GetAllAsync(CancellationToken cancellationToken = default);

	/// <summary>Dodaje nową konwersację.</summary>
	Task<Conversation> AddAsync(Conversation conversation, CancellationToken cancellationToken = default);
	/// <summary>Aktualizuje konwersację.</summary>
	Task UpdateAsync(Conversation conversation, CancellationToken cancellationToken = default);

	/// <summary>
	/// Miękko usuwa konwersację (ustawia IsDeleted = true).
	/// </summary>
	Task DeleteAsync(int id, CancellationToken cancellationToken = default);

	/// <summary>
	/// Zwraca łączną liczbę konwersacji użytkownika (z wykluczeniem usuniętych).
	/// </summary>
	Task<int> CountByUserIdAsync(int userId, CancellationToken cancellationToken = default);

	/// <summary>Sprawdza, czy konwersacja o podanym id istnieje.</summary>
	Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);
}
