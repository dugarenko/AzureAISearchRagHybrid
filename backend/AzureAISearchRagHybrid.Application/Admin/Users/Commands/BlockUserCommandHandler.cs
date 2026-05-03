using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Constants;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using AzureAISearchRagHybrid.Localization.Resources;
using MediatR;
using Microsoft.Extensions.Localization;

namespace AzureAISearchRagHybrid.Application.Admin.Users.Commands;

/// <summary>
/// Obsługuje polecenie <see cref="BlockUserCommand"/>.
/// Blokuje konto użytkownika uniemożliwiając logowanie. Nie można zablokować administratora. Wymaga roli Admin.
/// </summary>
public sealed class BlockUserCommandHandler : IRequestHandler<BlockUserCommand, Result>
{
	private readonly IUserRepository _users;
	private readonly ICurrentUserService _currentUser;
	private readonly IStringLocalizer<ErrorMessages> _localizer;

	public BlockUserCommandHandler(
		IUserRepository users,
		ICurrentUserService currentUser,
		IStringLocalizer<ErrorMessages> localizer)
	{
		_users = users;
		_currentUser = currentUser;
		_localizer = localizer;
	}

	public async Task<Result> Handle(BlockUserCommand request, CancellationToken cancellationToken)
	{
		if (!_currentUser.IsAuthenticated || !_currentUser.IsInRole(RoleNames.Admin))
		{
			return Result.Failure(Error.Forbidden);
		}

		var user = await _users.GetWithRolesAsync(request.UserId, cancellationToken);
		if (user is null)
		{
			return Result.Failure(Error.NotFound(nameof(Core.Entities.User), request.UserId));
		}

		if (user.IsDeleted)
		{
			return Result.Failure(Error.NotFound(nameof(Core.Entities.User), request.UserId));
		}

		if (user.UserRoles.Any(ur => ur.Role.Name == RoleNames.Admin))
		{
			return Result.Failure(new Error(
				nameof(ErrorMessages.User_IsAdmin).Replace("_", "."),
				_localizer[nameof(ErrorMessages.User_IsAdmin)],
				ErrorType.Conflict));
		}

		if (user.IsBlocked)
		{
			return Result.Failure(new Error(
				nameof(ErrorMessages.User_AlreadyBlocked).Replace("_", "."),
				_localizer[nameof(ErrorMessages.User_AlreadyBlocked)],
				ErrorType.Conflict));
		}

		await _users.SetBlockedAsync(request.UserId, isBlocked: true, _currentUser.Email ?? "system", DateTime.UtcNow, cancellationToken);
		await _users.SaveChangesAsync(cancellationToken);

		return Result.Success();
	}
}
