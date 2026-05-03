using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;

namespace AzureAISearchRagHybrid.Core.Interfaces.Repositories;

/// <summary>
/// Repozytorium szablonów promptów (<see cref="PromptTemplate"/>).
/// </summary>
public interface IPromptTemplateRepository : IRepository
{
	/// <summary>Zwraca szablon promptu po identyfikatorze lub null.</summary>
	Task<PromptTemplate?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

	/// <summary>Zwraca szablon promptu po nazwie lub null.</summary>
	Task<PromptTemplate?> GetByNameAsync(string name, CancellationToken cancellationToken = default);

	/// <summary>
	/// Zwraca aktualnie aktywny domyślny szablon promptu.
	/// </summary>
	Task<PromptTemplate?> GetDefaultAsync(CancellationToken cancellationToken = default);

	/// <summary>Zwraca stronicowaną listę szablonów promptów.</summary>
	Task<PagedResult<PromptTemplate>> GetAllAsync(
		int page,
		int pageSize,
		bool includeInactive = false,
		CancellationToken cancellationToken = default);

	/// <summary>Zwraca wszystkie aktywne szablony promptów.</summary>
	Task<IReadOnlyList<PromptTemplate>> GetActiveAsync(CancellationToken cancellationToken = default);

	/// <summary>Dodaje nowy szablon promptu.</summary>
	Task<PromptTemplate> AddAsync(PromptTemplate template, CancellationToken cancellationToken = default);
	/// <summary>Aktualizuje szablon promptu.</summary>
	Task UpdateAsync(PromptTemplate template, CancellationToken cancellationToken = default);
	/// <summary>Usuwa szablon promptu.</summary>
	Task DeleteAsync(int id, CancellationToken cancellationToken = default);

	/// <summary>Sprawdza, czy istnieje szablon promptu o podanej nazwie.</summary>
	Task<bool> NameExistsAsync(string name, CancellationToken cancellationToken = default);

	/// <summary>Sprawdza, czy szablon promptu o podanym id istnieje.</summary>
	Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);

	/// <summary>
	/// Ustawia podany szablon jako domyślny, czyszcząc flagę ze wszystkich pozostałych.
	/// </summary>
	Task SetDefaultAsync(int templateId, CancellationToken cancellationToken = default);
}
