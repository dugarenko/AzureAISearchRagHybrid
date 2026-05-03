using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Conversations.Commands;

/// <summary>
/// Obsługuje polecenie <see cref="DeleteConversationCommand"/>.
/// Ustawia flagę <c>IsDeleted</c> na konwersacji (miękkie usunięcie).
/// Operacja dozwolona tylko dla właściciela lub administratora.
/// </summary>
public sealed class DeleteConversationCommandHandler : IRequestHandler<DeleteConversationCommand, Result>
{
	private readonly IConversationRepository _conversations;
	private readonly ICurrentUserService _currentUser;

	public DeleteConversationCommandHandler(
		IConversationRepository conversations,
		ICurrentUserService currentUser)
	{
		_conversations = conversations;
		_currentUser = currentUser;
	}

	public async Task<Result> Handle(
		DeleteConversationCommand request,
		CancellationToken cancellationToken)
	{
		if (!_currentUser.IsAuthenticated || _currentUser.UserId is null)
		{
			return Result.Failure(Error.Unauthorized);
		}

		var userId = _currentUser.UserId.Value;

		var conversation = await _conversations.GetByIdAsync(
			request.ConversationId, cancellationToken);

		if (conversation is null || conversation.IsDeleted)
		{
			return Result.Failure(Error.NotFound(nameof(Conversation), request.ConversationId));
		}

		// Tylko właściciel lub admin może usunąć konwersację
		if (conversation.UserId != userId && !_currentUser.IsInRole("Admin"))
		{
			return Result.Failure(Error.Forbidden);
		}

		await _conversations.DeleteAsync(request.ConversationId, cancellationToken);
		await _conversations.SaveChangesAsync(cancellationToken);

		return Result.Success();
	}
}
