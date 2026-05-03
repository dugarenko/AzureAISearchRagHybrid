using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Enums;

namespace AzureAISearchRagHybrid.Core.Interfaces.Repositories;

/// <summary>
/// Repozytorium zadań importu (<see cref="ImportJob"/>) i ich elementów (<see cref="ImportJobItem"/>).
/// </summary>
public interface IImportJobRepository : IRepository
{
	/// <summary>Zwraca zadanie importu po identyfikatorze lub null.</summary>
	Task<ImportJob?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

	/// <summary>
	/// Zwraca zadanie wraz z eagerly załadowanymi elementami.
	/// </summary>
	Task<ImportJob?> GetWithItemsAsync(int jobId, CancellationToken cancellationToken = default);

	/// <summary>Zwraca stronicowaną listę wszystkich zadań importu.</summary>
	Task<PagedResult<ImportJob>> GetAllAsync(
		int page,
		int pageSize,
		CancellationToken cancellationToken = default);

	/// <summary>
	/// Zwraca stronicowaną listę zadań filtrowaną po statusie.
	/// </summary>
	Task<PagedResult<ImportJob>> GetByStatusAsync(
		ImportJobStatus status,
		int page,
		int pageSize,
		CancellationToken cancellationToken = default);

	/// <summary>
	/// Zwraca stronicowaną listę zadań dla danego źródła danych (od najnowszego).
	/// </summary>
	Task<PagedResult<ImportJob>> GetByDataSourceIdAsync(
		int dataSourceId,
		int page,
		int pageSize,
		CancellationToken cancellationToken = default);

	/// <summary>
	/// Zwraca najnowsze zadanie importu dla danego źródła danych.
	/// </summary>
	Task<ImportJob?> GetLatestByDataSourceIdAsync(int dataSourceId, CancellationToken cancellationToken = default);

	/// <summary>
	/// Zwraca wszystkie zadania aktualnie wykonywane (status = Running).
	/// </summary>
	Task<IReadOnlyList<ImportJob>> GetRunningJobsAsync(CancellationToken cancellationToken = default);

	/// <summary>
	/// Zwraca wszystkie zadania oczekujące na przetworzenie (status = Pending), od najstarszego.
	/// </summary>
	Task<IReadOnlyList<ImportJob>> GetPendingJobsAsync(CancellationToken cancellationToken = default);

	/// <summary>Dodaje nowe zadanie importu.</summary>
	Task<ImportJob> AddAsync(ImportJob importJob, CancellationToken cancellationToken = default);
	/// <summary>Aktualizuje zadanie importu.</summary>
	Task UpdateAsync(ImportJob importJob, CancellationToken cancellationToken = default);

	// ImportJobItem methods
	Task<ImportJobItem?> GetItemByIdAsync(int itemId, CancellationToken cancellationToken = default);

	Task<PagedResult<ImportJobItem>> GetItemsByJobIdAsync(
		int jobId,
		int page,
		int pageSize,
		ImportJobItemStatus? status = null,
		CancellationToken cancellationToken = default);

	Task<ImportJobItem> AddItemAsync(ImportJobItem item, CancellationToken cancellationToken = default);
	Task UpdateItemAsync(ImportJobItem item, CancellationToken cancellationToken = default);

	Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);
}
