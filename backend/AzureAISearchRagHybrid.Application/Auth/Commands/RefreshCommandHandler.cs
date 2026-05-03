using AzureAISearchRagHybrid.Application.Auth.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using AzureAISearchRagHybrid.Localization.Resources;
using MediatR;
using Microsoft.Extensions.Localization;
using System.Text.Json;

namespace AzureAISearchRagHybrid.Application.Auth.Commands;

/// <summary>
/// Obsługuje polecenie <see cref="RefreshCommand"/>.
/// Waliduje refresh token, wykrywa kradzież tokenów i wydaje nową parę tokenów.
/// </summary>
public sealed class RefreshCommandHandler : IRequestHandler<RefreshCommand, Result<LoginResponse>>
{
	private readonly IRefreshTokenRepository _refreshTokens;
	private readonly ISecurityIncidentRepository _incidents;
	private readonly IApplicationSettingRepository _settings;
	private readonly IUserRepository _users;
	private readonly ITokenService _tokenService;
	private readonly ICurrentUserService _currentUser;
	private readonly IStringLocalizer<ErrorMessages> _localizer;

	public RefreshCommandHandler(
		IRefreshTokenRepository refreshTokens,
		ISecurityIncidentRepository incidents,
		IApplicationSettingRepository settings,
		IUserRepository users,
		ITokenService tokenService,
		ICurrentUserService currentUser,
		IStringLocalizer<ErrorMessages> localizer)
	{
		_refreshTokens = refreshTokens;
		_incidents = incidents;
		_settings = settings;
		_users = users;
		_tokenService = tokenService;
		_currentUser = currentUser;
		_localizer = localizer;
	}

	public async Task<Result<LoginResponse>> Handle(RefreshCommand request, CancellationToken cancellationToken)
	{
		var rotationEnabled = await IsTokenRotationEnabledAsync(cancellationToken);
		if (!rotationEnabled)
			return Result.Failure<LoginResponse>(
				new Error(nameof(ErrorMessages.Auth_TokenRotationDisabled).Replace("_", "."),
					_localizer[nameof(ErrorMessages.Auth_TokenRotationDisabled)],
					ErrorType.Unauthorized));

		var stored = await _refreshTokens.GetByTokenAsync(request.RefreshToken, cancellationToken);

		if (stored is null || stored.ExpiresAt <= DateTime.UtcNow)
			return Result.Failure<LoginResponse>(
				new Error(nameof(ErrorMessages.Auth_RefreshTokenInvalid).Replace("_", "."),
					_localizer[nameof(ErrorMessages.Auth_RefreshTokenInvalid)],
					ErrorType.Unauthorized));

		// === Wykrycie kradzieży ===
		// Użycie unieważnionego tokenu oznacza, że ktoś używa starego tokenu z tej rodziny.
		if (stored.IsRevoked)
		{
			await HandleTokenTheftAsync(stored, cancellationToken);
			return Result.Failure<LoginResponse>(
				new Error(nameof(ErrorMessages.Auth_RefreshTokenRevoked).Replace("_", "."),
					_localizer[nameof(ErrorMessages.Auth_RefreshTokenRevoked)],
					ErrorType.Unauthorized));
		}

		// === Rotacja ===
		var user = stored.User;
		if (user is null || user.IsDeleted || !user.IsActive || user.IsBlocked)
			return Result.Failure<LoginResponse>(
				new Error(nameof(ErrorMessages.Auth_InvalidCredentials).Replace("_", "."),
					_localizer[nameof(ErrorMessages.Auth_InvalidCredentials)],
					ErrorType.Unauthorized));

		var roles = await _users.GetRoleNamesAsync(user.Id, cancellationToken);
		var tokenResult = await _tokenService.GenerateTokenAsync(user, roles, cancellationToken);
		if (tokenResult.IsFailure)
			return Result.Failure<LoginResponse>(tokenResult.Error);

		var expiryDays = await GetRefreshTokenExpiryDaysAsync(cancellationToken);
		var newRawToken = _tokenService.GenerateRefreshToken();

		// Unieważnij stary token, wskazując nowy jako następnik
		await _refreshTokens.RevokeAsync(stored.Token, newRawToken, cancellationToken);

		// Dodaj nowy token w tej samej rodzinie (kontynuacja sesji)
		var newRefreshToken = new RefreshToken
		{
			Token = newRawToken,
			FamilyId = stored.FamilyId,
			UserId = user.Id,
			ExpiresAt = DateTime.UtcNow.AddDays(expiryDays),
			IpAddress = _currentUser.IpAddress,
			IsRevoked = false,
			CreatedAt = DateTime.UtcNow,
			CreatedBy = user.Email
		};

		await _refreshTokens.AddAsync(newRefreshToken, cancellationToken);
		await _refreshTokens.SaveChangesAsync(cancellationToken);

		return Result.Success(new LoginResponse
		{
			AccessToken = tokenResult.Value.Token,
			RefreshToken = newRawToken,
			TokenType = "Bearer",
			ExpiresIn = tokenResult.Value.ExpiresIn,
			UserId = user.Id,
			Email = user.Email,
			FullName = user.FullName,
			Roles = roles
		});
	}

	/// <summary>
	/// Obsługuje wykrytą kradzież tokenu:
	/// unieważnia całą rodzinę tokenów i tworzy incydent bezpieczeństwa.
	/// </summary>
	private async Task HandleTokenTheftAsync(RefreshToken storedToken, CancellationToken ct)
	{
		// Unieważnij całą rodzinę – użytkownik zostanie wymuszony do ponownego logowania
		await _refreshTokens.RevokeAllByFamilyAsync(storedToken.FamilyId, ct);

		// Załaduj użytkownika dla szczegółów incydentu
		var user = storedToken.User;

		var details = JsonSerializer.Serialize(new
		{
			familyId = storedToken.FamilyId,
			revokedToken = storedToken.Token[..Math.Min(8, storedToken.Token.Length)] + "...",
			originalIpAddress = storedToken.IpAddress,
			attackerIpAddress = _currentUser.IpAddress
		});

		var now = DateTime.UtcNow;
		var incident = new SecurityIncident
		{
			Type = (int)SecurityIncidentType.TokenTheft,
			Status = (int)SecurityIncidentStatus.Active,
			UserId = storedToken.UserId,
			UserEmail = user?.Email ?? string.Empty,
			DetectedAt = now,
			IpAddress = _currentUser.IpAddress,
			Details = details,
			CreatedAt = now,
			CreatedBy = "system"
		};

		await _incidents.AddAsync(incident, ct);
		await _incidents.SaveChangesAsync(ct);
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
