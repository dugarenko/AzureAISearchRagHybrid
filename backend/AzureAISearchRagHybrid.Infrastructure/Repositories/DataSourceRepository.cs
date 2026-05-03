using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace AzureAISearchRagHybrid.Infrastructure.Repositories;

/// <summary>
/// Repozytorium źródeł danych, zapewniające operacje CRUD oraz wyszukiwanie
/// według nazwy, typu i stanu aktywności.
/// </summary>
internal sealed class DataSourceRepository : BaseRepository, IDataSourceRepository
{
	/// <summary>
	/// Inicjalizuje nową instancję <see cref="DataSourceRepository"/>.
	/// </summary>
	public DataSourceRepository(AppDbContext context, IStringLocalizer<ErrorMessages> errLocalizer) : base(context, errLocalizer) { }

	/// <summary>Zwraca źródło danych o podanym identyfikatorze wraz z typem lub <c>null</c> gdy nie istnieje.</summary>
	public async Task<DataSource?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
		=> await _context.DataSources
			.Include(d => d.DataSourceType)
			.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

	/// <summary>Zwraca źródło danych o podanej nazwie wraz z typem lub <c>null</c> gdy nie istnieje.</summary>
	public async Task<DataSource?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
		=> await _context.DataSources
			.Include(d => d.DataSourceType)
			.FirstOrDefaultAsync(x => x.Name == name, cancellationToken);

	/// <summary>Zwraca stronnicowaną listę źródeł danych, opcjonalnie włączając nieaktywne.</summary>
	public async Task<PagedResult<DataSource>> GetAllAsync(
		int page,
		int pageSize,
		bool includeInactive = false,
		CancellationToken cancellationToken = default)
	{
		var query = _context.DataSources
			.Include(d => d.DataSourceType)
			.AsQueryable();

		if (!includeInactive)
			query = query.Where(x => x.IsActive && !x.IsDeleted);

		var totalCount = await query.CountAsync(cancellationToken);

		var items = await query
			.OrderBy(x => x.Name)
			.Skip((page - 1) * pageSize)
			.Take(pageSize)
			.ToListAsync(cancellationToken);

		return new PagedResult<DataSource>(items, totalCount, page, pageSize);
	}

	/// <summary>Dodaje nowe źródło danych do kontekstu bazy danych (bez zapisu — wymagane SaveChanges).</summary>
	public async Task<DataSource> AddAsync(DataSource dataSource, CancellationToken cancellationToken = default)
	{
		await _context.DataSources.AddAsync(dataSource, cancellationToken);
		return dataSource;
	}

	/// <summary>Aktualizuje źródło danych w kontekstu bazy danych (bez zapisu — wymagane SaveChanges).</summary>
	public Task UpdateAsync(DataSource dataSource, CancellationToken cancellationToken = default)
	{
		_context.DataSources.Update(dataSource);
		return Task.CompletedTask;
	}

	/// <summary>Oznacza źródło danych jako usunięte i dezaktywuje je (miękkie usuwanie).</summary>
	public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
	{
		var dataSource = await _context.DataSources
			.IgnoreQueryFilters()
			.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

		if (dataSource is not null)
		{
			dataSource.IsDeleted = true;
			dataSource.IsActive = false;
			_context.DataSources.Update(dataSource);
		}
	}

	/// <summary>Zwraca aktywne źródła danych o podanej nazwie typu.</summary>
	public async Task<IReadOnlyList<DataSource>> GetByTypeNameAsync(string typeName, CancellationToken cancellationToken = default)
		=> await _context.DataSources
			.Include(d => d.DataSourceType)
			.Where(x => !x.IsDeleted && x.DataSourceType.Name == typeName)
			.ToListAsync(cancellationToken);

	/// <summary>Sprawdza, czy źródło danych o podanej nazwie już istnieje (wśród nieusuniętych).</summary>
	public async Task<bool> NameExistsAsync(string name, CancellationToken cancellationToken = default)
		=> await _context.DataSources.AnyAsync(x => x.Name == name && !x.IsDeleted, cancellationToken);

	/// <summary>Sprawdza, czy źródło danych o podanym identyfikatorze istnieje w bazie danych.</summary>
	public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
		=> await _context.DataSources.AnyAsync(x => x.Id == id, cancellationToken);

	/// <summary>Zwraca liczbę dokumentów powiązanych z podanym źródłem danych.</summary>
	public async Task<int> GetDocumentCountAsync(int dataSourceId, CancellationToken cancellationToken = default)
		=> await _context.SourceDocuments
			.Where(x => x.DataSourceId == dataSourceId)
			.CountAsync(cancellationToken);
}
