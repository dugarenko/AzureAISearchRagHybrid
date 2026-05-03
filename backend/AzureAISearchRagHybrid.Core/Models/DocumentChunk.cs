namespace AzureAISearchRagHybrid.Core.Models;

/// <summary>
/// Reprezentuje fragment tekstu wytworzony podczas dzielenia dokumentu.
/// </summary>
public class DocumentChunk
{
	/// <summary>
	/// Indeks tego fragmentu licząc od zera w obrębie dokumentu źródłowego.
	/// </summary>
	public int Index { get; set; }

	/// <summary>
	/// Tekstowa zawartość fragmentu.
	/// </summary>
	public string Content { get; set; } = string.Empty;

	/// <summary>
	/// Offset znakowy w oryginalnym dokumencie, gdzie fragment się zaczyna.
	/// </summary>
	public int StartOffset { get; set; }

	/// <summary>
	/// Offset znakowy w oryginalnym dokumencie, gdzie fragment się kończy.
	/// </summary>
	public int EndOffset { get; set; }

	/// <summary>
	/// Przybliżona liczba tokenów w tym fragmencie.
	/// </summary>
	public int TokenCount { get; set; }

	/// <summary>
	/// Identyfikator dokumentu źródłowego, do którego należy ten fragment.
	/// </summary>
	public string SourceDocumentId { get; set; } = string.Empty;

	/// <summary>
	/// Tytuł dokumentu źródłowego (dziedziczony dla kontekstu).
	/// </summary>
	public string? DocumentTitle { get; set; }

	/// <summary>
	/// Opcjonalny tytuł nagłówka lub sekcji wyodrębniony ze struktury dokumentu.
	/// </summary>
	public string? SectionTitle { get; set; }

	/// <summary>
	/// Gęsty wektor osadzenia dla tego fragmentu (uzupełniany po wygenerowaniu osadzania).
	/// </summary>
	public float[]? Vector { get; set; }

	public override string ToString() => $"Chunk[{Index}] ({TokenCount} tokens): {Content[..Math.Min(80, Content.Length)]}...";
}
