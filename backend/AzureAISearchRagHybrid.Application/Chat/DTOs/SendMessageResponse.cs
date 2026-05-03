namespace AzureAISearchRagHybrid.Application.Chat.DTOs;

/// <summary>
/// Odpowiedź zwracana po wygenerowaniu odpowiedzi asystenta w cyklu RAG.
/// Zawiera treść odpowiedzi, źródła, statystyki tokenów i czas przetwarzania.
/// </summary>
public sealed class SendMessageResponse
{
	public int ConversationId { get; set; }
	public int UserMessageId { get; set; }
	public int AssistantMessageId { get; set; }
	public string Answer { get; set; } = string.Empty;
	public IReadOnlyList<MessageSourceDto> Sources { get; set; } = Array.Empty<MessageSourceDto>();
	public int TokensUsed { get; set; }
	public int ProcessingTimeMs { get; set; }
	public string? ModelId { get; set; }
	public string? FinishReason { get; set; }
}
