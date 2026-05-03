using AzureAISearchRagHybrid.Application.Admin.DataSources.Commands;
using AzureAISearchRagHybrid.Application.Admin.DataSources.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AzureAISearchRagHybrid.Api.Controllers.Admin;

/// <summary>
/// Kontroler administracyjny do zarządzania źródłami danych (CRUD).
/// </summary>
[Authorize(Policy = "AdminOnly")]
[Route("api/v1/admin/data-sources")]
public sealed class AdminDataSourcesController : ApiControllerBase
{
	/// <summary>
	/// Zwraca stronicowaną listę źródeł danych.
	/// </summary>
	[HttpGet]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType(StatusCodes.Status403Forbidden)]
	public async Task<IActionResult> GetDataSources(
		[FromQuery] int page = 1,
		[FromQuery] int pageSize = 20,
		[FromQuery] bool includeInactive = false,
		CancellationToken cancellationToken = default)
	{
		var query = new GetDataSourcesQuery(page, pageSize, includeInactive);
		var result = await Mediator.Send(query, cancellationToken);
		return HandleResult(result);
	}

	/// <summary>
	/// Zwraca źródło danych o podanym identyfikatorze.
	/// </summary>
	[HttpGet("{id:int}")]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType(StatusCodes.Status403Forbidden)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	public async Task<IActionResult> GetDataSourceById(int id, CancellationToken cancellationToken)
	{
		var query = new GetDataSourceByIdQuery(id);
		var result = await Mediator.Send(query, cancellationToken);
		return HandleResult(result);
	}

	/// <summary>
	/// Tworzy nowe źródło danych.
	/// </summary>
	[HttpPost]
	[ProducesResponseType(StatusCodes.Status201Created)]
	[ProducesResponseType(StatusCodes.Status400BadRequest)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType(StatusCodes.Status403Forbidden)]
	public async Task<IActionResult> CreateDataSource(
		[FromBody] CreateDataSourceCommand command,
		CancellationToken cancellationToken)
	{
		var result = await Mediator.Send(command, cancellationToken);
		return HandleCreatedResult(result, nameof(GetDataSourceById), new { id = result.IsSuccess ? result.Value.Id : 0 });
	}

	/// <summary>
	/// Aktualizuje istniejące źródło danych.
	/// </summary>
	[HttpPut("{id:int}")]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status400BadRequest)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType(StatusCodes.Status403Forbidden)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	public async Task<IActionResult> UpdateDataSource(
		int id,
		[FromBody] UpdateDataSourceCommand command,
		CancellationToken cancellationToken)
	{
		var boundCommand = command with { Id = id };
		var result = await Mediator.Send(boundCommand, cancellationToken);
		return HandleResult(result);
	}

	/// <summary>
	/// Usuwa źródło danych o podanym identyfikatorze.
	/// </summary>
	[HttpDelete("{id:int}")]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType(StatusCodes.Status403Forbidden)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	public async Task<IActionResult> DeleteDataSource(int id, CancellationToken cancellationToken)
	{
		var command = new DeleteDataSourceCommand(id);
		var result = await Mediator.Send(command, cancellationToken);
		return HandleResult(result);
	}
}
