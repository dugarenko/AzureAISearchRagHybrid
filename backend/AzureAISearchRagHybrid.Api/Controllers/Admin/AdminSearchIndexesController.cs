using AzureAISearchRagHybrid.Application.Admin.SearchIndexes.Commands;
using AzureAISearchRagHybrid.Application.Admin.SearchIndexes.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AzureAISearchRagHybrid.Api.Controllers.Admin;

/// <summary>
/// Kontroler administracyjny do zarządzania indeksami wyszukiwania Azure AI Search (CRUD).
/// </summary>
[Authorize(Policy = "AdminOnly")]
[Route("api/v1/admin/search-indexes")]
public sealed class AdminSearchIndexesController : ApiControllerBase
{
	/// <summary>Zwraca wszystkie indeksy wyszukiwania.</summary>
	[HttpGet]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType(StatusCodes.Status403Forbidden)]
	public async Task<IActionResult> GetSearchIndexes(CancellationToken cancellationToken)
	{
		var result = await Mediator.Send(new GetSearchIndexesQuery(), cancellationToken);
		return HandleResult(result);
	}

	/// <summary>Zwraca indeks wyszukiwania o podanym identyfikatorze.</summary>
	[HttpGet("{id:int}")]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType(StatusCodes.Status403Forbidden)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	public async Task<IActionResult> GetSearchIndex(int id, CancellationToken cancellationToken)
	{
		var result = await Mediator.Send(new GetSearchIndexByIdQuery(id), cancellationToken);
		return HandleResult(result);
	}

	/// <summary>Tworzy nowy indeks wyszukiwania.</summary>
	[HttpPost]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status400BadRequest)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType(StatusCodes.Status403Forbidden)]
	[ProducesResponseType(StatusCodes.Status409Conflict)]
	public async Task<IActionResult> CreateSearchIndex(
		[FromBody] CreateSearchIndexCommand command,
		CancellationToken cancellationToken)
	{
		var result = await Mediator.Send(command, cancellationToken);
		return HandleResult(result);
	}

	/// <summary>Aktualizuje istniejący indeks wyszukiwania.</summary>
	[HttpPut("{id:int}")]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status400BadRequest)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType(StatusCodes.Status403Forbidden)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	[ProducesResponseType(StatusCodes.Status409Conflict)]
	public async Task<IActionResult> UpdateSearchIndex(
		int id,
		[FromBody] UpdateSearchIndexCommand command,
		CancellationToken cancellationToken)
	{
		var boundCommand = command with { Id = id };
		var result = await Mediator.Send(boundCommand, cancellationToken);
		return HandleResult(result);
	}

	/// <summary>Usuwa indeks wyszukiwania (tylko jeśli nie jest powiązany z żadnymi ustawieniami RAG).</summary>
	[HttpDelete("{id:int}")]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType(StatusCodes.Status400BadRequest)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType(StatusCodes.Status403Forbidden)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	public async Task<IActionResult> DeleteSearchIndex(int id, CancellationToken cancellationToken)
	{
		var result = await Mediator.Send(new DeleteSearchIndexCommand(id), cancellationToken);
		return HandleResult(result);
	}
}
