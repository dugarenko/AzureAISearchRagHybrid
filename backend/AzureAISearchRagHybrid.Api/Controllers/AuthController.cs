using AzureAISearchRagHybrid.Application.Auth.Commands;
using AzureAISearchRagHybrid.Application.Auth.DTOs;
using AzureAISearchRagHybrid.Localization.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AzureAISearchRagHybrid.Api.Controllers;

/// <summary>
/// Kontroler obsługujący uwierzytelnianie użytkowników: logowanie, rejestracja,
/// aktywacja konta, odświeżanie tokenu oraz wylogowanie.
/// </summary>
[Route("api/v1/auth")]
public sealed class AuthController : ApiControllerBase
{
	/// <summary>Zwraca listę kultur obsługiwanych przez aplikację. Nie wymaga uwierzytelnienia.</summary>
	[AllowAnonymous]
	[HttpGet("supported-cultures")]
	public IActionResult GetSupportedCultures() => Ok(LocalizationExtensions.SupportedCultures);

	/// <summary>
	/// Uwierzytelnia użytkownika i zwraca token JWT.
	/// </summary>
	[AllowAnonymous]
	[HttpPost("login")]
	[ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status400BadRequest)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	public async Task<IActionResult> Login([FromBody] LoginCommand command, CancellationToken cancellationToken)
	{
		var result = await Mediator.Send(command, cancellationToken);
		return HandleResult(result);
	}

	/// <summary>
	/// Rejestruje nowe konto użytkownika i wysyła e-mail aktywacyjny.
	/// Konto musi zostać aktywowane przed pierwszym logowaniem.
	/// </summary>
	[AllowAnonymous]
	[HttpPost("register")]
	[ProducesResponseType(typeof(RegisterResponse), StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status400BadRequest)]
	[ProducesResponseType(StatusCodes.Status409Conflict)]
	public async Task<IActionResult> Register([FromBody] RegisterCommand command, CancellationToken cancellationToken)
	{
		var result = await Mediator.Send(command, cancellationToken);
		return HandleResult(result);
	}

	/// <summary>
	/// Aktywuje konto użytkownika przy użyciu tokenu z e-maila aktywacyjnego.
	/// </summary>
	[AllowAnonymous]
	[HttpPost("activate")]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType(StatusCodes.Status400BadRequest)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	[ProducesResponseType(StatusCodes.Status409Conflict)]
	public async Task<IActionResult> Activate([FromBody] ActivateAccountCommand command, CancellationToken cancellationToken)
	{
		var result = await Mediator.Send(command, cancellationToken);
		return HandleResult(result);
	}

	/// <summary>
	/// Wymienia ważny refresh token na nową parę access token + refresh token.
	/// Implementuje rotację tokenów z wykrywaniem kradzieży (token family detection).
	/// Wymaga włączonej rotacji tokenów w ustawieniach aplikacji.
	/// </summary>
	[AllowAnonymous]
	[HttpPost("refresh")]
	[ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequest request, CancellationToken cancellationToken)
	{
		var result = await Mediator.Send(new RefreshCommand(request.RefreshToken), cancellationToken);
		return HandleResult(result);
	}

	/// <summary>
	/// Zmienia hasło aktualnie zalogowanego użytkownika.
	/// Wymaga podania aktualnego hasła w celu weryfikacji tożsamości.
	/// </summary>
	[Authorize]
	[HttpPost("change-password")]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType(StatusCodes.Status400BadRequest)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordCommand command, CancellationToken cancellationToken)
	{
		var result = await Mediator.Send(command, cancellationToken);
		return HandleResult(result);
	}

	/// <summary>
	/// Wylogowuje aktualnego użytkownika.
	/// </summary>
	[Authorize]
	[HttpPost("logout")]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	public IActionResult Logout()
	{
		// JWT is stateless; token invalidation should be handled client-side or via a token blacklist.
		return NoContent();
	}
}
