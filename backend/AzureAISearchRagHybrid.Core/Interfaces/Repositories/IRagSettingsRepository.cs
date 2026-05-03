using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;

namespace AzureAISearchRagHybrid.Core.Interfaces.Repositories;

/// <summary>
/// Repozytorium ustawień RAG (<see cref="RagSetting"/>).
/// </summary>
public interface IRagSettingsRepository : IRepository
{
	/// <summary>Zwraca ustawienie RAG po identyfikatorze lub null.</summary>
	Task<RagSetting?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

	/// <summary>Zwraca ustawienie RAG po nazwie lub null.</summary>
	Task<RagSetting?> GetByNameAsync(string name, CancellationToken cancellationToken = default);

	/// <summary>
	/// Zwraca aktualnie aktywne domyślne ustawienia RAG.
	/// </summary>
	Task<RagSetting?> GetDefaultAsync(CancellationToken cancellationToken = default);

	/// <summary>Zwraca stronicowaną listę ustawień RAG.</summary>
	Task<PagedResult<RagSetting>> GetAllAsync(
		int page,
		int pageSize,
		CancellationToken cancellationToken = default);

	/// <summary>Zwraca listę wszystkich aktywnych ustawień RAG.</summary>
	Task<IReadOnlyList<RagSetting>> GetAllActiveAsync(CancellationToken cancellationToken = default);

	/// <summary>Dodaje nowe ustawienie RAG.</summary>
	Task<RagSetting> AddAsync(RagSetting settings, CancellationToken cancellationToken = default);
	/// <summary>Aktualizuje ustawienie RAG.</summary>
	Task UpdateAsync(RagSetting settings, CancellationToken cancellationToken = default);
	/// <summary>Usuwa ustawienie RAG.</summary>
	Task DeleteAsync(int id, CancellationToken cancellationToken = default);

	/// <summary>Sprawdza, czy istnieje ustawienie RAG o podanej nazwie.</summary>
	Task<bool> NameExistsAsync(string name, CancellationToken cancellationToken = default);

	/// <summary>Sprawdza, czy ustawienie RAG o podanym id istnieje.</summary>
	Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);

	/// <summary>
	/// Ustawia podane ustawienia jako domyślne, czyszcząc flagę ze wszystkich pozostałych.
	/// </summary>
	Task SetDefaultAsync(int settingsId, CancellationToken cancellationToken = default);
}
