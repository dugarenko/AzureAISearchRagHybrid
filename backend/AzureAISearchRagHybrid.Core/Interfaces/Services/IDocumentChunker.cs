using AzureAISearchRagHybrid.Core.Models;

namespace AzureAISearchRagHybrid.Core.Interfaces.Services;

/// <summary>
/// Dzieli dokumenty na mniejsze fragmenty odpowiednie do osadzenia i indeksowania.
/// </summary>
public interface IDocumentChunker
{
	/// <summary>
	/// Dzieli treść tekstową dokumentu na nakładające się fragmenty.
	/// </summary>
	/// <param name="text">Pełna treść tekstowa dokumentu.</param>
	/// <param name="sourceDocumentId">Identyfikator nadrzędnego dokumentu źródłowego.</param>
	/// <param name="chunkSize">Maksymalny rozmiar fragmentu w tokenach.</param>
	/// <param name="chunkOverlap">Liczba nakładających się tokenów między kolejnymi fragmentami.</param>
	/// <param name="documentTitle">Opcjonalny tytuł dokumentu dziedziczony przez każdy fragment.</param>
	/// <returns>Uporządkowana lista fragmentów dokumentu.</returns>
	IReadOnlyList<DocumentChunk> Chunk(
		string text,
		string sourceDocumentId,
		int chunkSize,
		int chunkOverlap,
		string? documentTitle = null);

	/// <summary>
	/// Szacuje liczbę tokenów dla podanego tekstu za pomocą tokenizera usługi.
	/// </summary>
	int EstimateTokenCount(string text);
}
