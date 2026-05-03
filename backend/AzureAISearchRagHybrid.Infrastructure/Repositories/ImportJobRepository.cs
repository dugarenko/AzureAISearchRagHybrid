using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Enums;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace AzureAISearchRagHybrid.Infrastructure.Repositories;

/// <summary>
/// Repozytorium zadań importu, zapewniające dostęp do zadań oraz ich elementów
/// z filtrowaniem po statusie, źródle danych i paginacją.
/// </summary>
internal sealed class ImportJobRepository : BaseRepository, IImportJobRepository
{
	/// <summary>
	/// Inicjalizuje nową instancję <see cref="ImportJobRepository"/>.
	/// </summary>
	public ImportJobRepository(AppDbContext context, IStringLocalizer<ErrorMessages> errLocalizer)
		: base(context, errLocalizer)
	{ }

	/// <summary>Zwraca zadanie importu o podanym identyfikatorze wraz ze źródłem danych lub <c>null</c>.</summary>
	public async Task<ImportJob?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
		=> await _context.ImportJobs
			.Include(x => x.DataSource)
			.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

	/// <summary>Zwraca zadanie importu wraz z elementami i dokumentami źródłowymi lub <c>null</c>.</summary>
	public async Task<ImportJob?> GetWithItemsAsync(int jobId, CancellationToken cancellationToken = default)
		=> await _context.ImportJobs
			.Include(x => x.DataSource)
			.Include(x => x.ImportJobItems)
				.ThenInclude(i => i.SourceDocument)
			.FirstOrDefaultAsync(x => x.Id == jobId, cancellationToken);

	/// <summary>Zwraca stronnicowaną listę wszystkich zadań importu, posortowanych od najnowszego.</summary>
	public async Task<PagedResult<ImportJob>> GetAllAsync(
		int page,
		int pageSize,
		CancellationToken cancellationToken = default)
	{
		var totalCount = await _context.ImportJobs.CountAsync(cancellationToken);

		var items = await _context.ImportJobs
			.Include(x => x.DataSource)
			.OrderByDescending(x => x.CreatedAt)
			.Skip((page - 1) * pageSize)
			.Take(pageSize)
			.ToListAsync(cancellationToken);

		return new PagedResult<ImportJob>(items, totalCount, page, pageSize);
	}

	/// <summary>Zwraca stronnicowaną listę zadań importu o podanym statusie.</summary>
	public async Task<PagedResult<ImportJob>> GetByStatusAsync(
		ImportJobStatus status,
		int page,
		int pageSize,
		CancellationToken cancellationToken = default)
	{
		var query = _context.ImportJobs
			.Include(x => x.DataSource)
			.Where(x => x.Status == (int)status);

		var totalCount = await query.CountAsync(cancellationToken);

		var items = await query
			.OrderByDescending(x => x.CreatedAt)
			.Skip((page - 1) * pageSize)
			.Take(pageSize)
			.ToListAsync(cancellationToken);

		return new PagedResult<ImportJob>(items, totalCount, page, pageSize);
	}

	/// <summary>Zwraca stronnicowaną listę zadań importu dla podanego źródła danych.</summary>
	public async Task<PagedResult<ImportJob>> GetByDataSourceIdAsync(
		int dataSourceId,
		int page,
		int pageSize,
		CancellationToken cancellationToken = default)
	{
		var query = _context.ImportJobs
			.Include(x => x.DataSource)
			.Where(x => x.DataSourceId == dataSourceId);

		var totalCount = await query.CountAsync(cancellationToken);

		var items = await query
			.OrderByDescending(x => x.CreatedAt)
			.Skip((page - 1) * pageSize)
			.Take(pageSize)
			.ToListAsync(cancellationToken);

		return new PagedResult<ImportJob>(items, totalCount, page, pageSize);
	}

