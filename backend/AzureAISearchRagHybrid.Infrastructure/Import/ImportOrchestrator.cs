using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Enums;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using AzureAISearchRagHybrid.Core.Models;
using AzureAISearchRagHybrid.Infrastructure.Import.Importers;
using AzureAISearchRagHybrid.Localization;
using AzureAISearchRagHybrid.Localization.Resources;
using AzureAISearchRagHybrid.Localization.Services;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;

namespace AzureAISearchRagHybrid.Infrastructure.Import;

/// <summary>
/// Orkiestrator importu dokumentÛw odpowiedzialny za koordynacjÍ ca≥ego procesu importu:
/// pobieranie dokumentÛw ze ürÛde≥ danych, dzielenie na fragmenty (chunking),
/// generowanie embeddingÛw oraz indeksowanie w Azure AI Search.
/// </summary>
public class ImportOrchestrator : IDocumentImporter
{
	private readonly IDataSourceRepository _dataSources;
	private readonly IImportJobRepository _importJobs;
	private readonly ISourceDocumentRepository _sourceDocuments;
	private readonly IDocumentUploadRepository _documentUploads;
	private readonly IRagSettingsRepository _ragSettings;
	private readonly IEmbeddingService _embeddingService;
	private readonly ISearchService _searchService;
	private readonly IDocumentChunker _chunker;
	private readonly ImporterFactory _importerFactory;
	private readonly ILogger<ImportOrchestrator> _logger;
	private readonly IStringLocalizer<ErrorMessages> _errLocalizer;
	private readonly ILogLocalizationService _logLocalization;

	public ImportOrchestrator(
		IDataSourceRepository dataSources,
		IImportJobRepository importJobs,
		ISourceDocumentRepository sourceDocuments,
		IDocumentUploadRepository documentUploads,
		IRagSettingsRepository ragSettings,
		IEmbeddingService embeddingService,
		ISearchService searchService,
		IDocumentChunker chunker,
		ImporterFactory importerFactory,
		ILogger<ImportOrchestrator> logger,
		IStringLocalizer<ErrorMessages> errLocalizer,
		ILogLocalizationService logLocalization)
	{
		_dataSources = dataSources;
		_importJobs = importJobs;
		_sourceDocuments = sourceDocuments;
		_documentUploads = documentUploads;
		_ragSettings = ragSettings;
		_embeddingService = embeddingService;
		_searchService = searchService;
		_chunker = chunker;
		_importerFactory = importerFactory;
		_logger = logger;
		_errLocalizer = errLocalizer;
		_logLocalization = logLocalization;
	}

	// -------------------------------------------------------------------------
	// Typy prywatne
	// -------------------------------------------------------------------------

	/// <summary>
	/// Wynik przetwarzania pojedynczego dokumentu w ramach zadania importu.
	/// </summary>
	private enum DocumentProcessResult
	{
		/// <summary>Dokument zosta≥ pomyúlnie zaindeksowany.</summary>
		Processed,
		/// <summary>Dokument zosta≥ pominiÍty z powodu braku treúci lub fragmentÛw.</summary>
		Skipped,
		/// <summary>Przetwarzanie dokumentu zakoÒczy≥o siÍ b≥Ídem.</summary>
		Failed
	}

	// -------------------------------------------------------------------------
	// Metody prywatne
	// -------------------------------------------------------------------------

	/// <summary>
	/// Tworzy nowe zadanie importu lub wznawia istniejπce (przekazane przez <paramref name="existingJobId"/>).
	/// Ustawia status <see cref="ImportJobStatus.Running"/> i zapisuje czas startu.
	/// </summary>
	/// <param name="dataSourceId">Identyfikator ürÛd≥a danych powiπzanego z zadaniem.</param>
	/// <param name="existingJobId">Opcjonalny identyfikator zadania do wznowienia.</param>
	/// <param name="cancellationToken">Token anulowania operacji asynchronicznej.</param>
	/// <returns>Wynik zawierajπcy zainicjalizowane zadanie importu lub b≥πd gdy zadanie nie istnieje.</returns>
	private async Task<Result<ImportJob>> InitializeImportJobAsync(
		int dataSourceId,
		int? existingJobId,
		CancellationToken cancellationToken)
	{
		ImportJob importJob;

		if (existingJobId.HasValue)
		{
			// Wznawiamy istniejπce zadanie (np. utworzone wczeúniej przez StartImportJobCommandHandler)
			var existing = await _importJobs.GetByIdAsync(existingJobId.Value, cancellationToken);
			if (existing is null)
				return Result.Failure<ImportJob>(Error.NotFound(nameof(ImportJob), existingJobId.Value));

			importJob = existing;
			importJob.Status = (int)ImportJobStatus.Running;
			importJob.StartedAt = DateTime.UtcNow;
			await _importJobs.UpdateAsync(importJob, cancellationToken);
		}
		else
		{
			// Tworzymy nowe zadanie importu od zera
			importJob = new ImportJob
			{
				DataSourceId = dataSourceId,
				Status = (int)ImportJobStatus.Running,
				StartedAt = DateTime.UtcNow
			};
			await _importJobs.AddAsync(importJob, cancellationToken);
		}

		await _importJobs.SaveChangesAsync(cancellationToken);

		return Result<ImportJob>.Success(importJob);
	}

