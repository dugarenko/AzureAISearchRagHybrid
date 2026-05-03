using AzureAISearchRagHybrid.Core.Interfaces.Services;
using AzureAISearchRagHybrid.Core.Models;

namespace AzureAISearchRagHybrid.Infrastructure.Import;

/// <summary>
/// Implementacja serwisu podziału tekstu na fragmenty (chunki) gotowe do zaindeksowania.
/// Działa na poziomie znaków z obsługą nakładania (overlap) i unikaniem cięcia słów.
/// </summary>
public class DocumentChunker : IDocumentChunker
{
	/// <summary>
	/// Dzieli tekst na fragmenty o zadanej maksymalnej długości z opcjonalnym nakładaniem.
	/// Jeśli tekst jest krótszy niż <paramref name="chunkSize"/>, zwraca jeden fragment.
	/// Cięcia są cofane do ostatniej spacji, aby uniknąć dzielenia słów.
	/// </summary>
	/// <param name="text">Tekst do podziału.</param>
	/// <param name="sourceDocumentId">Identyfikator dokumentu źródłowego powiązanego z fragmentami.</param>
	/// <param name="chunkSize">Maksymalna liczba znaków w jednym fragmencie.</param>
	/// <param name="chunkOverlap">Liczba znaków nakładania między kolejnymi fragmentami.</param>
	/// <param name="documentTitle">Opcjonalny tytuł dokumentu, propagowany do każdego fragmentu.</param>
	/// <returns>Lista fragmentów dokumentu.</returns>
	public IReadOnlyList<DocumentChunk> Chunk(
		string text,
		string sourceDocumentId,
		int chunkSize,
		int chunkOverlap,
		string? documentTitle = null)
	{
		if (string.IsNullOrWhiteSpace(text))
			return [];

		if (text.Length <= chunkSize)
		{
			return
			[
				new DocumentChunk
				{
					Index = 0,
					Content = text.Trim(),
					StartOffset = 0,
					EndOffset = text.Length,
					TokenCount = EstimateTokenCount(text),
					SourceDocumentId = sourceDocumentId,
					DocumentTitle = documentTitle
				}
			];
		}

		var chunks = new List<DocumentChunk>();
		int index = 0;
		int chunkIndex = 0;

		while (index < text.Length)
		{
			int end = Math.Min(index + chunkSize, text.Length);

			// Don't cut in the middle of a word - back up to last space
			if (end < text.Length)
			{
				int lookBack = Math.Min(end - index, 50);
				int lastSpace = text.LastIndexOf(' ', end, lookBack);
				if (lastSpace > index)
					end = lastSpace;
			}

			var content = text[index..end].Trim();

			if (!string.IsNullOrWhiteSpace(content))
			{
				chunks.Add(new DocumentChunk
				{
					Index = chunkIndex++,
					Content = content,
					StartOffset = index,
					EndOffset = end,
					TokenCount = EstimateTokenCount(content),
					SourceDocumentId = sourceDocumentId,
					DocumentTitle = documentTitle
				});
			}

			// Advance with overlap
			int next = end - chunkOverlap;
			if (next <= index)
				next = end;

			if (next >= text.Length)
				break;

			index = next;
		}

		return chunks.AsReadOnly();
	}

	/// <summary>
	/// Szacuje liczbę tokenów w podanym tekście przy użyciu przybliżenia ~4 znaki na token.
	/// </summary>
	/// <param name="text">Tekst do szacowania.</param>
	/// <returns>Przybliżona liczba tokenów.</returns>
	public int EstimateTokenCount(string text)
	{
		// Rough approximation: ~4 characters per token (common heuristic)
		if (string.IsNullOrEmpty(text))
			return 0;

		return (int)Math.Ceiling(text.Length / 4.0);
	}
}
