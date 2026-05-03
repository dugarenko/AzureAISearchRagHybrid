using AzureAISearchRagHybrid.Core.Entities;

namespace AzureAISearchRagHybrid.Core.Models;

/// <summary>
/// Obiekt żądania przekazywany do orkiestratora RAG do przetworzenia pytania użytkownika.
/// </summary>
public class RagRequest
{
	/// <summary>
	/// Identyfikator trwającej konwersacji. Null dla jednorazowych żądań.
	/// </summary>
	public int? ConversationId { get; set; }

	/// <summary>
	/// Identyfikator użytkownika wysyłającego żądanie.
	/// </summary>
	public int UserId { get; set; }

	/// <summary>
	/// Pytanie użytkownika do przetworzenia.
	/// </summary>
	public string Question { get; set; } = string.Empty;

	/// <summary>
	/// Wcześniejsze tury konwersacji do uwzględnienia jako kontekst (od najstarszej).
	/// </summary>
	public IReadOnlyList<ChatMessage>? ConversationHistory { get; set; }

	/// <summary>
	/// Ustawienia RAG do użycia. Gdy null, stosowane są ustawienia domyślne.
	/// </summary>
	public RagSetting? RagSettings { get; set; }

	/// <summary>
	/// Opcjonalne przesłonięcie szablonu promptu.
	/// </summary>
	public PromptTemplate? PromptTemplate { get; set; }

	/// <summary>
	/// Opcjonalne wyrażenie filtru OData dla Azure AI Search.
	/// </summary>
	public string? SearchFilter { get; set; }
}

/// <summary>
/// Odpowiedź generowana przez orkiestrator RAG.
/// </summary>
public class RagResponse
{
	/// <summary>
	/// Wygenerowana treść odpowiedzi.
	/// </summary>
	public string Answer { get; set; } = string.Empty;

	/// <summary>
	/// Fragmenty dokumentów użyte do ugruntowania odpowiedzi.
	/// </summary>
	public IReadOnlyList<SearchDocument> Sources { get; set; } = Array.Empty<SearchDocument>();

	/// <summary>
	/// Łączna liczba tokenów zużytych podczas tego żądania.
	/// </summary>
	public int TokensUsed { get; set; }

	/// <summary>
	/// Łączny czas ściennego zegara w milisekundach dla całego potoku.
	/// </summary>
	public int ProcessingTimeMs { get; set; }

	/// <summary>
	/// Liczba kandydujących dokumentów pobranych z wyszukiwania przed wybórem top-k.
	/// </summary>
	public int SearchedDocumentsCount { get; set; }

	/// <summary>
	/// Powód zatrzymania generowania (np. "stop", "length").
	/// </summary>
	public string? FinishReason { get; set; }

	/// <summary>
	/// Nazwa wdrożenia modelu, który wygenerował odpowiedź.
	/// </summary>
	public string? ModelId { get; set; }
}

/// <summary>
/// Wewnętrzny obiekt kontekstu składany w trakcie wykonywania potoku RAG.
/// </summary>
public class RagContext
{
	public string OriginalQuestion { get; set; } = string.Empty;
	public float[] QuestionVector { get; set; } = Array.Empty<float>();
	public IReadOnlyList<SearchDocument> RetrievedDocuments { get; set; } = Array.Empty<SearchDocument>();
	public IReadOnlyList<ChatMessage> BuiltMessages { get; set; } = Array.Empty<ChatMessage>();
	public RagSetting? AppliedSettings { get; set; }
	public PromptTemplate? AppliedTemplate { get; set; }
	public DateTime StartedAt { get; set; } = DateTime.UtcNow;
}
