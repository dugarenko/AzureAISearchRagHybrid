using Azure;
using Azure.Search.Documents;
using Azure.Search.Documents.Indexes;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using AzureAISearchRagHybrid.Core.Models;
using AzureAISearchRagHybrid.Infrastructure.Configuration;
using AzureAISearchRagHybrid.Localization;
using AzureAISearchRagHybrid.Localization.Resources;
using AzureAISearchRagHybrid.Localization.Services;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using AzureModels = Azure.Search.Documents.Models;

namespace AzureAISearchRagHybrid.Infrastructure.Search;

/// <summary>
/// Implementacja <see cref="ISearchService"/> oparta na Azure AI Search.
/// Zapewnia wyszukiwanie hybrydowe (BM25 + wektor), indeksowanie dokumentów
/// oraz zarz¹dzanie cyklem ¿ycia indeksu na podstawie schematu JSON z bazy danych.
/// </summary>
public class AzureSearchService : ISearchService
{
	/// <summary>Klient zarz¹dzaj¹cy indeksami w us³udze Azure AI Search.</summary>
	private readonly SearchIndexClient _indexClient;

	/// <summary>Opcje konfiguracyjne us³ugi Azure AI Search (m.in. rozmiar wsadu).</summary>
	private readonly IOptions<AzureSearchOptions> _options;

	/// <summary>Logger u¿ywany do rejestrowania informacji diagnostycznych i b³êdów.</summary>
	private readonly ILogger<AzureSearchService> _logger;

	private readonly IStringLocalizer<ErrorMessages> _errLocalizer;
	private readonly ILogLocalizationService _logLocalization;

	/// <summary>
	/// Inicjalizuje now¹ instancjê klasy <see cref="AzureSearchService"/>.
	/// </summary>
	public AzureSearchService(
		SearchIndexClient indexClient,
		IOptions<AzureSearchOptions> options,
		ILogger<AzureSearchService> logger,
		IStringLocalizer<ErrorMessages> errLocalizer,
		ILogLocalizationService logLocalization)
	{
		_indexClient = indexClient;
		_options = options;
		_logger = logger;
		_errLocalizer = errLocalizer;
		_logLocalization = logLocalization;
	}