	/// <summary>
	/// Wyznacza listÍ dokumentÛw do przetworzenia w bieøπcym cyklu importu.
	/// <para>
	/// Dla ürÛd≥a typu <c>Manual</c> zwraca dokumenty w stanie <c>Pending</c> i <c>Failed</c>
	/// z bazy danych (upload rÍczny przez uøytkownika).
	/// Dla pozosta≥ych typÛw wykonuje upsert pobranych dokumentÛw i zwraca ca≥π listÍ.
	/// </para>
	/// </summary>
	/// <param name="dataSource">èrÛd≥o danych okreúlajπce typ i konfiguracjÍ importu.</param>
	/// <param name="fetchedDocuments">Dokumenty pobrane przez importer ze ürÛd≥a zewnÍtrznego.</param>
	/// <param name="cancellationToken">Token anulowania operacji asynchronicznej.</param>
	/// <returns>Lista dokumentÛw ürÛd≥owych gotowych do przetworzenia.</returns>
	private async Task<IReadOnlyList<SourceDocument>> ResolveDocumentsToProcessAsync(
		DataSource dataSource,
		IReadOnlyList<SourceDocumentData> fetchedDocuments,
		CancellationToken cancellationToken)
	{
		if (dataSource.DataSourceType?.Name == "Manual")
		{
			// Dla ürÛd≥a Manual dokumenty sπ uploadowane rÍcznie ñ pobieramy te oczekujπce i b≥Ídne
			var pendingResult = await _sourceDocuments.GetByDataSourceIdAsync(
				dataSource.Id, 1, int.MaxValue, SourceDocumentStatus.Pending, cancellationToken);
			var failedResult = await _sourceDocuments.GetByDataSourceIdAsync(
				dataSource.Id, 1, int.MaxValue, SourceDocumentStatus.Failed, cancellationToken);
			return pendingResult.Items.Concat(failedResult.Items).ToList();
		}

		// Dla ürÛde≥ zewnÍtrznych wykonujemy upsert pobranych dokumentÛw do bazy
		var upsertedDocs = new List<SourceDocument>();
		foreach (var fetched in fetchedDocuments)
		{
			var existing = await _sourceDocuments.GetByExternalIdAsync(
				dataSource.Id, fetched.ExternalId, cancellationToken);

			if (existing is null)
			{
				// Nowy dokument ñ dodajemy go ze statusem Pending
				existing = new SourceDocument
				{
					DataSourceId = dataSource.Id,
					ExternalId = fetched.ExternalId,
					Title = fetched.Title,
					Category = fetched.Category,
					Language = fetched.Language,
					Tags = fetched.Tags,
					Status = (int)SourceDocumentStatus.Pending,
					CreatedAt = DateTime.UtcNow,
					CreatedBy = "system"
				};
				await _sourceDocuments.AddAsync(existing, cancellationToken);
			}
			else
			{
				// Istniejπcy dokument ñ aktualizujemy metadane i resetujemy status do Pending
				existing.Title = fetched.Title;
				existing.Category = fetched.Category;
				existing.Language = fetched.Language;
				existing.Tags = fetched.Tags;
				existing.Status = (int)SourceDocumentStatus.Pending;
				await _sourceDocuments.UpdateAsync(existing, cancellationToken);
			}

			upsertedDocs.Add(existing);
		}

		await _importJobs.SaveChangesAsync(cancellationToken);
		return upsertedDocs;
	}

