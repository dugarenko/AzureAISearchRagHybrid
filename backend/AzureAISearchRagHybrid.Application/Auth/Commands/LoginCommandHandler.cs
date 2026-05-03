using AzureAISearchRagHybrid.Application.Auth.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using AzureAISearchRagHybrid.Localization.Resources;
using MediatR;
using Microsoft.Extensions.Localization;

namespace AzureAISearchRagHybrid.Application.Auth.Commands;

/// <summary>
/// Obsługuje polecenie <see cref="LoginCommand"/>.
/// Weryfikacja hasła i generowanie tokenu JWT są delegowane do serwisów infrastruktury.
/// Jeśli rotacja tokenów jest włączona w ustawieniach aplikacji, generowany jest
/// również refresh token zapisywany w bazie danych.
/// </summary>
public sealed class LoginCommandHandler : IRequestHandler<LoginCommand, Result<LoginResponse>>
{
	private readonly IUserRepository _users;
	private readonly ITokenService _tokenService;
	private readonly IPasswordHasher _passwordHasher;
	private readonly IRefreshTokenRepository _refreshTokens;
	private readonly IApplicationSettingRepository _settings;
	private readonly ICurrentUserService _currentUser;
	private readonly IStringLocalizer<ErrorMessages> _localizer;

	public LoginCommandHandler(
		IUserRepository users,
		ITokenService tokenService,
		IPasswordHasher passwordHasher,
		IRefreshTokenRepository refreshTokens,
		IApplicationSettingRepository settings,
		ICurrentUserService currentUser,
		IStringLocalizer<ErrorMessages> localizer)
	{
		_users = users;
		_tokenService = tokenService;
		_passwordHasher = passwordHasher;
		_refreshTokens = refreshTokens;
		_settings = settings;
		_currentUser = currentUser;
		_localizer = localizer;
	}

	public async Task<Result<LoginResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
	{
		var user = await _users.GetByEmailAsync(request.Email, cancellationToken);

		if (user is null || user.IsDeleted || !user.IsActive)
		{
			return Result.Failure<LoginResponse>(
				new Error(nameof(ErrorMessages.Auth_InvalidCredentials).Replace("_", "."),
				_localizer[nameof(ErrorMessages.Auth_InvalidCredentials)], ErrorType.Unauthorized));
		}

		if (user.IsBlocked)
		{
			return Result.Failure<LoginResponse>(
				new Error(nameof(ErrorMessages.Auth_AccountBlocked).Replace("_", "."),
				_localizer[nameof(ErrorMessages.Auth_AccountBlocked)], ErrorType.Unauthorized));
		}

		if (!_passwordHasher.Verify(request.Password, user.PasswordHash))
		{
			return Result.Failure<LoginResponse>(
				new Error(nameof(ErrorMessages.Auth_InvalidCredentials).Replace("_", "."),
				_localizer[nameof(ErrorMessages.Auth_InvalidCredentials)], ErrorType.Unauthorized));
		}

		var roles = await _users.GetRoleNamesAsync(user.Id, cancellationToken);
		var tokenResult = await _tokenService.GenerateTokenAsync(user, roles, cancellationToken);

		if (tokenResult.IsFailure)
		{
			return Result.Failure<LoginResponse>(tokenResult.Error);
		}

		var refreshTokenValue = string.Empty;
		var rotationEnabled = await IsTokenRotationEnabledAsync(cancellationToken);

		if (rotationEnabled)
		{
			var expiryDays = await GetRefreshTokenExpiryDaysAsync(cancellationToken);
			var rawToken = _tokenService.GenerateRefreshToken();

			var refreshToken = new RefreshToken
			{
				Token = rawToken,
				FamilyId = Guid.NewGuid(),
				UserId = user.Id,
				ExpiresAt = DateTime.UtcNow.AddDays(expiryDays),
				IpAddress = _currentUser.IpAddress,
				IsRevoked = false,
				CreatedAt = DateTime.UtcNow,
				CreatedBy = user.Email
			};

			await _refreshTokens.AddAsync(refreshToken, cancellationToken);
			await _refreshTokens.SaveChangesAsync(cancellationToken);
			refreshTokenValue = rawToken;
		}

		var response = new LoginResponse
		{
			AccessToken = tokenResult.Value.Token,
			RefreshToken = refreshTokenValue,
			TokenType = "Bearer",
			ExpiresIn = tokenResult.Value.ExpiresIn,
			UserId = user.Id,
			Email = user.Email,
			FullName = user.FullName,
			Roles = roles
		};

		return Result.Success(response);
	}

	private async Task<bool> IsTokenRotationEnabledAsync(CancellationToken ct)
	{
		var setting = await _settings.GetByKeyAsync("Security:TokenRotation:Enabled", ct);
		return setting is not null && bool.TryParse(setting.Value, out var val) && val;
	}

	private async Task<int> GetRefreshTokenExpiryDaysAsync(CancellationToken ct)
	{
		var setting = await _settings.GetByKeyAsync("Security:TokenRotation:RefreshTokenExpiryDays", ct);
		return setting is not null && int.TryParse(setting.Value, out var days) && days > 0 ? days : 30;
	}
}
