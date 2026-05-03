using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;

namespace AzureAISearchRagHybrid.Core.Interfaces.Repositories;

/// <summary>
/// Repozytorium źródeł danych (<see cref="DataSource"/>).
/// </summary>
public interface IDataSourceRepository : IRepository
{
	/// <summary>Zwraca źródło danych po identyfikatorze lub null.</summary>
	Task<DataSource?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

	/// <summary>Zwraca źródło danych po nazwie lub null.</summary>
	Task<DataSource?> GetByNameAsync(string name, CancellationToken cancellationToken = default);

	/// <summary>Zwraca stronicowaną listę źródeł danych.</summary>
	Task<PagedResult<DataSource>> GetAllAsync(
		int page,
		int pageSize,
		bool includeInactive = false,
		CancellationToken cancellationToken = default);

	/// <summary>Dodaje nowe źródło danych.</summary>
	Task<DataSource> AddAsync(DataSource dataSource, CancellationToken cancellationToken = default);
	/// <summary>Aktualizuje źródło danych.</summary>
	Task UpdateAsync(DataSource dataSource, CancellationToken cancellationToken = default);

	/// <summary>Miękko usuwa źródło danych.</summary>
	Task DeleteAsync(int id, CancellationToken cancellationToken = default);

	/// <summary>Zwraca wszystkie nieusuniete źródła danych, których typ ma podaną nazwę (np. "Manual").</summary>
	Task<IReadOnlyList<DataSource>> GetByTypeNameAsync(string typeName, CancellationToken cancellationToken = default);

	/// <summary>Sprawdza, czy istnieje źródło danych o podanej nazwie.</summary>
	Task<bool> NameExistsAsync(string name, CancellationToken cancellationToken = default);
	/// <summary>Sprawdza, czy źródło danych o podanym id istnieje.</summary>
	Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);

	/// <summary>Zwraca łączną liczbę dokumentów źródłowych należących do tego źródła danych.</summary>
	Task<int> GetDocumentCountAsync(int dataSourceId, CancellationToken cancellationToken = default);
}