	/// <summary>
	/// Iteruje po liúcie dokumentÛw do przetworzenia, tworzy dla kaødego wpis
	/// <see cref="ImportJobItem"/> i deleguje w≥aúciwe przetwarzanie do
	/// <see cref="ProcessSingleDocumentAsync"/>.
	/// </summary>
	/// <param name="importJob">Bieøπce zadanie importu.</param>
	/// <param name="dataSource">èrÛd≥o danych, z ktÛrego pochodzi import.</param>
	/// <param name="documents">Lista dokumentÛw do przetworzenia.</param>
	/// <param name="fetchedDocuments">Oryginalne dane pobrane ze ürÛd≥a (uøywane do odczytu treúci).</param>
	/// <param name="settings">Ustawienia RAG (chunking, indeks, model embeddingÛw).</param>
	/// <param name="cancellationToken">Token anulowania operacji asynchronicznej.</param>
	/// <returns>Krotka z liczbπ pomyúlnie przetworzonych i dokumentÛw zakoÒczonych b≥Ídem.</returns>
	private async Task<(int ProcessedCount, int FailedCount)> ProcessDocumentsAsync(
		ImportJob importJob,
		DataSource dataSource,
		IReadOnlyList<SourceDocument> documents,
		IReadOnlyList<SourceDocumentData> fetchedDocuments,
		RagSetting settings,
		CancellationToken cancellationToken)
	{
		int processedCount = 0;
		int failedCount = 0;

		foreach (var sourceDoc in documents)
		{
			// Przerywamy pÍtlÍ przy øπdaniu anulowania ñ zadanie zostanie sfinalizowane z dotychczasowymi wynikami
			if (cancellationToken.IsCancellationRequested)
				break;

			// Tworzymy wpis úledzπcy postÍp przetwarzania tego konkretnego dokumentu
			var jobItem = new ImportJobItem
			{
				ImportJobId = importJob.Id,
				SourceDocumentId = sourceDoc.Id,
				ExternalId = sourceDoc.ExternalId,
				Status = (int)ImportJobItemStatus.Processing,
				CreatedAt = DateTime.UtcNow,
				CreatedBy = "system"
			};
			await _importJobs.AddItemAsync(jobItem, cancellationToken);
			await _importJobs.SaveChangesAsync(cancellationToken);

			var result = await ProcessSingleDocumentAsync(
				sourceDoc, jobItem, importJob.Id, dataSource, fetchedDocuments, settings, cancellationToken);

			// Dokumenty pominiÍte (brak treúci/fragmentÛw) nie wp≥ywajπ na liczniki
			if (result == DocumentProcessResult.Processed) processedCount++;
			else if (result == DocumentProcessResult.Failed) failedCount++;
		}

		return (processedCount, failedCount);
	}

