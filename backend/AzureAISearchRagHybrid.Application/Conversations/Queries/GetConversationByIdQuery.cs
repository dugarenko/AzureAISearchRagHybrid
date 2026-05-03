using AzureAISearchRagHybrid.Application.Conversations.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Conversations.Queries;

/// <summary>
/// Zapytanie pobierające szczegóły konwersacji wraz z historią wiadomości.
/// </summary>
public sealed record GetConversationByIdQuery(int ConversationId) : IRequest<Result<ConversationDetailDto>>;
