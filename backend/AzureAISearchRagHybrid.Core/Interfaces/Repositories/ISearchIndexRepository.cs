using AzureAISearchRagHybrid.Core.Entities;

namespace AzureAISearchRagHybrid.Core.Interfaces.Repositories;

/// <summary>
/// Repozytorium indeksów wyszukiwania (<see cref="SearchIndex"/>).
/// </summary>
public interface ISearchIndexRepository : IRepository
{
	/// <summary>Zwraca wszystkie indeksy wyszukiwania.</summary>
	Task<IReadOnlyList<SearchIndex>> GetAllAsync(CancellationToken cancellationToken = default);
	/// <summary>Zwraca wszystkie aktywne indeksy wyszukiwania.</summary>
	Task<IReadOnlyList<SearchIndex>> GetAllActiveAsync(CancellationToken cancellationToken = default);
	/// <summary>Zwraca indeks po identyfikatorze lub null.</summary>
	Task<SearchIndex?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

	/// <summary>Sprawdza, czy istnieje indeks o podanej nazwie.</summary>
	Task<bool> NameExistsAsync(string name, CancellationToken cancellationToken = default);
	/// <summary>Sprawdza, czy istnieje indeks o podanej nazwie z wykluczeniem podanego id.</summary>
	Task<bool> NameExistsAsync(string name, int excludeId, CancellationToken cancellationToken = default);
	/// <summary>Sprawdza, czy indeks o podanym id istnieje.</summary>
	Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);

	/// <summary>Zwraca true jeśli jakiś RagSetting odwołuje się do tego indeksu.</summary>
	Task<bool> IsUsedByRagSettingsAsync(int id, CancellationToken cancellationToken = default);

	/// <summary>Dodaje nowy indeks wyszukiwania.</summary>
	Task<SearchIndex> AddAsync(SearchIndex searchIndex, CancellationToken cancellationToken = default);
	/// <summary>Aktualizuje indeks wyszukiwania.</summary>
	Task UpdateAsync(SearchIndex searchIndex, CancellationToken cancellationToken = default);
	/// <summary>Usuwa indeks wyszukiwania.</summary>
	Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
