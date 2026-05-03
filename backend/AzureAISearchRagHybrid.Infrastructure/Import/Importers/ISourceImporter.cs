using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;

namespace AzureAISearchRagHybrid.Infrastructure.Import.Importers;

/// <summary>
/// Interfejs importera źródł danych odpowiedzialnego za pobieranie dokumentów
/// z konkretnego typu źródła (np. Manual, SharePoint, Blob).
/// </summary>
public interface ISourceImporter
{
	/// <summary>Nazwa obsługiwanego typu źródła danych (odpowiada wartości <c>DataSourceTypes.Name</c> w bazie danych).</summary>
	string SupportedTypeName { get; }

	/// <summary>
	/// Pobiera dokumenty z zewnętrznego źródła danych.
	/// </summary>
	/// <param name="dataSource">Konfiguracja źródła danych do zaimportowania.</param>
	/// <param name="cancellationToken">Token anulowania operacji asynchronicznej.</param>
	/// <returns><see cref="Result{T}"/> z listą pobranych dokumentów lub błąd.</returns>
	Task<Result<IReadOnlyList<SourceDocumentData>>> FetchDocumentsAsync(
		DataSource dataSource,
		CancellationToken cancellationToken = default);
}

/// <summary>
/// Dane dokumentu pobrane przez importer ze źródła zewnętrznego,
/// przekazywane do orkiestratora importu w celu dalszego przetwarzania.
/// </summary>
public record SourceDocumentData
{
	/// <summary>Zewnętrzny identyfikator dokumentu (unikalny w obrębie danego źródła).</summary>
	public string ExternalId { get; init; } = string.Empty;

	/// <summary>Tytuł dokumentu wyświetlany w wynikach wyszukiwania.</summary>
	public string Title { get; init; } = string.Empty;

	/// <summary>Pełna treść dokumentu przeznaczona do chunkowania i indeksowania.</summary>
	public string Content { get; init; } = string.Empty;

	/// <summary>Opcjonalna kategoria dokumentu używana do filtrowania.</summary>
	public string? Category { get; init; }

	/// <summary>Opcjonalny kod języka dokumentu (np. pl, en).</summary>
	public string? Language { get; init; }

	/// <summary>Opcjonalne tagi dokumentu w formacie tekstowym.</summary>
	public string? Tags { get; init; }
}
