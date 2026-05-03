using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Enums;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace AzureAISearchRagHybrid.Infrastructure.Repositories;

/// <summary>
/// Repozytorium dokumentów źródłowych, zapewniające operacje CRUD oraz wyszukiwanie
/// według różnych kryteriów (status, źródło danych, zewnętrzny identyfikator).
/// </summary>
internal sealed class SourceDocumentRepository : BaseRepository, ISourceDocumentRepository
{
	/// <summary>
	/// Inicjalizuje nową instancję <see cref="SourceDocumentRepository"/>.
	/// </summary>
	public SourceDocumentRepository(AppDbContext context, IStringLocalizer<ErrorMessages> errLocalizer)
		: base(context, errLocalizer)
	{ }

	/// <summary>Zwraca dokument źródłowy o podanym identyfikatorze lub <c>null</c> gdy nie istnieje.</summary>
	public async Task<SourceDocument?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
		=> await _context.SourceDocuments.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

	/// <summary>Zwraca dokument źródłowy na podstawie identyfikatora źródła i zewnętrznego ID lub <c>null</c>.</summary>
	public async Task<SourceDocument?> GetByExternalIdAsync(
		int dataSourceId,
		string externalId,
		CancellationToken cancellationToken = default)
		=> await _context.SourceDocuments.FirstOrDefaultAsync(
			x => x.DataSourceId == dataSourceId && x.ExternalId == externalId,
			cancellationToken);

	/// <summary>Zwraca stronnicowaną listę dokumentów, opcjonalnie włączając nieaktywne.</summary>
	public async Task<PagedResult<SourceDocument>> GetAllAsync(
		int page,
		int pageSize,
		bool includeInactive = false,
		CancellationToken cancellationToken = default)
	{
		var query = _context.SourceDocuments.AsQueryable();

		if (!includeInactive)
			query = query.Where(x => x.IsActive);

		var totalCount = await query.CountAsync(cancellationToken);

		var items = await query
			.OrderBy(x => x.Title)
			.Skip((page - 1) * pageSize)
			.Take(pageSize)
			.ToListAsync(cancellationToken);

		return new PagedResult<SourceDocument>(items, totalCount, page, pageSize);
	}

	/// <summary>Zwraca stronnicowaną listę dokumentów dla podanego źródła, opcjonalnie filtrując po statusie.</summary>
	public async Task<PagedResult<SourceDocument>> GetByDataSourceIdAsync(
		int dataSourceId,
		int page,
		int pageSize,
		SourceDocumentStatus? status = null,
		CancellationToken cancellationToken = default)
	{
		var query = _context.SourceDocuments.Where(x => x.DataSourceId == dataSourceId);

		if (status.HasValue)
			query = query.Where(x => x.Status == (int)status.Value);

		var totalCount = await query.CountAsync(cancellationToken);

		var items = await query
			.OrderBy(x => x.Title)
			.Skip((page - 1) * pageSize)
			.Take(pageSize)
			.ToListAsync(cancellationToken);

		return new PagedResult<SourceDocument>(items, totalCount, page, pageSize);
	}

	/// <summary>Zwraca listę dokumentów o podanym statusie, posortowanych według daty utworzenia.</summary>
	public async Task<IReadOnlyList<SourceDocument>> GetByStatusAsync(
		SourceDocumentStatus status,
		CancellationToken cancellationToken = default)
		=> await _context.SourceDocuments
			.Where(x => x.Status == (int)status)
			.OrderBy(x => x.CreatedAt)
			.ToListAsync(cancellationToken);

	/// <summary>Zwraca listę przestarzałych dokumentów dla podanego źródła danych.</summary>
	public async Task<IReadOnlyList<SourceDocument>> GetOutdatedAsync(
		int dataSourceId,
		CancellationToken cancellationToken = default)
		=> await _context.SourceDocuments
			.Where(x => x.DataSourceId == dataSourceId && x.Status == (int)SourceDocumentStatus.Outdated)
			.OrderBy(x => x.CreatedAt)
			.ToListAsync(cancellationToken);

	/// <summary>Dodaje nowy dokument źródłowy do kontekstu bazy danych (bez zapisu — wymagane SaveChanges).</summary>
	public async Task<SourceDocument> AddAsync(SourceDocument document, CancellationToken cancellationToken = default)
	{
		await _context.SourceDocuments.AddAsync(document, cancellationToken);
		return document;
	}

	/// <summary>Aktualizuje dokument źródłowy w kontekstu bazy danych (bez zapisu — wymagane SaveChanges).</summary>
	public Task UpdateAsync(SourceDocument document, CancellationToken cancellationToken = default)
	{
		_context.SourceDocuments.Update(document);
		return Task.CompletedTask;
	}

	/// <summary>Oznacza dokument źródłowy jako usunięty i dezaktywuje go (miękkie usuwanie).</summary>
	public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
	{
		var document = await _context.SourceDocuments
			.IgnoreQueryFilters()
			.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

		if (document is not null)
		{
			document.IsDeleted = true;
			document.IsActive = false;
			_context.SourceDocuments.Update(document);
		}
	}

	/// <summary>Sprawdza, czy dokument o podanym identyfikatorze istnieje w bazie danych.</summary>
	public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
		=> await _context.SourceDocuments.AnyAsync(x => x.Id == id, cancellationToken);

	/// <summary>Sprawdza, czy dokument o podanym zewnętrznym ID już istnieje w obrębie danego źródła.</summary>
	public async Task<bool> ExternalIdExistsAsync(
		int dataSourceId,
		string externalId,
		CancellationToken cancellationToken = default)
		=> await _context.SourceDocuments.AnyAsync(
			x => x.DataSourceId == dataSourceId && x.ExternalId == externalId,
			cancellationToken);

	/// <summary>Zwraca słownik z podsumowaniem liczby dokumentów w każdym statusie dla podanego źródła danych.</summary>
	public async Task<IDictionary<SourceDocumentStatus, int>> GetStatusSummaryAsync(
		int dataSourceId,
		CancellationToken cancellationToken = default)
	{
		var summary = await _context.SourceDocuments
			.Where(x => x.DataSourceId == dataSourceId)
			.GroupBy(x => x.Status)
			.Select(g => new { Status = g.Key, Count = g.Count() })
			.ToListAsync(cancellationToken);

		return summary.ToDictionary(x => (SourceDocumentStatus)x.Status, x => x.Count);
	}
}
