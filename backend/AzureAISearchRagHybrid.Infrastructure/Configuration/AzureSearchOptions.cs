using System.ComponentModel.DataAnnotations;

namespace AzureAISearchRagHybrid.Infrastructure.Configuration;

/// <summary>
/// Opcje konfiguracyjne dla usługi Azure AI Search.
/// Sekcja konfiguracyjna: <c>AzureAISearch</c>.
/// </summary>
public class AzureSearchOptions
{
	/// <summary>Nazwa sekcji konfiguracyjnej w pliku appsettings.json.</summary>
	public const string SectionName = "AzureAISearch";

	/// <summary>Adres URL punktu końcowego usługi Azure AI Search (np. <c>https://&lt;nazwa&gt;.search.windows.net</c>).</summary>
	[Required] public string Endpoint { get; set; } = string.Empty;

	/// <summary>Klucz API do uwierzytelniania żądań w usłudze Azure AI Search.</summary>
	[Required] public string ApiKey { get; set; } = string.Empty;

	/// <summary>Maksymalna liczba dokumentów wysyłanych w jednym wsadzie podczas indeksowania.</summary>
	public int MaxBatchSize { get; set; }
}
