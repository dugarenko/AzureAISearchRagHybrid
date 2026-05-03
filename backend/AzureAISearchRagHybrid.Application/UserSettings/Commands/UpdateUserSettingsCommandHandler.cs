using AzureAISearchRagHybrid.Application.UserSettings.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using MediatR;

namespace AzureAISearchRagHybrid.Application.UserSettings.Commands;

/// <summary>
/// Obsługuje polecenie <see cref="UpdateUserSettingsCommand"/>.
/// Tworzy lub aktualizuje ustawienia użytkownika w bazie danych.
/// </summary>
public sealed class UpdateUserSettingsCommandHandler
	: IRequestHandler<UpdateUserSettingsCommand, Result<UserSettingsDto>>
{
	private readonly IUserRepository _users;
	private readonly ICurrentUserService _currentUser;

	public UpdateUserSettingsCommandHandler(
		IUserRepository users,
		ICurrentUserService currentUser)
	{
		_users = users;
		_currentUser = currentUser;
	}

	public async Task<Result<UserSettingsDto>> Handle(
		UpdateUserSettingsCommand request,
		CancellationToken cancellationToken)
	{
		if (!_currentUser.IsAuthenticated)
		{
			return Result.Failure<UserSettingsDto>(Error.Unauthorized);
		}

		var user = await _users.GetWithSettingsAsync(request.UserId, cancellationToken);

		if (user is null || user.IsDeleted)
		{
			return Result.Failure<UserSettingsDto>(Error.NotFound(nameof(User), request.UserId));
		}

		var now = DateTime.UtcNow;
		var userEmail = _currentUser.Email ?? "system";

		if (user.UserSetting is null)
		{
			// Create settings if they don't exist yet
			user.UserSetting = new UserSetting
			{
				UserId = request.UserId,
				DefaultConversationTitle = request.DefaultConversationTitle,
				MaxMessagesInView = request.MaxMessagesInView,
				CreatedAt = now,
				CreatedBy = userEmail
			};
		}
		else
		{
			user.UserSetting.DefaultConversationTitle = request.DefaultConversationTitle;
			user.UserSetting.MaxMessagesInView = request.MaxMessagesInView;
			user.UserSetting.ModifiedAt = now;
			user.UserSetting.ModifiedBy = userEmail;
		}

		await _users.UpdateAsync(user, cancellationToken);
		await _users.SaveChangesAsync(cancellationToken);

		return Result.Success(user.UserSetting.ToDto());
	}
}
