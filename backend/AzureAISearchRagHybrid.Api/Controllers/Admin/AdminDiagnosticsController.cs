using AzureAISearchRagHybrid.Application.Admin.Diagnostics.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AzureAISearchRagHybrid.Api.Controllers.Admin;

/// <summary>
/// Kontroler administracyjny do pobierania diagnostyki systemu i stanu komponentów.
/// </summary>
[Authorize(Policy = "AdminOnly")]
[Route("api/v1/admin/diagnostics")]
public sealed class AdminDiagnosticsController : ApiControllerBase
{
	/// <summary>
	/// Zwraca bieżący stan diagnostyki systemu i zdrowie komponentów.
	/// </summary>
	[HttpGet]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType(StatusCodes.Status403Forbidden)]
	public async Task<IActionResult> GetDiagnostics(CancellationToken cancellationToken)
	{
		var query = new GetDiagnosticsQuery();
		var result = await Mediator.Send(query, cancellationToken);
		return HandleResult(result);
	}

	/// <summary>
	/// Uruchamia świeży test diagnostyczny i zwraca wyniki.
	/// </summary>
	[HttpPost("test")]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType(StatusCodes.Status403Forbidden)]
	public async Task<IActionResult> TestDiagnostics(CancellationToken cancellationToken)
	{
		var query = new GetDiagnosticsQuery();
		var result = await Mediator.Send(query, cancellationToken);
		return HandleResult(result);
	}
}
