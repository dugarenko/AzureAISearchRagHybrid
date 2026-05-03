using AzureAISearchRagHybrid.Application.UserSettings.Commands;
using AzureAISearchRagHybrid.Application.UserSettings.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AzureAISearchRagHybrid.Api.Controllers.User;

/// <summary>
/// Kontroler do zarządzania ustawieniami bieżącego użytkownika.
/// </summary>
[Authorize]
[Route("api/v1/user/settings")]
public sealed class UserSettingsController : ApiControllerBase
{
	/// <summary>
	/// Zwraca ustawienia bieżącego użytkownika.
	/// </summary>
	[HttpGet]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	public async Task<IActionResult> GetUserSettings(CancellationToken cancellationToken)
	{
		var query = new GetUserSettingsQuery();
		var result = await Mediator.Send(query, cancellationToken);
		return HandleResult(result);
	}

	/// <summary>
	/// Aktualizuje ustawienia bieżącego użytkownika.
	/// </summary>
	[HttpPut]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status400BadRequest)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	public async Task<IActionResult> UpdateUserSettings(
		[FromBody] UpdateUserSettingsCommand command,
		CancellationToken cancellationToken)
	{
		var result = await Mediator.Send(command, cancellationToken);
		return HandleResult(result);
	}
}
