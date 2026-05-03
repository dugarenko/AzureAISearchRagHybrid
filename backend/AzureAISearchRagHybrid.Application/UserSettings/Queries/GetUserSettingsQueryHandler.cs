using AzureAISearchRagHybrid.Application.UserSettings.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using MediatR;

namespace AzureAISearchRagHybrid.Application.UserSettings.Queries;

/// <summary>
/// Obsługuje zapytanie <see cref="GetUserSettingsQuery"/>.
/// Zwraca ustawienia użytkownika lub wartości domyślne, jeśli nie istnieją.
/// </summary>
public sealed class GetUserSettingsQueryHandler
	: IRequestHandler<GetUserSettingsQuery, Result<UserSettingsDto>>
{
	private readonly IUserRepository _users;
	private readonly ICurrentUserService _currentUser;

	public GetUserSettingsQueryHandler(
		IUserRepository users,
		ICurrentUserService currentUser)
	{
		_users = users;
		_currentUser = currentUser;
	}

	public async Task<Result<UserSettingsDto>> Handle(
		GetUserSettingsQuery request,
		CancellationToken cancellationToken)
	{
		if (!_currentUser.IsAuthenticated)
			return Result.Failure<UserSettingsDto>(Error.Unauthorized);

		// Verify the user exists
		var userExists = await _users.ExistsAsync(request.UserId, cancellationToken);
		if (!userExists)
			return Result.Failure<UserSettingsDto>(Error.NotFound(nameof(User), request.UserId));

		var user = await _users.GetWithSettingsAsync(request.UserId, cancellationToken);

		UserSetting settings;

		if (user?.UserSetting is not null)
		{
			settings = user.UserSetting;
		}
		else
		{
			// Create default settings for the user
			var now = DateTime.UtcNow;
			var userEmail = _currentUser.Email ?? "system";

			settings = new UserSetting
			{
				UserId = request.UserId,
				DefaultConversationTitle = null,
				MaxMessagesInView = 50,
				CreatedAt = now,
				CreatedBy = userEmail
			};

			if (user is not null)
			{
				user.UserSetting = settings;
				await _users.UpdateAsync(user, cancellationToken);
				await _users.SaveChangesAsync(cancellationToken);
			}
		}

		return Result.Success(settings.ToDto());
	}
}
