using AzureAISearchRagHybrid.Application.Admin.DataSourceTypes.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AzureAISearchRagHybrid.Api.Controllers.Admin;

/// <summary>
/// Kontroler administracyjny zwracający dostępne typy źródeł danych.
/// </summary>
[Authorize(Policy = "AdminOnly")]
[Route("api/v1/admin/data-source-types")]
public sealed class AdminDataSourceTypesController : ApiControllerBase
{
	/// <summary>Zwraca wszystkie aktywne typy źródeł danych.</summary>
	[HttpGet]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType(StatusCodes.Status403Forbidden)]
	public async Task<IActionResult> GetDataSourceTypes(CancellationToken cancellationToken)
	{
		var result = await Mediator.Send(new GetDataSourceTypesQuery(), cancellationToken);
		return HandleResult(result);
	}
}