	/// <summary>
	/// Wykonuje pe≥ny cykl przetwarzania pojedynczego dokumentu:
	/// pobranie treúci õ chunking õ generowanie embeddingÛw õ budowanie dokumentÛw wyszukiwania õ indeksowanie.
	/// W przypadku b≥Ídu aktualizuje statusy dokumentu i uploadu, a nastÍpnie zwraca
	/// <see cref="DocumentProcessResult.Failed"/> zamiast propagowaÊ wyjπtek.
	/// </summary>
	/// <param name="sourceDoc">Dokument ürÛd≥owy do przetworzenia.</param>
	/// <param name="jobItem">Wpis zadania úledzπcy postÍp tego dokumentu.</param>
	/// <param name="jobId">Identyfikator nadrzÍdnego zadania importu (do logowania).</param>
	/// <param name="dataSource">èrÛd≥o danych okreúlajπce typ importu.</param>
	/// <param name="fetchedDocuments">Dane pobrane ze ürÛd≥a (treúÊ dla ürÛde≥ innych niø Manual).</param>
	/// <param name="settings">Ustawienia RAG (chunking, indeks, model embeddingÛw).</param>
	/// <param name="cancellationToken">Token anulowania operacji asynchronicznej.</param>
	/// <returns>Wynik przetwarzania: <c>Processed</c>, <c>Skipped</c> lub <c>Failed</c>.</returns>
	private async Task<DocumentProcessResult> ProcessSingleDocumentAsync(
		SourceDocument sourceDoc,
		ImportJobItem jobItem,
		int jobId,
		DataSource dataSource,
		IReadOnlyList<SourceDocumentData> fetchedDocuments,
		RagSetting settings,
		CancellationToken cancellationToken)
	{
		var itemStopwatch = System.Diagnostics.Stopwatch.StartNew();
		var isManual = dataSource.DataSourceType?.Name == "Manual";

		try
		{
			// --- Krok 1: Oznaczenie dokumentu jako aktywnie indeksowany ---
			sourceDoc.Status = (int)SourceDocumentStatus.Indexing;
			await _sourceDocuments.UpdateAsync(sourceDoc, cancellationToken);
			await _importJobs.SaveChangesAsync(cancellationToken);

			// Dla ürÛd≥a Manual synchronizujemy teø status powiπzanego uploadu
			if (isManual)
				await SyncUploadStatusAsync(sourceDoc.ExternalId, Core.Enums.DocumentUploadStatus.Indexing, cancellationToken);

			// --- Krok 2: Pobranie treúci dokumentu ---
			var content = await GetDocumentContentAsync(sourceDoc, dataSource, fetchedDocuments, cancellationToken);

			if (string.IsNullOrWhiteSpace(content))
			{
				_logger.LogWarning(
					(await LogMessages.ResourceManager.ForCulture(_logLocalization, cancellationToken))[nameof(LogMessages.Import_DocumentSkippedNoContent)],
					sourceDoc.Id, sourceDoc.ExternalId);

				// Brak treúci ñ pomijamy dokument i przywracamy status Pending
				itemStopwatch.Stop();
				jobItem.Status = (int)ImportJobItemStatus.Skipped;
				jobItem.ProcessingTimeMs = (int)itemStopwatch.ElapsedMilliseconds;
				sourceDoc.Status = (int)SourceDocumentStatus.Pending;
				await _importJobs.UpdateItemAsync(jobItem, cancellationToken);
				await _sourceDocuments.UpdateAsync(sourceDoc, cancellationToken);
				await _importJobs.SaveChangesAsync(cancellationToken);
				return DocumentProcessResult.Skipped;
			}

			// --- Krok 3: Podzia≥ treúci na fragmenty (chunking) ---
			var chunks = _chunker.Chunk(
				content,
				sourceDoc.Id.ToString(),
				settings.ChunkSize,
				settings.ChunkOverlap,
				sourceDoc.Title);

			if (chunks.Count == 0)
			{
				// Chunker nie wyprodukowa≥ øadnych fragmentÛw ñ pomijamy
				itemStopwatch.Stop();
				jobItem.Status = (int)ImportJobItemStatus.Skipped;
				jobItem.ProcessingTimeMs = (int)itemStopwatch.ElapsedMilliseconds;
				sourceDoc.Status = (int)SourceDocumentStatus.Pending;
				await _importJobs.UpdateItemAsync(jobItem, cancellationToken);
				await _sourceDocuments.UpdateAsync(sourceDoc, cancellationToken);
				await _importJobs.SaveChangesAsync(cancellationToken);
				return DocumentProcessResult.Skipped;
			}

			// --- Krok 4: Generowanie embeddingÛw dla wszystkich fragmentÛw w jednej paczce ---
			var chunkTexts = chunks.Select(c => c.Content).ToList();
			var embeddingResult = await _embeddingService.GenerateEmbeddingsBatchAsync(
				chunkTexts, settings.EmbeddingModel.Name, cancellationToken);

			if (embeddingResult.IsFailure)
				throw new InvalidOperationException(_errLocalizer[nameof(ErrorMessages.Import_EmbeddingGenerationFailed), embeddingResult.Error.Message]);

			var vectors = embeddingResult.Value;

			// --- Krok 5: Budowanie dokumentÛw gotowych do zaindeksowania w Azure AI Search ---
			var searchDocuments = new List<SearchDocument>();
			for (int i = 0; i < chunks.Count; i++)
			{
				searchDocuments.Add(new SearchDocument
				{
					Id = $"{sourceDoc.Id}_{i}",   // unikalny klucz: documentId_chunkIndex
					SourceDocumentId = sourceDoc.Id.ToString(),
					Title = sourceDoc.Title,
					Content = chunks[i].Content,
					ContentVector = i < vectors.Count ? vectors[i] : null,
					Category = sourceDoc.Category,
					SourceType = dataSource.DataSourceType?.Name ?? string.Empty,
					Language = sourceDoc.Language,
					Tags = sourceDoc.Tags,
					ChunkIndex = i,
					UpdatedAt = DateTime.UtcNow,
					IsActive = true
				});
			}

			// --- Krok 6: Wsadowe indeksowanie w Azure AI Search ---
			var indexResult = await _searchService.IndexDocumentsBatchAsync(
				searchDocuments, settings.SearchIndex?.Name ?? string.Empty, cancellationToken);

			if (indexResult.IsFailure)
				throw new InvalidOperationException(_errLocalizer[nameof(ErrorMessages.Import_SearchIndexingFailed), indexResult.Error.Message]);

			// --- Krok 7: Aktualizacja statusÛw po pomyúlnym zaindeksowaniu ---
			sourceDoc.Status = (int)SourceDocumentStatus.Indexed;
			sourceDoc.ChunkCount = chunks.Count;
			sourceDoc.LastIndexedAt = DateTime.UtcNow;
			await _sourceDocuments.UpdateAsync(sourceDoc, cancellationToken);

			itemStopwatch.Stop();
			jobItem.Status = (int)ImportJobItemStatus.Completed;
			jobItem.ProcessingTimeMs = (int)itemStopwatch.ElapsedMilliseconds;
			await _importJobs.UpdateItemAsync(jobItem, cancellationToken);
			await _importJobs.SaveChangesAsync(cancellationToken);

			// Dla ürÛd≥a Manual oznaczamy upload jako zaindeksowany
			if (isManual)
				await SyncUploadStatusAsync(sourceDoc.ExternalId, Core.Enums.DocumentUploadStatus.Indexed, cancellationToken);

			_logger.LogInformation(
				(await LogMessages.ResourceManager.ForCulture(_logLocalization, cancellationToken))[nameof(LogMessages.Import_DocumentIndexed)],
				sourceDoc.Id, chunks.Count, jobId);

			return DocumentProcessResult.Processed;
		}
		catch (Exception ex)
		{
			_logger.LogError(ex,
				(await LogMessages.ResourceManager.ForCulture(_logLocalization, cancellationToken))[nameof(LogMessages.Import_DocumentFailed)],
				sourceDoc.Id, jobId);

			// Aktualizacja statusÛw dokumentu i wpisu zadania po b≥Ídzie
			sourceDoc.Status = (int)SourceDocumentStatus.Failed;
			await _sourceDocuments.UpdateAsync(sourceDoc, cancellationToken);

			itemStopwatch.Stop();
			jobItem.Status = (int)ImportJobItemStatus.Failed;
			jobItem.ErrorMessage = ex.Message;
			jobItem.ProcessingTimeMs = (int)itemStopwatch.ElapsedMilliseconds;
			await _importJobs.UpdateItemAsync(jobItem, cancellationToken);
			await _importJobs.SaveChangesAsync(cancellationToken);

			// Dla ürÛd≥a Manual oznaczamy upload jako nieudany
			if (isManual)
				await SyncUploadStatusAsync(sourceDoc.ExternalId, Core.Enums.DocumentUploadStatus.IndexFailed, cancellationToken);

			return DocumentProcessResult.Failed;
		}
	}

