using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace AzureAISearchRagHybrid.Infrastructure.Repositories;

/// <summary>
/// Repozytorium typów źródeł danych, zapewniające dostęp do słownikowej listy
/// dostępnych typów źródeł (np. Manual, SharePoint, Blob).
/// </summary>
internal sealed class DataSourceTypeRepository : BaseRepository, IDataSourceTypeRepository
{
	/// <summary>
	/// Inicjalizuje nową instancję <see cref="DataSourceTypeRepository"/>.
	/// </summary>
	public DataSourceTypeRepository(AppDbContext context, IStringLocalizer<ErrorMessages> errLocalizer) : base(context, errLocalizer) { }

	/// <summary>Zwraca wszystkie aktywne typy źródeł danych posortowane według kolejności wyświetlania.</summary>
	public async Task<IReadOnlyList<DataSourceType>> GetAllActiveAsync(CancellationToken cancellationToken = default)
		=> await _context.DataSourceTypes
			.Where(t => t.IsActive)
			.OrderBy(t => t.SortOrder)
			.ToListAsync(cancellationToken);

	/// <summary>Zwraca typ źródła danych o podanym identyfikatorze lub <c>null</c> gdy nie istnieje.</summary>
	public async Task<DataSourceType?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
		=> await _context.DataSourceTypes.FindAsync([id], cancellationToken);
}
