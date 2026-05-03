using AzureAISearchRagHybrid.Core.Common;

namespace AzureAISearchRagHybrid.Core.Interfaces.Services;

/// <summary>
/// Abstrakcja nad Azure OpenAI Embeddings API.
/// </summary>
public interface IEmbeddingService
{
	/// <summary>
	/// Generuje gęste osadzenie wektorowe dla pojedynczego tekstu wejściowego.
	/// </summary>
	/// <param name="text">Tekst wejściowy do osadzenia.</param>
	/// <param name="deploymentName">Nazwa wdrożenia modelu osadzania.</param>
	/// <param name="cancellationToken">Token anulowania.</param>
	/// <returns>Tablica float reprezentująca wektor osadzenia.</returns>
	Task<Result<float[]>> GenerateEmbeddingAsync(
		string text,
		string deploymentName,
		CancellationToken cancellationToken = default);

	/// <summary>
	/// Generuje osadzenia dla wielu tekstów w jednym wywołaniu API.
	/// Wydajniejsze niż wywoływanie <see cref="GenerateEmbeddingAsync"/> w pętli.
	/// </summary>
	/// <param name="texts">Teksty wejściowe do osadzenia.</param>
	/// <param name="deploymentName">Nazwa wdrożenia modelu osadzania.</param>
	/// <param name="cancellationToken">Token anulowania.</param>
	/// <returns>Uporządkowana lista wektorów osadzeń (w tej samej kolejności co dane wejściowe).</returns>
	Task<Result<IReadOnlyList<float[]>>> GenerateEmbeddingsBatchAsync(
		IReadOnlyList<string> texts,
		string deploymentName,
		CancellationToken cancellationToken = default);
}