	/// <summary>
	/// Pobiera treúÊ dokumentu w zaleønoúci od typu ürÛd≥a danych.
	/// <para>
	/// Dla ürÛd≥a <c>Manual</c> odczytuje pole <c>RawContent</c> z powiπzanego
	/// <see cref="Core.Entities.DocumentUpload"/> (ExternalId dokumentu to Id uploadu).
	/// Dla pozosta≥ych typÛw zwraca pole <c>Content</c> z pobranych danych zewnÍtrznych.
	/// </para>
	/// </summary>
	/// <param name="sourceDoc">Dokument ürÛd≥owy, dla ktÛrego pobierana jest treúÊ.</param>
	/// <param name="dataSource">èrÛd≥o danych okreúlajπce sposÛb odczytu treúci.</param>
	/// <param name="fetchedDocuments">Dane pobrane ze ürÛd≥a zewnÍtrznego (dla typÛw innych niø Manual).</param>
	/// <param name="cancellationToken">Token anulowania operacji asynchronicznej.</param>
	/// <returns>TreúÊ dokumentu lub <see cref="string.Empty"/> gdy treúÊ jest niedostÍpna.</returns>
	private async Task<string> GetDocumentContentAsync(
		SourceDocument sourceDoc,
		DataSource dataSource,
		IReadOnlyList<SourceDocumentData> fetchedDocuments,
		CancellationToken cancellationToken)
	{
		if (dataSource.DataSourceType?.Name == "Manual")
		{
			// ExternalId dla ürÛd≥a Manual to Id rekordu DocumentUpload
			if (int.TryParse(sourceDoc.ExternalId, out var uploadId))
			{
				var upload = await _documentUploads.GetByIdAsync(uploadId, cancellationToken);
				return upload?.RawContent ?? string.Empty;
			}
			return string.Empty;
		}

		// Dla ürÛde≥ zewnÍtrznych dopasowujemy po ExternalId do danych pobranych przez importer
		var fetchedDoc = fetchedDocuments.FirstOrDefault(f => f.ExternalId == sourceDoc.ExternalId);
		return fetchedDoc?.Content ?? string.Empty;
	}

