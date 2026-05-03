using AzureAISearchRagHybrid.Application.Conversations.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Conversations.Queries;

/// <summary>
/// Obsługuje zapytanie <see cref="GetConversationsQuery"/>.
/// Zwraca stronicowaną listę konwersacji zalogowanego użytkownika.
/// </summary>
public sealed class GetConversationsQueryHandler
	: IRequestHandler<GetConversationsQuery, Result<PagedResult<ConversationDto>>>
{
	private readonly IConversationRepository _conversations;
	private readonly ICurrentUserService _currentUser;

	public GetConversationsQueryHandler(
		IConversationRepository conversations,
		ICurrentUserService currentUser)
	{
		_conversations = conversations;
		_currentUser = currentUser;
	}

	public async Task<Result<PagedResult<ConversationDto>>> Handle(
		GetConversationsQuery request,
		CancellationToken cancellationToken)
	{
		if (!_currentUser.IsAuthenticated || _currentUser.UserId is null)
			return Result.Failure<PagedResult<ConversationDto>>(Error.Unauthorized);

		var userId = _currentUser.UserId.Value;

		var paged = await _conversations.GetByUserIdAsync(
			userId,
			request.Page,
			request.PageSize,
			cancellationToken);

		var mapped = paged.Map(x => x.ToDto());

		return Result.Success(mapped);
	}
}
