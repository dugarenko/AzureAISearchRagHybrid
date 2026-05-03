using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using AzureAISearchRagHybrid.Localization.Resources;
using MediatR;
using Microsoft.Extensions.Localization;

namespace AzureAISearchRagHybrid.Application.Auth.Commands;

/// <summary>
/// Obsługuje polecenie <see cref="ChangePasswordCommand"/>.
/// Weryfikuje aktualne hasło i zapisuje nowe jako hash BCrypt.
/// </summary>
public sealed class ChangePasswordCommandHandler : IRequestHandler<ChangePasswordCommand, Result>
{
	private readonly IUserRepository _users;
	private readonly IPasswordHasher _passwordHasher;
	private readonly IStringLocalizer<ErrorMessages> _localizer;

	public ChangePasswordCommandHandler(
		IUserRepository users,
		IPasswordHasher passwordHasher,
		IStringLocalizer<ErrorMessages> localizer)
	{
		_users = users;
		_passwordHasher = passwordHasher;
		_localizer = localizer;
	}

	public async Task<Result> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
	{
		var user = await _users.GetByIdAsync(request.UserId, cancellationToken);

		if (user is null || user.IsDeleted || !user.IsActive)
		{
			return Result.Failure(
				new Error(nameof(ErrorMessages.Exception_Unauthorized).Replace("_", "."),
				_localizer[nameof(ErrorMessages.Exception_Unauthorized)], ErrorType.Unauthorized));
		}

		if (!_passwordHasher.Verify(request.CurrentPassword, user.PasswordHash))
		{
			return Result.Failure(
				new Error(nameof(ErrorMessages.Auth_InvalidCurrentPassword).Replace("_", "."),
				_localizer[nameof(ErrorMessages.Auth_InvalidCurrentPassword)], ErrorType.Validation));
		}
		user.PasswordHash = _passwordHasher.Hash(request.NewPassword);
		user.ModifiedAt = DateTime.UtcNow;
		user.ModifiedBy = user.Email;

		await _users.UpdateAsync(user, cancellationToken);
		await _users.SaveChangesAsync(cancellationToken);

		return Result.Success();
	}
}
