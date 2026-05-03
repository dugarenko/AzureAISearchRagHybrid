using AzureAISearchRagHybrid.Application.Chat.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Chat.Commands;

/// <summary>
/// Polecenie wysłania wiadomości przez użytkownika w ramach konwersacji.
/// Wywołuje przepuśtp pelny cykl RAG: wyszukiwanie + generowanie odpowiedzi.
/// </summary>
public sealed record SendMessageCommand(
	int ConversationId,
	string Question,
	string? SearchFilter = null) : IRequest<Result<SendMessageResponse>>;