	/// <summary>
	/// Synchronizuje status powiπzanego rekordu <see cref="Core.Entities.DocumentUpload"/>
	/// z aktualnym etapem przetwarzania dokumentu.
	/// Wywo≥anie jest ignorowane gdy <paramref name="externalId"/> nie jest prawid≥owym identyfikatorem
	/// lub rekord uploadu nie istnieje.
	/// </summary>
	/// <param name="externalId">WartoúÊ ExternalId dokumentu ürÛd≥owego (oczekiwany format: liczba ca≥kowita = Id uploadu).</param>
	/// <param name="status">Nowy status do ustawienia na rekordzie <see cref="Core.Entities.DocumentUpload"/>.</param>
	/// <param name="cancellationToken">Token anulowania operacji asynchronicznej.</param>
	private async Task SyncUploadStatusAsync(
		string externalId,
		Core.Enums.DocumentUploadStatus status,
		CancellationToken cancellationToken)
	{
		// Jeúli ExternalId nie jest liczbπ, nie ma powiπzanego uploadu ñ nic nie robimy
		if (!int.TryParse(externalId, out var uploadId))
			return;

		var upload = await _documentUploads.GetByIdAsync(uploadId, cancellationToken);
		if (upload is null)
			return;

		upload.Status = (int)status;
		await _documentUploads.UpdateAsync(upload, cancellationToken);
		await _documentUploads.SaveChangesAsync(cancellationToken);
	}

	/// <summary>
	/// Wyznacza koÒcowy status zadania importu na podstawie liczby przetworzonych
	/// i nieudanych dokumentÛw, zapisuje wyniki i emituje log podsumowujπcy.
	/// <list type="bullet">
	///   <item><description><see cref="ImportJobStatus.Completed"/> ñ brak b≥ÍdÛw.</description></item>
	///   <item><description><see cref="ImportJobStatus.PartiallyCompleted"/> ñ czÍúÊ dokumentÛw zakoÒczona b≥Ídem.</description></item>
	///   <item><description><see cref="ImportJobStatus.Failed"/> ñ wszystkie dokumenty zakoÒczone b≥Ídem.</description></item>
	/// </list>
	/// </summary>
	/// <param name="importJob">Zadanie importu do sfinalizowania.</param>
	/// <param name="processedCount">Liczba pomyúlnie zaindeksowanych dokumentÛw.</param>
	/// <param name="failedCount">Liczba dokumentÛw zakoÒczonych b≥Ídem.</param>
	/// <param name="cancellationToken">Token anulowania operacji asynchronicznej.</param>
	private async Task FinalizeJobAsync(
		ImportJob importJob,
		int processedCount,
		int failedCount,
		CancellationToken cancellationToken)
	{
		importJob.ProcessedItems = processedCount;
		importJob.FailedItems = failedCount;
		importJob.CompletedAt = DateTime.UtcNow;

		// Wyznaczamy koÒcowy status na podstawie proporcji sukcesÛw do b≥ÍdÛw
		importJob.Status = failedCount == 0
			? (int)ImportJobStatus.Completed
			: (processedCount > 0 ? (int)ImportJobStatus.PartiallyCompleted : (int)ImportJobStatus.Failed);

		await _importJobs.UpdateAsync(importJob, cancellationToken);
		await _importJobs.SaveChangesAsync(cancellationToken);

		_logger.LogInformation(
			(await LogMessages.ResourceManager.ForCulture(_logLocalization, cancellationToken))[nameof(LogMessages.Import_JobCompleted)],
			importJob.Id, processedCount, failedCount, importJob.Status);
	}

	// -------------------------------------------------------------------------
	// Metody publiczne (IDocumentImporter)
	// -------------------------------------------------------------------------

