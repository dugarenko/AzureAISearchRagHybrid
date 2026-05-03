using AzureAISearchRagHybrid.Application.Conversations.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Conversations.Commands;

/// <summary>
/// Obsługuje polecenie <see cref="RenameConversationCommand"/>.
/// Aktualizuje tytuł konwersacji. Operacja dozwolona tylko dla właściciela lub administratora.
/// </summary>
public sealed class RenameConversationCommandHandler
	: IRequestHandler<RenameConversationCommand, Result<ConversationDto>>
{
	private readonly IConversationRepository _conversations;
	private readonly ICurrentUserService _currentUser;

	public RenameConversationCommandHandler(
		IConversationRepository conversations,
		ICurrentUserService currentUser)
	{
		_conversations = conversations;
		_currentUser = currentUser;
	}

	public async Task<Result<ConversationDto>> Handle(
		RenameConversationCommand request,
		CancellationToken cancellationToken)
	{
		if (!_currentUser.IsAuthenticated || _currentUser.UserId is null)
		{
			return Result.Failure<ConversationDto>(Error.Unauthorized);
		}

		var conversation = await _conversations.GetByIdAsync(request.Id, cancellationToken);

		if (conversation is null || conversation.IsDeleted)
		{
			return Result.Failure<ConversationDto>(Error.NotFound(nameof(Conversation), request.Id));
		}

		if (conversation.UserId != _currentUser.UserId.Value && !_currentUser.IsInRole("Admin"))
		{
			return Result.Failure<ConversationDto>(Error.Forbidden);
		}

		conversation.Title = request.Title.Trim();
		conversation.ModifiedAt = DateTime.UtcNow;
		conversation.ModifiedBy = _currentUser.Email ?? "system";

		await _conversations.UpdateAsync(conversation, cancellationToken);
		await _conversations.SaveChangesAsync(cancellationToken);

		return Result.Success(conversation.ToDto());
	}
}
