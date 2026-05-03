using AzureAISearchRagHybrid.Application.Auth.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Configuration;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using AzureAISearchRagHybrid.Localization.Resources;
using MediatR;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;

namespace AzureAISearchRagHybrid.Application.Auth.Commands;

/// <summary>
/// Obsługuje polecenie <see cref="RegisterCommand"/>.
/// Rejestruje nowe konto użytkownika, przypisuje domyślną rolę 'User'
/// i wysyła wiadomość e-mail z linkiem aktywacyjnym.
/// Konto pozostaje nieaktywne do momentu kliknięcia linku aktywacyjnego.
/// </summary>
public sealed class RegisterCommandHandler : IRequestHandler<RegisterCommand, Result<RegisterResponse>>
{
	// RoleId = 2 corresponds to the 'User' role seeded in 002_SeedStaticData.sql.
	private const int DefaultUserRoleId = 2;

	private readonly IUserRepository _users;
	private readonly IPasswordHasher _passwordHasher;
	private readonly IEmailService _emailService;
	private readonly ActivationTokenOptions _tokenOptions;
	private readonly IStringLocalizer<ErrorMessages> _localizer;

	public RegisterCommandHandler(
		IUserRepository users,
		IPasswordHasher passwordHasher,
		IEmailService emailService,
		IOptions<ActivationTokenOptions> tokenOptions,
		IStringLocalizer<ErrorMessages> localizer)
	{
		_users = users;
		_passwordHasher = passwordHasher;
		_emailService = emailService;
		_tokenOptions = tokenOptions.Value;
		_localizer = localizer;
	}

	public async Task<Result<RegisterResponse>> Handle(RegisterCommand request, CancellationToken cancellationToken)
	{
		var emailTaken = await _users.EmailExistsAsync(request.Email, cancellationToken);
		if (emailTaken)
		{
			return Result.Failure<RegisterResponse>(
				Error.AlreadyExists("User", request.Email));
		}

		var activationToken = GenerateActivationToken();

		var now = DateTime.UtcNow;

		var user = new User
		{
			Email = request.Email,
			PasswordHash = _passwordHasher.Hash(request.Password),
			FirstName = request.FirstName,
			LastName = request.LastName,
			IsActive = false,
			IsDeleted = false,
			ActivationToken = activationToken,
			ActivationTokenExpiresAt = now.AddHours(_tokenOptions.ExpiryHours),
			CreatedAt = now,
			CreatedBy = "self-registration",
			UserRoles = new List<UserRole>
			{
				new() { RoleId = DefaultUserRoleId, CreatedAt = now, CreatedBy = "self-registration" }
			}
		};

		await _users.AddAsync(user, cancellationToken);
		await _users.SaveChangesAsync(cancellationToken);

		await _emailService.SendActivationEmailAsync(
			user.Email,
			user.FullName,
			activationToken,
			cancellationToken);

		return Result.Success(new RegisterResponse
		{
			Email = user.Email,
			Message = _localizer[nameof(ErrorMessages.Register_SuccessMessage), user.Email]
		});
	}

	private static string GenerateActivationToken()
	{
		return Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
	}
}
