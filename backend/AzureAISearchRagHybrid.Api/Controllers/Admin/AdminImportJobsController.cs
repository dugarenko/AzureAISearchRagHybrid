using AzureAISearchRagHybrid.Application.Admin.ImportJobs.Commands;
using AzureAISearchRagHybrid.Application.Admin.ImportJobs.Queries;
using AzureAISearchRagHybrid.Core.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AzureAISearchRagHybrid.Api.Controllers.Admin;

/// <summary>
/// Kontroler administracyjny do zarządzania zadaniami importu danych.
/// </summary>
[Authorize(Policy = "AdminOnly")]
[Route("api/v1/admin/import-jobs")]
public sealed class AdminImportJobsController : ApiControllerBase
{
	/// <summary>
	/// Zwraca stronicowaną listę zadań importu z opcjonalnym filtrowaniem.
	/// </summary>
	[HttpGet]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType(StatusCodes.Status403Forbidden)]
	public async Task<IActionResult> GetImportJobs(
		[FromQuery] int page = 1,
		[FromQuery] int pageSize = 20,
		[FromQuery] int? dataSourceId = null,
		[FromQuery] ImportJobStatus? status = null,
		CancellationToken cancellationToken = default)
	{
		var query = new GetImportJobsQuery
		{
			Page = page,
			PageSize = pageSize,
			DataSourceId = dataSourceId,
			Status = status
		};

		var result = await Mediator.Send(query, cancellationToken);
		return HandleResult(result);
	}

	/// <summary>
	/// Zwraca zadanie importu o podanym identyfikatorze.
	/// </summary>
	[HttpGet("{id:int}")]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType(StatusCodes.Status403Forbidden)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	public async Task<IActionResult> GetImportJobById(int id, CancellationToken cancellationToken)
	{
		var query = new GetImportJobByIdQuery(id);
		var result = await Mediator.Send(query, cancellationToken);
		return HandleResult(result);
	}

	/// <summary>
	/// Uruchamia nowe zadanie importu dla wskazanego źródła danych.
	/// </summary>
	[HttpPost]
	[ProducesResponseType(StatusCodes.Status201Created)]
	[ProducesResponseType(StatusCodes.Status400BadRequest)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType(StatusCodes.Status403Forbidden)]
	public async Task<IActionResult> StartImportJob(
		[FromBody] StartImportJobCommand command,
		CancellationToken cancellationToken)
	{
		var result = await Mediator.Send(command, cancellationToken);
		return HandleCreatedResult(result, nameof(GetImportJobById), new { id = result.IsSuccess ? result.Value.Id : 0 });
	}

	/// <summary>
	/// Anuluje działające zadanie importu.
	/// </summary>
	[HttpPost("{id:int}/cancel")]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType(StatusCodes.Status403Forbidden)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	public async Task<IActionResult> CancelImportJob(int id, CancellationToken cancellationToken)
	{
		var command = new CancelImportJobCommand(id);
		var result = await Mediator.Send(command, cancellationToken);
		return HandleResult(result);
	}
}
