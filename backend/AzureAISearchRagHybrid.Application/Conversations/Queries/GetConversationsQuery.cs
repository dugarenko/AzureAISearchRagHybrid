using AzureAISearchRagHybrid.Application.Conversations.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Conversations.Queries;

/// <summary>
/// Zapytanie pobierające stronicowaną listę konwersacji zalogowanego użytkownika.
/// </summary>
public sealed record GetConversationsQuery(
	int Page = 1,
	int PageSize = 20) : IRequest<Result<PagedResult<ConversationDto>>>;
