using AzureAISearchRagHybrid.Core.Entities;

namespace AzureAISearchRagHybrid.Core.Interfaces.Repositories;

/// <summary>
/// Repozytorium typów źródeł danych (<see cref="DataSourceType"/>).
/// </summary>
public interface IDataSourceTypeRepository
{
	/// <summary>Zwraca wszystkie aktywne typy źródeł danych.</summary>
	Task<IReadOnlyList<DataSourceType>> GetAllActiveAsync(CancellationToken cancellationToken = default);
	/// <summary>Zwraca typ źródła danych po identyfikatorze lub null.</summary>
	Task<DataSourceType?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
}
