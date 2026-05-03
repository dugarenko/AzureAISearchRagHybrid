using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Models;

namespace AzureAISearchRagHybrid.Core.Interfaces.Services;

/// <summary>
/// Abstrakcja nad Azure AI Search zapewniająca wyszukiwanie hybrydowe (wektorowe + słowa kluczowe) i zarządzanie dokumentami.
/// </summary>
public interface ISearchService
{
	/// <summary>
	/// Przeprowadza wyszukiwanie hybrydowe łączące BM25 (słowa kluczowe) z podobieństwem wektorowym.
	/// </summary>
	/// <param name="query">Zapytanie tekstowe dla wyszukiwania słów kluczowych.</param>
	/// <param name="queryVector">Gęste osadzenie wektorowe zapytania dla wyszukiwania wektorowego.</param>
	/// <param name="indexName">Nazwa docelowego indeksu wyszukiwania.</param>
	/// <param name="topK">Maksymalna liczba dokumentów do zwrócenia.</param>
	/// <param name="filter">Opcjonalne wyrażenie filtru OData.</param>
	/// <param name="cancellationToken">Token anulowania.</param>
	Task<Result<IReadOnlyList<SearchDocument>>> HybridSearchAsync(
		string query,
		float[] queryVector,
		string indexName,
		int topK,
		string? filter = null,
		CancellationToken cancellationToken = default);

	/// <summary>
	/// Indeksuje pojedynczy dokument (semantyka upsert).
	/// </summary>
	Task<Result> IndexDocumentAsync(
		SearchDocument document,
		string indexName,
		CancellationToken cancellationToken = default);

	/// <summary>
	/// Indeksuje partię dokumentów (semantyka upsert). Wydajniejsze niż pojedyncze wywołania.
	/// </summary>
	Task<Result> IndexDocumentsBatchAsync(
		IReadOnlyList<SearchDocument> documents,
		string indexName,
		CancellationToken cancellationToken = default);

	/// <summary>
	/// Usuwa dokument z indeksu na podstawie jego identyfikatora.
	/// </summary>
	Task<Result> DeleteDocumentAsync(
		string documentId,
		string indexName,
		CancellationToken cancellationToken = default);

	/// <summary>
	/// Sprawdza, czy indeks wyszukiwania istnieje.
	/// </summary>
	Task<Result<bool>> IndexExistsAsync(
		string indexName,
		CancellationToken cancellationToken = default);

	/// <summary>
	/// Tworzy indeks wyszukiwania, jeśli jeszcze nie istnieje.
	/// Cała konfiguracja (nazwa, wymiary, profile wektorowe) odczytywana jest ze schematu JSON.
	/// </summary>
	Task<Result> CreateIndexAsync(
		string indexSchemaJson,
		CancellationToken cancellationToken = default);

	/// <summary>
	/// Trwale usuwa indeks wyszukiwania i wszystkie jego dokumenty z Azure AI Search.
	/// Nie robi nic, jeśli indeks nie istnieje.
	/// </summary>
	Task<Result> DeleteIndexAsync(
		string indexName,
		CancellationToken cancellationToken = default);

	/// <summary>
	/// Zwraca łączną liczbę dokumentów w indeksie.
	/// </summary>
	Task<Result<long>> GetDocumentCountAsync(
		string indexName,
		CancellationToken cancellationToken = default);
}