	/// <summary>
	/// Uruchamia proces importu dokumentÛw dla wskazanego ürÛd≥a danych.
	/// Pobiera dokumenty, dzieli je na fragmenty, generuje embeddingi i indeksuje w Azure AI Search.
	/// </summary>
	/// <param name="dataSourceId">Identyfikator ürÛd≥a danych, z ktÛrego majπ byÊ zaimportowane dokumenty.</param>
	/// <param name="existingJobId">Opcjonalny identyfikator istniejπcego zadania importu w stanie oczekujπcym (Pending). Jeúli podany, zadanie zostanie wznowione zamiast tworzyÊ nowe.</param>
	/// <param name="cancellationToken">Token anulowania operacji asynchronicznej.</param>
	/// <returns>Wynik operacji zawierajπcy ukoÒczone zadanie importu lub b≥πd.</returns>
	public async Task<Result<ImportJob>> ImportAsync(
		int dataSourceId,
		int? existingJobId = null,
		CancellationToken cancellationToken = default)
	{
		// Walidacja wejúcia ñ ürÛd≥o danych i ustawienia RAG muszπ istnieÊ przed startem
		var dataSource = await _dataSources.GetByIdAsync(dataSourceId, cancellationToken);
		if (dataSource is null)
			return Result.Failure<ImportJob>(Error.NotFound(nameof(DataSource), dataSourceId));

		var settings = await _ragSettings.GetDefaultAsync(cancellationToken);
		if (settings is null)
			return Result.Failure<ImportJob>(Error.NotFound("RagSettings", "default"));

		// Inicjalizacja lub wznowienie zadania importu
		var jobResult = await InitializeImportJobAsync(dataSourceId, existingJobId, cancellationToken);
		if (jobResult.IsFailure)
			return Result.Failure<ImportJob>(jobResult.Error);

		var importJob = jobResult.Value;

		_logger.LogInformation(
			(await LogMessages.ResourceManager.ForCulture(_logLocalization, cancellationToken))[nameof(LogMessages.Import_JobStarted)],
			importJob.Id, dataSourceId, dataSource.Name);

		try
		{
			// Pobranie dokumentÛw ze ürÛd≥a zewnÍtrznego przez odpowiedni importer
			var importer = _importerFactory.GetImporter(dataSource.DataSourceType?.Name ?? string.Empty);
			var fetchResult = await importer.FetchDocumentsAsync(dataSource, cancellationToken);

			if (fetchResult.IsFailure)
			{
				// B≥πd pobierania ñ oznaczamy zadanie jako nieudane i koÒczymy
				importJob.Status = (int)ImportJobStatus.Failed;
				importJob.ErrorMessage = fetchResult.Error.Message;
				importJob.CompletedAt = DateTime.UtcNow;
				await _importJobs.UpdateAsync(importJob, cancellationToken);
				await _importJobs.SaveChangesAsync(cancellationToken);
				return Result.Failure<ImportJob>(fetchResult.Error);
			}

			var fetchedDocuments = fetchResult.Value;

			// Wyznaczenie finalnej listy dokumentÛw do przetworzenia (zaleøy od typu ürÛd≥a)
			var documentsToProcess = await ResolveDocumentsToProcessAsync(
				dataSource, fetchedDocuments, cancellationToken);

			// Aktualizacja licznika ca≥kowitej liczby elementÛw zadania
			importJob.TotalItems = documentsToProcess.Count;
			await _importJobs.UpdateAsync(importJob, cancellationToken);
			await _importJobs.SaveChangesAsync(cancellationToken);

			// Przetwarzanie wszystkich dokumentÛw (chunking, embeddingi, indeksowanie)
			var (processedCount, failedCount) = await ProcessDocumentsAsync(
				importJob, dataSource, documentsToProcess, fetchedDocuments, settings, cancellationToken);

			// Zapisanie koÒcowego statusu zadania
			await FinalizeJobAsync(importJob, processedCount, failedCount, cancellationToken);

			return Result<ImportJob>.Success(importJob);
		}
		catch (Exception ex)
		{
			// Nieobs≥uøony wyjπtek ñ oznaczamy zadanie jako nieudane
			_logger.LogError(ex, (await LogMessages.ResourceManager.ForCulture(_logLocalization, cancellationToken))[nameof(LogMessages.Import_JobFailed)], importJob.Id);

			importJob.Status = (int)ImportJobStatus.Failed;
			importJob.ErrorMessage = ex.Message;
			importJob.CompletedAt = DateTime.UtcNow;
			await _importJobs.UpdateAsync(importJob, cancellationToken);
			await _importJobs.SaveChangesAsync(cancellationToken);

			return Result.Failure<ImportJob>(Error.ExternalServiceError("ImportOrchestrator", ex.Message));
		}
	}

