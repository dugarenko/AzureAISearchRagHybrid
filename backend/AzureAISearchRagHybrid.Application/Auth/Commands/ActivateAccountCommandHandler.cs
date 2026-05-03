using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Localization.Resources;
using MediatR;
using Microsoft.Extensions.Localization;

namespace AzureAISearchRagHybrid.Application.Auth.Commands;

/// <summary>
/// Obsługuje polecenie <see cref="ActivateAccountCommand"/>.
/// Weryfikuje token aktywacyjny i aktywuje konto użytkownika.
/// </summary>
public sealed class ActivateAccountCommandHandler : IRequestHandler<ActivateAccountCommand, Result>
{
	private readonly IUserRepository _users;
	private readonly IStringLocalizer<ErrorMessages> _localizer;

	public ActivateAccountCommandHandler(
		IUserRepository users,
		IStringLocalizer<ErrorMessages> localizer)
	{
		_users = users;
		_localizer = localizer;
	}

	/// <summary>
	/// Aktywuje konto użytkownika skojarzone z podanym tokenem aktywacyjnym.
	/// </summary>
	/// <param name="request">Polecenie zawierające token aktywacyjny.</param>
	/// <param name="cancellationToken">Token anulowania operacji.</param>
	/// <returns><see cref="Result"/> z sukcesem lub błędem walidacji/nieznalezienia.</returns>
	public async Task<Result> Handle(ActivateAccountCommand request, CancellationToken cancellationToken)
	{
		var user = await _users.GetByActivationTokenAsync(request.Token, cancellationToken);

		if (user is null)
		{
			return Result.Failure(
				new Error(nameof(ErrorMessages.Auth_InvalidActivationToken).Replace("_", "."),
					_localizer[nameof(ErrorMessages.Auth_InvalidActivationToken)],
					ErrorType.NotFound));
		}

		if (user.ActivationTokenExpiresAt < DateTime.UtcNow)
		{
			return Result.Failure(
				new Error(nameof(ErrorMessages.Auth_ActivationTokenExpired).Replace("_", "."),
					_localizer[nameof(ErrorMessages.Auth_ActivationTokenExpired)],
					ErrorType.Validation));
		}

		if (user.IsActive)
		{
			return Result.Failure(
				new Error(nameof(ErrorMessages.Auth_AccountAlreadyActive).Replace("_", "."),
					_localizer[nameof(ErrorMessages.Auth_AccountAlreadyActive)],
					ErrorType.Conflict));
		}

		user.IsActive = true;
		user.ActivationToken = null;
		user.ActivationTokenExpiresAt = null;
		user.ModifiedAt = DateTime.UtcNow;
		user.ModifiedBy = "system";

		await _users.UpdateAsync(user, cancellationToken);
		await _users.SaveChangesAsync(cancellationToken);

		return Result.Success();
	}
}
