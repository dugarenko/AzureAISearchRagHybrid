using AzureAISearchRagHybrid.Application.Admin.SecurityIncidents.Commands;
using AzureAISearchRagHybrid.Application.Admin.SecurityIncidents.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AzureAISearchRagHybrid.Api.Controllers.Admin;

/// <summary>
/// Kontroler administracyjny do zarządzania incydentami bezpieczeństwa.
/// Incydenty są generowane automatycznie przy wykryciu kradzieży tokenów.
/// </summary>
[Authorize(Policy = "AdminOnly")]
[Route("api/v1/admin/security-incidents")]
public sealed class AdminSecurityIncidentsController : ApiControllerBase
{
	/// <summary>
	/// Zwraca aktywne i odnotowane incydenty bezpieczeństwa (widoczne na dashboardzie).
	/// </summary>
	[HttpGet]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType(StatusCodes.Status403Forbidden)]
	public async Task<IActionResult> GetIncidents(CancellationToken cancellationToken)
	{
		var result = await Mediator.Send(new GetSecurityIncidentsQuery(), cancellationToken);
		return HandleResult(result);
	}

	/// <summary>
	/// Oznacza incydent jako odnotowany — pozostaje widoczny na dashboardzie,
	/// ale zmienia kolor sygnalizując że administrator go widział.
	/// </summary>
	[HttpPost("{id:int}/acknowledge")]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType(StatusCodes.Status403Forbidden)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	[ProducesResponseType(StatusCodes.Status409Conflict)]
	public async Task<IActionResult> Acknowledge(int id, CancellationToken cancellationToken)
	{
		var result = await Mediator.Send(new AcknowledgeIncidentCommand(id), cancellationToken);
		return HandleResult(result);
	}

	/// <summary>
	/// Rozwiązuje incydent — znika z dashboardu i jest archiwizowany.
	/// Opcjonalna notatka wyjaśnia jak sprawa została obsłużona.
	/// </summary>
	[HttpPost("{id:int}/resolve")]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType(StatusCodes.Status403Forbidden)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	public async Task<IActionResult> Resolve(int id, [FromBody] ResolveIncidentRequest request, CancellationToken cancellationToken)
	{
		var result = await Mediator.Send(new ResolveIncidentCommand(id, request.ResolutionNote), cancellationToken);
		return HandleResult(result);
	}
}

/// <summary>Żądanie rozwiązania incydentu z opcjonalną notatką.</summary>
public sealed class ResolveIncidentRequest
{
	public string? ResolutionNote { get; set; }
}
