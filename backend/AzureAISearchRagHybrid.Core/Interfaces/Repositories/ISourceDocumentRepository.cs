using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Enums;

namespace AzureAISearchRagHybrid.Core.Interfaces.Repositories;

/// <summary>
/// Repozytorium dokumentów źródłowych (<see cref="SourceDocument"/>).
/// </summary>
public interface ISourceDocumentRepository : IRepository
{
	/// <summary>Zwraca dokument źródłowy po identyfikatorze lub null.</summary>
	Task<SourceDocument?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

	/// <summary>
	/// Zwraca dokument po jego zewnętrznym identyfikatorze w obrębie źródła danych.
	/// </summary>
	Task<SourceDocument?> GetByExternalIdAsync(
		int dataSourceId,
		string externalId,
		CancellationToken cancellationToken = default);

	/// <summary>Zwraca stronicowaną listę dokumentów źródłowych.</summary>
	Task<PagedResult<SourceDocument>> GetAllAsync(
		int page,
		int pageSize,
		bool includeInactive = false,
		CancellationToken cancellationToken = default);

	/// <summary>
	/// Zwraca stronicowaną listę dokumentów filtrowaną po źródle danych.
	/// </summary>
	Task<PagedResult<SourceDocument>> GetByDataSourceIdAsync(
		int dataSourceId,
		int page,
		int pageSize,
		SourceDocumentStatus? status = null,
		CancellationToken cancellationToken = default);

	/// <summary>
	/// Zwraca dokumenty o podanym statusie.
	/// </summary>
	Task<IReadOnlyList<SourceDocument>> GetByStatusAsync(
		SourceDocumentStatus status,
		CancellationToken cancellationToken = default);

	/// <summary>
	/// Zwraca dokumenty, których skrót treści zmienił się od ostatniego indeksowania.
	/// </summary>
	Task<IReadOnlyList<SourceDocument>> GetOutdatedAsync(
		int dataSourceId,
		CancellationToken cancellationToken = default);

	/// <summary>Dodaje nowy dokument źródłowy.</summary>
	Task<SourceDocument> AddAsync(SourceDocument document, CancellationToken cancellationToken = default);
	/// <summary>Aktualizuje dokument źródłowy.</summary>
	Task UpdateAsync(SourceDocument document, CancellationToken cancellationToken = default);

	/// <summary>
	/// Miękko usuwa dokument źródłowy.
	/// </summary>
	Task DeleteAsync(int id, CancellationToken cancellationToken = default);

	/// <summary>Sprawdza, czy dokument źródłowy o podanym id istnieje.</summary>
	Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);

	Task<bool> ExternalIdExistsAsync(
		int dataSourceId,
		string externalId,
		CancellationToken cancellationToken = default);

	/// <summary>
	/// Returns count of documents grouped by status for a data source.
	/// </summary>
	Task<IDictionary<SourceDocumentStatus, int>> GetStatusSummaryAsync(
		int dataSourceId,
		CancellationToken cancellationToken = default);
}
