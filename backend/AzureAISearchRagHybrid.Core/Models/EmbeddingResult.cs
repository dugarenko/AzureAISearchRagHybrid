namespace AzureAISearchRagHybrid.Core.Models;

/// <summary>
/// Reprezentuje wynik generowania osadzenia (embedding) dla tekstu wejściowego.
/// </summary>
public class EmbeddingResult
{
	/// <summary>
	/// Gęste reprezentacja wektorowa tekstu wejściowego.
	/// </summary>
	public float[] Vector { get; set; } = Array.Empty<float>();

	/// <summary>
	/// Tekst wejściowy, który został osadzony.
	/// </summary>
	public string InputText { get; set; } = string.Empty;

	/// <summary>
	/// Wymiarowość wektora osadzenia.
	/// </summary>
	public int Dimensions => Vector.Length;

	/// <summary>
	/// Model użyty do wygenerowania osadzenia (np. "text-embedding-ada-002").
	/// </summary>
	public string? ModelId { get; set; }

	/// <summary>
	/// Liczba tokenów tekstu wejściowego (zgodnie z raportem usługi osadzania).
	/// </summary>
	public int? TokensUsed { get; set; }
}
