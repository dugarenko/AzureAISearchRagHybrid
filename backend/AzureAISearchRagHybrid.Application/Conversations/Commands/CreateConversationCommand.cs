using AzureAISearchRagHybrid.Application.Conversations.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Conversations.Commands;

/// <summary>
/// Polecenie tworzenia nowej konwersacji dla zalogowanego użytkownika.
/// </summary>
public sealed record CreateConversationCommand(
	string? Title = null,
	string? SystemPromptOverride = null) : IRequest<Result<ConversationDto>>;
