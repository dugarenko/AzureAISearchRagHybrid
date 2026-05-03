using AzureAISearchRagHybrid.Application.Conversations.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using AzureAISearchRagHybrid.Localization.Resources;
using MediatR;
using Microsoft.Extensions.Localization;

namespace AzureAISearchRagHybrid.Application.Conversations.Commands;

/// <summary>
/// Obsługuje polecenie <see cref="CreateConversationCommand"/>.
/// Tworzy nową konwersację i przypisuje ją do zalogowanego użytkownika.
/// </summary>
public sealed class CreateConversationCommandHandler
	: IRequestHandler<CreateConversationCommand, Result<ConversationDto>>
{
	private readonly IConversationRepository _conversations;
	private readonly ICurrentUserService _currentUser;
	private readonly IStringLocalizer<SharedResources> _localizer;

	public CreateConversationCommandHandler(
		IConversationRepository conversations,
		ICurrentUserService currentUser,
		IStringLocalizer<SharedResources> localizer)
	{
		_conversations = conversations;
		_currentUser = currentUser;
		_localizer = localizer;
	}

	public async Task<Result<ConversationDto>> Handle(
		CreateConversationCommand request,
		CancellationToken cancellationToken)
	{
		if (!_currentUser.IsAuthenticated || _currentUser.UserId is null)
		{
			return Result.Failure<ConversationDto>(Error.Unauthorized);
		}

		var userId = _currentUser.UserId.Value;
		var now = DateTime.UtcNow;
		var userEmail = _currentUser.Email ?? "system";

		var title = string.IsNullOrWhiteSpace(request.Title)
			? _localizer[nameof(SharedResources.Conversation_DefaultTitle)]
			: request.Title.Trim();

		var conversation = new Conversation
		{
			UserId = userId,
			Title = title,
			SystemPromptOverride = request.SystemPromptOverride,
			IsDeleted = false,
			CreatedAt = now,
			CreatedBy = userEmail
		};

		var created = await _conversations.AddAsync(conversation, cancellationToken);
		await _conversations.SaveChangesAsync(cancellationToken);

		return Result.Success(created.ToDto());
	}
}
