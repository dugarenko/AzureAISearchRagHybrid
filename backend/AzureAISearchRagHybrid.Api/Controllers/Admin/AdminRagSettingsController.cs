using AzureAISearchRagHybrid.Application.Admin.RagSettings.Commands;
using AzureAISearchRagHybrid.Application.Admin.RagSettings.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace AzureAISearchRagHybrid.Api.Controllers.Admin;

/// <summary>
/// Kontroler administracyjny do zarządzania konfiguracjami ustawień RAG (CRUD).
/// </summary>
[Authorize(Policy = "AdminOnly")]
[Route("api/v1/admin/rag-settings")]
public sealed class AdminRagSettingsController : ApiControllerBase
{
	/// <summary>
	/// Zwraca konfigurację ustawień RAG o podanym identyfikatorze.
	/// </summary>
	[HttpGet("{id:int}")]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType(StatusCodes.Status403Forbidden)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	public async Task<IActionResult> GetRagSettingById(int id, CancellationToken cancellationToken)
	{
		var query = new GetRagSettingByIdQuery(id);
		var result = await Mediator.Send(query, cancellationToken);
		return HandleResult(result);
	}

	/// <summary>
	/// Zwraca wszystkie konfiguracje ustawień RAG.
	/// </summary>
	[HttpGet]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType(StatusCodes.Status403Forbidden)]
	public async Task<IActionResult> GetRagSettings(CancellationToken cancellationToken)
	{
		var query = new GetRagSettingsQuery();
		var result = await Mediator.Send(query, cancellationToken);
		return HandleResult(result);
	}

	/// <summary>
	/// Tworzy nowy profil ustawień RAG.
	/// </summary>
	[HttpPost]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status400BadRequest)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType(StatusCodes.Status403Forbidden)]
	[ProducesResponseType(StatusCodes.Status409Conflict)]
	public async Task<IActionResult> CreateRagSettings(
		[FromBody] CreateRagSettingsCommand command,
		CancellationToken cancellationToken)
	{
		var result = await Mediator.Send(command, cancellationToken);
		return HandleResult(result);
	}

	/// <summary>
	/// Aktualizuje konfigurację ustawień RAG.
	/// </summary>
	[HttpPut("{id:int}")]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status400BadRequest)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType(StatusCodes.Status403Forbidden)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	public async Task<IActionResult> UpdateRagSettings(
		int id,
		[FromBody] UpdateRagSettingsCommand command,
		CancellationToken cancellationToken)
	{
		var boundCommand = command with { Id = id };
		var result = await Mediator.Send(boundCommand, cancellationToken);
		return HandleResult(result);
	}

	/// <summary>
	/// Usuwa profil ustawień RAG (niedozwolone dla profilu domyślnego).
	/// </summary>
	[HttpDelete("{id:int}")]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType(StatusCodes.Status400BadRequest)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType(StatusCodes.Status403Forbidden)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	public async Task<IActionResult> DeleteRagSettings(int id, CancellationToken cancellationToken)
	{
		var result = await Mediator.Send(new DeleteRagSettingsCommand(id), cancellationToken);
		return HandleResult(result);
	}
}
