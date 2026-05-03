using AzureAISearchRagHybrid.Application.Conversations.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Conversations.Queries;

/// <summary>
/// Obsługuje zapytanie <see cref="GetConversationByIdQuery"/>.
/// Zwraca konwersację z pełną historią wiadomości dla właściciela lub administratora.
/// </summary>
public sealed class GetConversationByIdQueryHandler
	: IRequestHandler<GetConversationByIdQuery, Result<ConversationDetailDto>>
{
	private readonly IConversationRepository _conversations;
	private readonly ICurrentUserService _currentUser;

	public GetConversationByIdQueryHandler(
		IConversationRepository conversations,
		ICurrentUserService currentUser)
	{
		_conversations = conversations;
		_currentUser = currentUser;
	}

	public async Task<Result<ConversationDetailDto>> Handle(
		GetConversationByIdQuery request,
		CancellationToken cancellationToken)
	{
		if (!_currentUser.IsAuthenticated || _currentUser.UserId is null)
			return Result.Failure<ConversationDetailDto>(Error.Unauthorized);

		var userId = _currentUser.UserId.Value;

		var conversation = await _conversations.GetWithMessagesAsync(
			request.ConversationId, cancellationToken);

		if (conversation is null || conversation.IsDeleted)
			return Result.Failure<ConversationDetailDto>(
				Error.NotFound(nameof(Conversation), request.ConversationId));

		// Only owner or admin can view
		if (conversation.UserId != userId && !_currentUser.IsInRole("Admin"))
			return Result.Failure<ConversationDetailDto>(Error.Forbidden);

		return Result.Success(conversation.ToDetailDto());
	}
}
