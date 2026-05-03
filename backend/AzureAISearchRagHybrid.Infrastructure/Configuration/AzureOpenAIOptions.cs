using System.ComponentModel.DataAnnotations;

namespace AzureAISearchRagHybrid.Infrastructure.Configuration;

/// <summary>
/// Opcje konfiguracyjne dla usługi Azure OpenAI.
/// Sekcja konfiguracyjna: <c>AzureOpenAI</c>.
/// </summary>
public class AzureOpenAIOptions
{
	/// <summary>Nazwa sekcji konfiguracyjnej w pliku appsettings.json.</summary>
	public const string SectionName = "AzureOpenAI";

	/// <summary>Adres URL punktu końcowego usługi Azure OpenAI (np. <c>https://&lt;nazwa&gt;.openai.azure.com/</c>).</summary>
	[Required] public string Endpoint { get; set; } = string.Empty;

	/// <summary>Klucz API do uwierzytelniania żądań w usłudze Azure OpenAI.</summary>
	[Required] public string ApiKey { get; set; } = string.Empty;
}
