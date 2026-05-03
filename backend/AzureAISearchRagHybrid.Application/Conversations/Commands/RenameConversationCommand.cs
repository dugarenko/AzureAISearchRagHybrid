using AzureAISearchRagHybrid.Application.Conversations.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Conversations.Commands;

/// <summary>
/// Polecenie zmiany nazwy konwersacji.
/// </summary>
public sealed record RenameConversationCommand(int Id, string Title) : IRequest<Result<ConversationDto>>;
