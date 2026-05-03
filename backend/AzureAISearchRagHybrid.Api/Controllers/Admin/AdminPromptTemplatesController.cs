using AzureAISearchRagHybrid.Application.Admin.PromptTemplates.Commands;
using AzureAISearchRagHybrid.Application.Admin.PromptTemplates.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AzureAISearchRagHybrid.Api.Controllers.Admin;

/// <summary>
/// Kontroler administracyjny do zarządzania szablonami promptów (CRUD).
/// </summary>
[Authorize(Policy = "AdminOnly")]
[Route("api/v1/admin/prompt-templates")]
public sealed class AdminPromptTemplatesController : ApiControllerBase
{
	/// <summary>
	/// Zwraca wszystkie szablony promptów, opcjonalnie tylko aktywne.
	/// </summary>
	[HttpGet]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType(StatusCodes.Status403Forbidden)]
	public async Task<IActionResult> GetPromptTemplates(
		[FromQuery] bool onlyActive = true,
		CancellationToken cancellationToken = default)
	{
		var query = new GetPromptTemplatesQuery(onlyActive);
		var result = await Mediator.Send(query, cancellationToken);
		return HandleResult(result);
	}

	/// <summary>
	/// Zwraca szablon promptu o podanym identyfikatorze.
	/// </summary>
	[HttpGet("{id:int}")]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType(StatusCodes.Status403Forbidden)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	public async Task<IActionResult> GetPromptTemplateById(int id, CancellationToken cancellationToken)
	{
		var query = new GetPromptTemplateByIdQuery(id);
		var result = await Mediator.Send(query, cancellationToken);
		return HandleResult(result);
	}

	/// <summary>
	/// Tworzy nowy szablon promptu.
	/// </summary>
	[HttpPost]
	[ProducesResponseType(StatusCodes.Status201Created)]
	[ProducesResponseType(StatusCodes.Status400BadRequest)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType(StatusCodes.Status403Forbidden)]
	public async Task<IActionResult> CreatePromptTemplate(
		[FromBody] CreatePromptTemplateCommand command,
		CancellationToken cancellationToken)
	{
		var result = await Mediator.Send(command, cancellationToken);
		return HandleCreatedResult(result, nameof(GetPromptTemplateById), new { id = result.IsSuccess ? result.Value.Id : 0 });
	}

	/// <summary>
	/// Usuwa szablon promptu o podanym identyfikatorze.
	/// Nie można usunąć domyślnego szablonu.
	/// </summary>
	[HttpDelete("{id:int}")]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType(StatusCodes.Status400BadRequest)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType(StatusCodes.Status403Forbidden)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	public async Task<IActionResult> DeletePromptTemplate(int id, CancellationToken cancellationToken)
	{
		var command = new DeletePromptTemplateCommand(id);
		var result = await Mediator.Send(command, cancellationToken);
		return HandleResult(result);
	}

	/// <summary>
	/// Aktualizuje istniejący szablon promptu.
	/// </summary>
	[HttpPut("{id:int}")]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status400BadRequest)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType(StatusCodes.Status403Forbidden)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	public async Task<IActionResult> UpdatePromptTemplate(
		int id,
		[FromBody] UpdatePromptTemplateCommand command,
		CancellationToken cancellationToken)
	{
		var boundCommand = command with { Id = id };
		var result = await Mediator.Send(boundCommand, cancellationToken);
		return HandleResult(result);
	}
}