	/// <summary>
	/// Wykonuje wyszukiwanie hybrydowe ³¹cz¹ce wyszukiwanie pe³notekstowe BM25
	/// z wyszukiwaniem wektorowym (semantycznym) w podanym indeksie.
	/// </summary>
	/// <param name="query">Tekstowe zapytanie u¿ytkownika przekazywane do wyszukiwania BM25.</param>
	/// <param name="queryVector">Wektorowa reprezentacja zapytania u¿ywana do wyszukiwania semantycznego (kNN).</param>
	/// <param name="indexName">Nazwa indeksu Azure AI Search, w którym przeprowadzane jest wyszukiwanie.</param>
	/// <param name="topK">Maksymalna liczba wyników do zwrócenia.</param>
	/// <param name="filter">Opcjonalne wyra¿enie filtruj¹ce w sk³adni OData (np. <c>category eq 'FAQ'</c>).</param>
	/// <param name="cancellationToken">Token anulowania operacji asynchronicznej.</param>
	/// <returns>
	/// <see cref="Result{T}"/> zawieraj¹cy listê <see cref="SearchDocument"/> posortowanych
	/// wed³ug hybrydowego wyniku trafnoœci, lub b³¹d w przypadku niepowodzenia.
	/// </returns>
	public async Task<Result<IReadOnlyList<SearchDocument>>> HybridSearchAsync(
		string query,
		float[] queryVector,
		string indexName,
		int topK,
		string? filter = null,
		CancellationToken cancellationToken = default)
	{
		try
		{
			var searchClient = _indexClient.GetSearchClient(indexName);

			// Konfiguracja opcji wyszukiwania: limit wyników, filtr OData oraz lista zwracanych pól
			var searchOptions = new SearchOptions
			{
				Size = topK,
				Filter = filter
			};
			searchOptions.Select.Add("id");
			searchOptions.Select.Add("sourceDocumentId");
			searchOptions.Select.Add("title");
			searchOptions.Select.Add("content");
			searchOptions.Select.Add("category");
			searchOptions.Select.Add("sourceType");
			searchOptions.Select.Add("language");
			searchOptions.Select.Add("tags");
			searchOptions.Select.Add("chunkIndex");
			searchOptions.Select.Add("updatedAt");
			searchOptions.Select.Add("isActive");

			// Konfiguracja zapytania wektorowego kNN na polu contentVector
			searchOptions.VectorSearch = new AzureModels.VectorSearchOptions();
			searchOptions.VectorSearch.Queries.Add(new AzureModels.VectorizedQuery(queryVector)
			{
				KNearestNeighborsCount = topK,
				Fields = { "contentVector" }
			});

			var response = await searchClient.SearchAsync<SearchIndexDocument>(query, searchOptions, cancellationToken);

			// Mapowanie wyników z modelu indeksu na model domeny wraz z wynikiem trafnoœci
			var results = new List<SearchDocument>();
			await foreach (var result in response.Value.GetResultsAsync())
			{
				var doc = SearchDocumentMapper.FromIndexDocument(result.Document, result.Score);
				results.Add(doc);
			}

			_logger.LogInformation(
				(await LogMessages.ResourceManager.ForCulture(_logLocalization, cancellationToken))[nameof(LogMessages.Search_HybridResults)],
				indexName, results.Count, query.Length);

			return Result.Success<IReadOnlyList<SearchDocument>>(results);
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, (await LogMessages.ResourceManager.ForCulture(_logLocalization, cancellationToken))[nameof(LogMessages.Search_HybridFailed)], indexName);
			return Result.Failure<IReadOnlyList<SearchDocument>>(
				Error.ExternalServiceError("AzureSearch.HybridSearch", ex.Message));
		}
	}

	/// <summary>
	/// Indeksuje pojedynczy dokument w podanym indeksie Azure AI Search
	/// przy u¿yciu operacji <c>MergeOrUpload</c> (aktualizacja lub wstawienie).
	/// </summary>
	/// <param name="document">Dokument do zaindeksowania.</param>
	/// <param name="indexName">Nazwa indeksu docelowego.</param>
	/// <param name="cancellationToken">Token anulowania operacji asynchronicznej.</param>
	/// <returns><see cref="Result"/> informuj¹cy o powodzeniu lub b³êdzie operacji.</returns>
	public async Task<Result> IndexDocumentAsync(
		SearchDocument document,
		string indexName,
		CancellationToken cancellationToken = default)
	{
		try
		{
			var searchClient = _indexClient.GetSearchClient(indexName);
			var indexDoc = SearchDocumentMapper.ToIndexDocument(document);
			var batch = AzureModels.IndexDocumentsBatch.MergeOrUpload([indexDoc]);
			await searchClient.IndexDocumentsAsync(batch, cancellationToken: cancellationToken);

			_logger.LogDebug((await LogMessages.ResourceManager.ForCulture(_logLocalization, cancellationToken))[nameof(LogMessages.Search_IndexDocumentIndexed)], document.Id, indexName);
			return Result.Success();
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, (await LogMessages.ResourceManager.ForCulture(_logLocalization, cancellationToken))[nameof(LogMessages.Search_IndexDocumentFailed)], document.Id, indexName);
			return Result.Failure(Error.ExternalServiceError("AzureSearch.IndexDocument", ex.Message));
		}
	}

	/// <summary>
	/// Indeksuje wiele dokumentów w podanym indeksie Azure AI Search podzielonych na wsady.
	/// Rozmiar pojedynczego wsadu jest okreœlany przez <see cref="AzureSearchOptions.MaxBatchSize"/>.
	/// Operacja jest idempotentna — u¿ywa <c>MergeOrUpload</c>.
	/// </summary>
	/// <param name="documents">Lista dokumentów do zaindeksowania.</param>
	/// <param name="indexName">Nazwa indeksu docelowego.</param>
	/// <param name="cancellationToken">Token anulowania operacji asynchronicznej.</param>
	/// <returns><see cref="Result"/> informuj¹cy o powodzeniu lub b³êdzie operacji.</returns>
	public async Task<Result> IndexDocumentsBatchAsync(
		IReadOnlyList<SearchDocument> documents,
		string indexName,
		CancellationToken cancellationToken = default)
	{
		// Szybki powrót dla pustej listy — brak wywo³añ sieciowych
		if (documents.Count == 0)
			return Result.Success();

		try
		{
			var searchClient = _indexClient.GetSearchClient(indexName);
			var maxBatchSize = _options.Value.MaxBatchSize;

			// Podzia³ listy dokumentów na mniejsze wsady i wys³anie ka¿dego osobno
			for (int i = 0; i < documents.Count; i += maxBatchSize)
			{
				var chunk = documents.Skip(i).Take(maxBatchSize).ToList();
				var indexDocs = chunk.Select(SearchDocumentMapper.ToIndexDocument).ToList();
				var batch = AzureModels.IndexDocumentsBatch.MergeOrUpload(indexDocs);
				await searchClient.IndexDocumentsAsync(batch, cancellationToken: cancellationToken);

				_logger.LogDebug(
					(await LogMessages.ResourceManager.ForCulture(_logLocalization, cancellationToken))[nameof(LogMessages.Search_BatchChunkIndexed)],
					chunk.Count, indexName, i);
			}

			_logger.LogInformation(
				(await LogMessages.ResourceManager.ForCulture(_logLocalization, cancellationToken))[nameof(LogMessages.Search_BatchIndexed)],
				documents.Count, indexName);

			return Result.Success();
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, (await LogMessages.ResourceManager.ForCulture(_logLocalization, cancellationToken))[nameof(LogMessages.Search_BatchIndexFailed)], indexName);
			return Result.Failure(Error.ExternalServiceError("AzureSearch.IndexDocumentsBatch", ex.Message));
		}
	}

	/// <summary>
	/// Usuwa dokument o podanym identyfikatorze z indeksu Azure AI Search.
	/// Operacja jest realizowana wsadowo przez usuniêcie po kluczu pola <c>id</c>.
	/// </summary>
	/// <param name="documentId">Identyfikator dokumentu do usuniêcia.</param>
	/// <param name="indexName">Nazwa indeksu, z którego dokument ma byæ usuniêty.</param>
	/// <param name="cancellationToken">Token anulowania operacji asynchronicznej.</param>
	/// <returns><see cref="Result"/> informuj¹cy o powodzeniu lub b³êdzie operacji.</returns>
	public async Task<Result> DeleteDocumentAsync(
		string documentId,
		string indexName,
		CancellationToken cancellationToken = default)
	{
		try
		{
			var searchClient = _indexClient.GetSearchClient(indexName);
			// Usuniêcie dokumentu po wartoœci klucza pola "id"
			var batch = AzureModels.IndexDocumentsBatch.Delete("id", [documentId]);
			await searchClient.IndexDocumentsAsync(batch, cancellationToken: cancellationToken);

			_logger.LogDebug((await LogMessages.ResourceManager.ForCulture(_logLocalization, cancellationToken))[nameof(LogMessages.Search_DocumentDeleted)], documentId, indexName);
			return Result.Success();
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, (await LogMessages.ResourceManager.ForCulture(_logLocalization, cancellationToken))[nameof(LogMessages.Search_DeleteDocumentFailed)], documentId, indexName);
			return Result.Failure(Error.ExternalServiceError("AzureSearch.DeleteDocument", ex.Message));
		}
	}

	/// <summary>
	/// Sprawdza, czy indeks o podanej nazwie istnieje w us³udze Azure AI Search.
	/// Wykrywa nieistnienie indeksu na podstawie odpowiedzi HTTP 404 bez logowania b³êdu.
	/// </summary>
	/// <param name="indexName">Nazwa indeksu do sprawdzenia.</param>
	/// <param name="cancellationToken">Token anulowania operacji asynchronicznej.</param>
	/// <returns>
	/// <see cref="Result{T}"/> z wartoœci¹ <c>true</c> gdy indeks istnieje,
	/// <c>false</c> gdy nie istnieje, lub b³¹d w przypadku innego wyj¹tku.
	/// </returns>
	public async Task<Result<bool>> IndexExistsAsync(
		string indexName,
		CancellationToken cancellationToken = default)
	{
		try
		{
			await _indexClient.GetIndexAsync(indexName, cancellationToken);
			return Result<bool>.Success(true);
		}
		catch (RequestFailedException ex) when (ex.Status == 404)
		{
			// HTTP 404 oznacza brak indeksu — nie jest to b³¹d aplikacji
			return Result<bool>.Success(false);
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, (await LogMessages.ResourceManager.ForCulture(_logLocalization, cancellationToken))[nameof(LogMessages.Search_IndexExistsFailed)], indexName);
			return Result.Failure<bool>(Error.ExternalServiceError("AzureSearch.IndexExists", ex.Message));
		}
	}

	/// <summary>
	/// Trwale usuwa indeks wraz ze wszystkimi dokumentami z us³ugi Azure AI Search.
	/// Jeœli indeks nie istnieje, operacja jest pomijana (no-op).
	/// </summary>
	/// <param name="indexName">Nazwa indeksu do usuniêcia.</param>
	/// <param name="cancellationToken">Token anulowania operacji asynchronicznej.</param>
	/// <returns><see cref="Result"/> informuj¹cy o powodzeniu lub b³êdzie operacji.</returns>
	public async Task<Result> DeleteIndexAsync(
		string indexName,
		CancellationToken cancellationToken = default)
	{
		try
		{
			var existsResult = await IndexExistsAsync(indexName, cancellationToken);
			if (existsResult.IsFailure)
				return Result.Failure(existsResult.Error);

			if (!existsResult.Value)
			{
				_logger.LogDebug((await LogMessages.ResourceManager.ForCulture(_logLocalization, cancellationToken))[nameof(LogMessages.Search_IndexNotExistsSkipDeletion)], indexName);
				return Result.Success();
			}

			await _indexClient.DeleteIndexAsync(indexName, cancellationToken);

			_logger.LogInformation((await LogMessages.ResourceManager.ForCulture(_logLocalization, cancellationToken))[nameof(LogMessages.Search_IndexDeleted)], indexName);
			return Result.Success();
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, (await LogMessages.ResourceManager.ForCulture(_logLocalization, cancellationToken))[nameof(LogMessages.Search_IndexDeleteFailed)], indexName);
			return Result.Failure(Error.ExternalServiceError("AzureSearch.DeleteIndex", ex.Message));
		}
	}

	/// <summary>
	/// Pobiera liczbê dokumentów aktualnie zaindeksowanych w podanym indeksie.
	/// </summary>
	/// <param name="indexName">Nazwa indeksu, dla którego ma byæ zwrócona liczba dokumentów.</param>
	/// <param name="cancellationToken">Token anulowania operacji asynchronicznej.</param>
	/// <returns>
	/// <see cref="Result{T}"/> z liczb¹ dokumentów jako <c>long</c>,
	/// lub b³¹d w przypadku niepowodzenia wywo³ania us³ugi.
	/// </returns>
	public async Task<Result<long>> GetDocumentCountAsync(
		string indexName,
		CancellationToken cancellationToken = default)
	{
		try
		{
			var searchClient = _indexClient.GetSearchClient(indexName);
			var response = await searchClient.GetDocumentCountAsync(cancellationToken);
			return Result<long>.Success(response.Value);
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, (await LogMessages.ResourceManager.ForCulture(_logLocalization, cancellationToken))[nameof(LogMessages.Search_DocumentCountFailed)], indexName);
			return Result.Failure<long>(Error.ExternalServiceError("AzureSearch.GetDocumentCount", ex.Message));
		}
	}

	/// <summary>
	/// Zapewnia istnienie indeksu Azure AI Search na podstawie schematu JSON.
	/// Jeœli indeks ju¿ istnieje, operacja jest pomijana (idempotentna).
	/// Schemat jest parsowany przez <see cref="SearchIndexSchemaBuilder"/>.
	/// </summary>
	/// <param name="indexSchemaJson">
	/// Definicja indeksu w formacie JSON przechowywana w bazie danych.
	/// Musi byæ zgodna ze struktur¹ obs³ugiwan¹ przez <see cref="SearchIndexSchemaBuilder.Build"/>.
	/// </param>
	/// <param name="cancellationToken">Token anulowania operacji asynchronicznej.</param>
	/// <returns><see cref="Result"/> informuj¹cy o powodzeniu lub b³êdzie operacji.</returns>
	public async Task<Result> CreateIndexAsync(
		string indexSchemaJson,
		CancellationToken cancellationToken = default)
	{
		try
		{
			// Budowanie definicji indeksu z JSON-owego schematu
			var indexDef = SearchIndexSchemaBuilder.Build(indexSchemaJson, _errLocalizer);
			var indexName = indexDef.Name;

			var existsResult = await IndexExistsAsync(indexName, cancellationToken);
			if (existsResult.IsFailure)
				return Result.Failure(existsResult.Error);

			if (existsResult.Value)
			{
				_logger.LogDebug((await LogMessages.ResourceManager.ForCulture(_logLocalization, cancellationToken))[nameof(LogMessages.Search_IndexExistsSkipCreation)], indexName);
				return Result.Success();
			}

			await _indexClient.CreateIndexAsync(indexDef, cancellationToken);

			_logger.LogInformation((await LogMessages.ResourceManager.ForCulture(_logLocalization, cancellationToken))[nameof(LogMessages.Search_IndexCreated)], indexName);

			return Result.Success();
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, (await LogMessages.ResourceManager.ForCulture(_logLocalization, cancellationToken))[nameof(LogMessages.Search_IndexCreateFailed)]);
			return Result.Failure(Error.ExternalServiceError("AzureSearch.EnsureIndex", ex.Message));
		}
	}
}
