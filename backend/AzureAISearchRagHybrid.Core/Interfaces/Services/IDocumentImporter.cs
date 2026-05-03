using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;

namespace AzureAISearchRagHybrid.Core.Interfaces.Services;

/// <summary>
/// Orkiestruje potok importu: pobieranie dokumentów ze źródła,
/// ich fragmentowanie, osadzanie i zapis do indeksu wyszukiwania.
/// </summary>
public interface IDocumentImporter
{
	/// <summary>
	/// Uruchamia zadanie importu dla danego źródła danych i przetwarza wszystkie oczekujące dokumenty.
	/// </summary>
	/// <param name="dataSourceId">Identyfikator źródła danych do zaimportowania.</param>
	/// <param name="existingJobId">
	/// Jeśli podany, orkiestrator aktualizuje istniejące zadanie (utworzone przez handler polecenia
	/// ze statusem Pending) zamiast tworzyć nowe.
	/// </param>
	/// <param name="cancellationToken">Token anulowania.</param>
	/// <returns>Utworzone/zaktualizowane <see cref="ImportJob"/>.</returns>
	Task<Result<ImportJob>> ImportAsync(
		int dataSourceId,
		int? existingJobId = null,
		CancellationToken cancellationToken = default);

	/// <summary>
	/// Ponownie indeksuje pojedynczy dokument źródłowy (np. po wykryciu zmiany treści).
	/// </summary>
	Task<Result> ReIndexDocumentAsync(
		int sourceDocumentId,
		CancellationToken cancellationToken = default);

	/// <summary>
	/// Usuwa wszystkie wpisy indeksu dla dokumentu źródłowego i ustawia jego status na Pending.
	/// </summary>
	Task<Result> DeleteFromIndexAsync(
		int sourceDocumentId,
		CancellationToken cancellationToken = default);

	/// <summary>
	/// Anuluje uruchomione zadanie importu.
	/// </summary>
	Task<Result> CancelJobAsync(
		int importJobId,
		CancellationToken cancellationToken = default);
}
