using AzureAISearchRagHybrid.Application.Admin.AiModels.Commands;
using AzureAISearchRagHybrid.Application.Admin.AiModels.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AzureAISearchRagHybrid.Api.Controllers.Admin;

/// <summary>
/// Kontroler administracyjny do zarządzania modelami AI (CRUD).
/// </summary>
[Authorize(Policy = "AdminOnly")]
[Route("api/v1/admin/ai-models")]
public sealed class AdminAiModelsController : ApiControllerBase
{
	/// <summary>
	/// Zwraca aktywne modele AI pogrupowane według typu (do list rozwijanych).
	/// </summary>
	[HttpGet]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType(StatusCodes.Status403Forbidden)]
	public async Task<IActionResult> GetAiModels(CancellationToken cancellationToken)
	{
		var result = await Mediator.Send(new GetAiModelsQuery(), cancellationToken);
		return HandleResult(result);
	}

	/// <summary>
	/// Zwraca wszystkie modele AI (w tym nieaktywne) jako płaską listę – na stronę zarządzania.
	/// </summary>
	[HttpGet("all")]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType(StatusCodes.Status403Forbidden)]
	public async Task<IActionResult> GetAllAiModels(CancellationToken cancellationToken)
	{
		var result = await Mediator.Send(new GetAllAiModelsQuery(), cancellationToken);
		return HandleResult(result);
	}

	/// <summary>Tworzy nowy model AI.</summary>
	[HttpPost]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status400BadRequest)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType(StatusCodes.Status403Forbidden)]
	[ProducesResponseType(StatusCodes.Status409Conflict)]
	public async Task<IActionResult> CreateAiModel(
		[FromBody] CreateAiModelCommand command,
		CancellationToken cancellationToken)
	{
		var result = await Mediator.Send(command, cancellationToken);
		return HandleResult(result);
	}

	/// <summary>Aktualizuje istniejący model AI.</summary>
	[HttpPut("{id:int}")]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status400BadRequest)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType(StatusCodes.Status403Forbidden)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	public async Task<IActionResult> UpdateAiModel(
		int id,
		[FromBody] UpdateAiModelCommand command,
		CancellationToken cancellationToken)
	{
		var boundCommand = command with { Id = id };
		var result = await Mediator.Send(boundCommand, cancellationToken);
		return HandleResult(result);
	}

	/// <summary>Usuwa model AI (tylko jeśli nie jest powiązany z żadnymi ustawieniami RAG).</summary>
	[HttpDelete("{id:int}")]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType(StatusCodes.Status400BadRequest)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType(StatusCodes.Status403Forbidden)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	public async Task<IActionResult> DeleteAiModel(int id, CancellationToken cancellationToken)
	{
		var result = await Mediator.Send(new DeleteAiModelCommand(id), cancellationToken);
		return HandleResult(result);
	}
}
