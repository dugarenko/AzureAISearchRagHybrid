using AzureAISearchRagHybrid.Application.Admin.ApplicationSettings.Commands;
using AzureAISearchRagHybrid.Application.Admin.ApplicationSettings.Queries;
using AzureAISearchRagHybrid.Localization.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AzureAISearchRagHybrid.Api.Controllers.Admin;

/// <summary>
/// Kontroler administracyjny do zarządzania ustawieniami aplikacji.
/// </summary>
[Authorize(Policy = "AdminOnly")]
[Route("api/v1/admin/app-settings")]
public sealed class AdminApplicationSettingsController : ApiControllerBase
{
	/// <summary>Zwraca wszystkie ustawienia aplikacji.</summary>
	[HttpGet]
	public async Task<IActionResult> GetSettings(CancellationToken cancellationToken)
		=> HandleResult(await Mediator.Send(new GetApplicationSettingsQuery(), cancellationToken));

	/// <summary>Zwraca listę obsługiwanych kultur (np. do wyboru języka logów).</summary>
	[HttpGet("supported-cultures")]
	public IActionResult GetSupportedCultures()
		=> Ok(LocalizationExtensions.SupportedCultures);

	/// <summary>Aktualizuje wartość pojedynczego ustawienia aplikacji.</summary>
	[HttpPut("{id:int}")]
	public async Task<IActionResult> UpdateSetting(
		int id,
		[FromBody] UpdateApplicationSettingCommand command,
		CancellationToken cancellationToken)
	{
		var boundCommand = command with { Id = id };
		return HandleResult(await Mediator.Send(boundCommand, cancellationToken));
	}
}