	/// <summary>Zwraca najnowsze zadanie importu dla podanego źródła danych lub <c>null</c>.</summary>
	public async Task<ImportJob?> GetLatestByDataSourceIdAsync(int dataSourceId, CancellationToken cancellationToken = default)
		=> await _context.ImportJobs
			.Include(x => x.DataSource)
			.Where(x => x.DataSourceId == dataSourceId)
			.OrderByDescending(x => x.CreatedAt)
			.FirstOrDefaultAsync(cancellationToken);

	/// <summary>Zwraca listę zadań importu aktualnie w trakcie wykonania (status Running).</summary>
	public async Task<IReadOnlyList<ImportJob>> GetRunningJobsAsync(CancellationToken cancellationToken = default)
		=> await _context.ImportJobs
			.Include(x => x.DataSource)
			.Where(x => x.Status == (int)ImportJobStatus.Running)
			.ToListAsync(cancellationToken);

	/// <summary>Zwraca listę zadań importu oczekujących na wykonanie (status Pending), posortowanych od najstarszego.</summary>
	public async Task<IReadOnlyList<ImportJob>> GetPendingJobsAsync(CancellationToken cancellationToken = default)
		=> await _context.ImportJobs
			.Where(x => x.Status == (int)ImportJobStatus.Pending)
			.OrderBy(x => x.CreatedAt)
			.ToListAsync(cancellationToken);

	/// <summary>Dodaje nowe zadanie importu do kontekstu bazy danych (bez zapisu — wymagane SaveChanges).</summary>
	public async Task<ImportJob> AddAsync(ImportJob importJob, CancellationToken cancellationToken = default)
	{
		await _context.ImportJobs.AddAsync(importJob, cancellationToken);
		return importJob;
	}

	/// <summary>Aktualizuje zadanie importu w kontekstu bazy danych (bez zapisu — wymagane SaveChanges).</summary>
	public Task UpdateAsync(ImportJob importJob, CancellationToken cancellationToken = default)
	{
		_context.ImportJobs.Update(importJob);
		return Task.CompletedTask;
	}

	/// <summary>Zwraca element zadania importu o podanym identyfikatorze lub <c>null</c>.</summary>
	public async Task<ImportJobItem?> GetItemByIdAsync(int itemId, CancellationToken cancellationToken = default)
		=> await _context.ImportJobItems.FirstOrDefaultAsync(x => x.Id == itemId, cancellationToken);

	/// <summary>Zwraca stronnicowaną listę elementów zadania, opcjonalnie filtrując po statusie.</summary>
	public async Task<PagedResult<ImportJobItem>> GetItemsByJobIdAsync(
		int jobId,
		int page,
		int pageSize,
		ImportJobItemStatus? status = null,
		CancellationToken cancellationToken = default)
	{
		var query = _context.ImportJobItems.Where(x => x.ImportJobId == jobId);

		if (status.HasValue)
			query = query.Where(x => x.Status == (int)status.Value);

		var totalCount = await query.CountAsync(cancellationToken);

		var items = await query
			.OrderBy(x => x.CreatedAt)
			.Skip((page - 1) * pageSize)
			.Take(pageSize)
			.ToListAsync(cancellationToken);

		return new PagedResult<ImportJobItem>(items, totalCount, page, pageSize);
	}

	/// <summary>Dodaje nowy element zadania importu do kontekstu bazy danych (bez zapisu — wymagane SaveChanges).</summary>
	public async Task<ImportJobItem> AddItemAsync(ImportJobItem item, CancellationToken cancellationToken = default)
	{
		await _context.ImportJobItems.AddAsync(item, cancellationToken);
		return item;
	}

	/// <summary>Aktualizuje element zadania importu w kontekstu bazy danych (bez zapisu — wymagane SaveChanges).</summary>
	public Task UpdateItemAsync(ImportJobItem item, CancellationToken cancellationToken = default)
	{
		_context.ImportJobItems.Update(item);
		return Task.CompletedTask;
	}

	/// <summary>Sprawdza, czy zadanie importu o podanym identyfikatorze istnieje w bazie danych.</summary>
	public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
		=> await _context.ImportJobs.AnyAsync(x => x.Id == id, cancellationToken);
}
