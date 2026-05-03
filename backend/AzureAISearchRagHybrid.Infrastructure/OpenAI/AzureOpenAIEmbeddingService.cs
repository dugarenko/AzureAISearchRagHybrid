using Azure.AI.OpenAI;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using AzureAISearchRagHybrid.Localization;
using AzureAISearchRagHybrid.Localization.Resources;
using AzureAISearchRagHybrid.Localization.Services;
using Microsoft.Extensions.Logging;

namespace AzureAISearchRagHybrid.Infrastructure.OpenAI;

/// <summary>
/// Implementacja serwisu embeddingów wektorowych oparta o Azure OpenAI.
/// <para>
/// Odpowiedzialności:
/// <list type="number">
///   <item>Generowanie pojedynczego embeddingu dla tekstu (<see cref="GenerateEmbeddingAsync"/>).</item>
///   <item>Generowanie wsadowe embeddingów dla wielu tekstów jednocześnie (<see cref="GenerateEmbeddingsBatchAsync"/>).</item>
///   <item>Obsługa błędów zewnętrznego API z pełnym logowaniem i zwrotem <see cref="Result{T}"/> zamiast wyjątków.</item>
/// </list>
/// </para>
/// </summary>
public class AzureOpenAIEmbeddingService : IEmbeddingService
{
	/// <summary>Klient Azure OpenAI — punkt wejścia do wszystkich operacji API (embeddingi, czat).</summary>
	private readonly AzureOpenAIClient _client;

	/// <summary>Logger strukturalny dla tej klasy.</summary>
	private readonly ILogger<AzureOpenAIEmbeddingService> _logger;

	/// <summary>Serwis lokalizacji komunikatów logów — umożliwia logowanie w skonfigurowanym języku środowiska.</summary>
	private readonly ILogLocalizationService _logLocalization;

	/// <summary>
	/// Inicjalizuje serwis embeddingów, wstrzykując wszystkie wymagane zależności.
	/// </summary>
	/// <param name="client">Klient Azure OpenAI.</param>
	/// <param name="logger">Logger strukturalny.</param>
	/// <param name="logLocalization">Serwis lokalizacji komunikatów logów.</param>
	public AzureOpenAIEmbeddingService(
		AzureOpenAIClient client,
		ILogger<AzureOpenAIEmbeddingService> logger,
		ILogLocalizationService logLocalization)
	{
		_client = client;
		_logger = logger;
		_logLocalization = logLocalization;
	}

	/// <summary>
	/// Generuje embedding wektorowy dla pojedynczego tekstu.
	/// </summary>
	/// <param name="text">Tekst wejściowy do zwektoryzowania.</param>
	/// <param name="deploymentName">Nazwa deployment modelu Azure OpenAI.</param>
	/// <param name="cancellationToken">Token anulowania operacji asynchronicznej.</param>
	/// <returns>
	/// <see cref="Result{T}"/> z tablicą <c>float[]</c> reprezentującą wektor embeddingu,
	/// lub błąd <c>ExternalServiceError</c> w przypadku awarii Azure OpenAI API.
	/// </returns>
	public async Task<Result<float[]>> GenerateEmbeddingAsync(
		string text,
		string deploymentName,
		CancellationToken cancellationToken = default)
	{
		try
		{
			var embeddingClient = _client.GetEmbeddingClient(deploymentName);
			var response = await embeddingClient.GenerateEmbeddingAsync(text, cancellationToken: cancellationToken);
			var vector = response.Value.ToFloats().ToArray();

			_logger.LogDebug(
				(await LogMessages.ResourceManager.ForCulture(_logLocalization, cancellationToken))[nameof(LogMessages.Embedding_Generated)],
				vector.Length, text.Length);

			return Result<float[]>.Success(vector);
		}
		catch (Exception ex)
		{
			// Błędy zewnętrznego API są przechwytywane i mapowane na Result.Failure,
			// aby nie propagować wyjątków przez warstwy aplikacji
			_logger.LogError(ex, (await LogMessages.ResourceManager.ForCulture(_logLocalization, cancellationToken))[nameof(LogMessages.Embedding_Failed)], text.Length);
			return Result.Failure<float[]>(
				Error.ExternalServiceError("OpenAI.Embedding", ex.Message));
		}
	}

	/// <summary>
	/// Generuje embeddingi wektorowe dla wielu tekstów w jednym wywołaniu API (batch).
	/// Wyniki są sortowane według oryginalnej kolejności tekstów wejściowych.
	/// </summary>
	/// <param name="texts">Lista tekstów wejściowych do zwektoryzowania.</param>
	/// <param name="deploymentName">Nazwa deployment modelu Azure OpenAI.</param>
	/// <param name="cancellationToken">Token anulowania operacji asynchronicznej.</param>
	/// <returns>
	/// <see cref="Result{T}"/> z listą tablic <c>float[]</c> — jeden wektor na każdy tekst wejściowy,
	/// w tej samej kolejności co dane wejściowe. Pusta lista wejściowa zwraca sukces z pustą listą wynikową.
	/// W przypadku awarii API zwraca błąd <c>ExternalServiceError</c>.
	/// </returns>
	public async Task<Result<IReadOnlyList<float[]>>> GenerateEmbeddingsBatchAsync(
		IReadOnlyList<string> texts,
		string deploymentName,
		CancellationToken cancellationToken = default)
	{
		// Szybka ścieżka — unikamy zbędnego wywołania API dla pustej listy
		if (texts.Count == 0)
			return Result.Success<IReadOnlyList<float[]>>(Array.Empty<float[]>());

		try
		{
			var embeddingClient = _client.GetEmbeddingClient(deploymentName);
			var inputs = texts.ToList();
			var response = await embeddingClient.GenerateEmbeddingsAsync(inputs, cancellationToken: cancellationToken);

			// Azure OpenAI API może zwrócić wyniki w dowolnej kolejności —
			// sortowanie po Index gwarantuje zgodność z kolejnością tekstów wejściowych
			var vectors = response.Value
				.OrderBy(e => e.Index)
				.Select(e => e.ToFloats().ToArray())
				.ToList();

			_logger.LogDebug(
				(await LogMessages.ResourceManager.ForCulture(_logLocalization, cancellationToken))[nameof(LogMessages.EmbeddingBatch_Generated)],
				vectors.Count);

			return Result.Success<IReadOnlyList<float[]>>(vectors);
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, (await LogMessages.ResourceManager.ForCulture(_logLocalization, cancellationToken))[nameof(LogMessages.EmbeddingBatch_Failed)], texts.Count);
			return Result.Failure<IReadOnlyList<float[]>>(
				Error.ExternalServiceError("OpenAI.EmbeddingBatch", ex.Message));
		}
	}
}