	/// <summary>
	/// Oznacza dokument ürÛd≥owy jako oczekujπcy na ponowne zaindeksowanie.
	/// </summary>
	/// <param name="sourceDocumentId">Identyfikator dokumentu ürÛd≥owego do ponownego zaindeksowania.</param>
	/// <param name="cancellationToken">Token anulowania operacji asynchronicznej.</param>
	/// <returns>Wynik operacji wskazujπcy powodzenie lub b≥πd (np. gdy dokument nie istnieje).</returns>
	public async Task<Result> ReIndexDocumentAsync(
		int sourceDocumentId,
		CancellationToken cancellationToken = default)
	{
		var sourceDoc = await _sourceDocuments.GetByIdAsync(sourceDocumentId, cancellationToken);
		if (sourceDoc is null)
			return Result.Failure(Error.NotFound(nameof(SourceDocument), sourceDocumentId));

		sourceDoc.Status = (int)SourceDocumentStatus.Pending;
		await _sourceDocuments.UpdateAsync(sourceDoc, cancellationToken);
		await _importJobs.SaveChangesAsync(cancellationToken);

		return Result.Success();
	}

	/// <summary>
	/// Usuwa wszystkie fragmenty (chunki) dokumentu z indeksu Azure AI Search
	/// oraz resetuje status dokumentu ürÛd≥owego do stanu oczekujπcego.
	/// </summary>
	/// <param name="sourceDocumentId">Identyfikator dokumentu ürÛd≥owego, ktÛrego dane majπ zostaÊ usuniÍte z indeksu.</param>
	/// <param name="cancellationToken">Token anulowania operacji asynchronicznej.</param>
	/// <returns>Wynik operacji wskazujπcy powodzenie lub b≥πd (np. gdy dokument nie istnieje).</returns>
	public async Task<Result> DeleteFromIndexAsync(
		int sourceDocumentId,
		CancellationToken cancellationToken = default)
	{
		var sourceDoc = await _sourceDocuments.GetByIdAsync(sourceDocumentId, cancellationToken);
		if (sourceDoc is null)
			return Result.Failure(Error.NotFound(nameof(SourceDocument), sourceDocumentId));

		var settings = await _ragSettings.GetDefaultAsync(cancellationToken);
		if (settings is null)
			return Result.Failure(Error.NotFound("RagSettings", "default"));

		// Delete all chunks for this document from the search index
		for (int i = 0; i < sourceDoc.ChunkCount; i++)
		{
			var docId = $"{sourceDocumentId}_{i}";
			await _searchService.DeleteDocumentAsync(docId, settings.SearchIndex?.Name ?? string.Empty, cancellationToken);
		}

		sourceDoc.Status = (int)SourceDocumentStatus.Pending;
		sourceDoc.ChunkCount = 0;
		sourceDoc.LastIndexedAt = null;
		await _sourceDocuments.UpdateAsync(sourceDoc, cancellationToken);
		await _importJobs.SaveChangesAsync(cancellationToken);

		return Result.Success();
	}

	/// <summary>
	/// Anuluje zadanie importu, jeúli nie zosta≥o jeszcze zakoÒczone.
	/// </summary>
	/// <param name="importJobId">Identyfikator zadania importu do anulowania.</param>
	/// <param name="cancellationToken">Token anulowania operacji asynchronicznej.</param>
	/// <returns>Wynik operacji wskazujπcy powodzenie lub b≥πd (np. gdy zadanie nie istnieje lub jest juø w stanie koÒcowym).</returns>
	public async Task<Result> CancelJobAsync(
		int importJobId,
		CancellationToken cancellationToken = default)
	{
		var job = await _importJobs.GetByIdAsync(importJobId, cancellationToken);
		if (job is null)
			return Result.Failure(Error.NotFound(nameof(ImportJob), importJobId));

		if (job.IsCompleted)
			return Result.Failure(Error.ValidationFailed(_errLocalizer[nameof(ErrorMessages.Import_JobAlreadyInTerminalState), importJobId, job.Status]));

		job.Status = (int)ImportJobStatus.Cancelled;
		job.CompletedAt = DateTime.UtcNow;
		await _importJobs.UpdateAsync(job, cancellationToken);
		await _importJobs.SaveChangesAsync(cancellationToken);

		return Result.Success();
	}
}
