using AzureAISearchRagHybrid.Application.Conversations.Commands;
using AzureAISearchRagHybrid.Application.Conversations.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AzureAISearchRagHybrid.Api.Controllers.User;

public sealed record RenameConversationRequest(string Title);

/// <summary>
/// Kontroler do zarządzania konwersacjami bieżącego użytkownika.
/// </summary>
[Authorize]
[Route("api/v1/conversations")]
public sealed class ConversationsController : ApiControllerBase
{
	/// <summary>
	/// Zwraca stronicowana listę konwersacji bieżącego użytkownika.
	/// </summary>
	[HttpGet]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	public async Task<IActionResult> GetConversations(
		[FromQuery] int page = 1,
		[FromQuery] int pageSize = 20,
		CancellationToken cancellationToken = default)
	{
		var query = new GetConversationsQuery(page, pageSize);
		var result = await Mediator.Send(query, cancellationToken);
		return HandleResult(result);
	}

	/// <summary>
	/// Zwraca pojedynczą konwersację o podanym identyfikatorze.
	/// </summary>
	[HttpGet("{id:int}")]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	public async Task<IActionResult> GetConversationById(int id, CancellationToken cancellationToken)
	{
		var query = new GetConversationByIdQuery(id);
		var result = await Mediator.Send(query, cancellationToken);
		return HandleResult(result);
	}

	/// <summary>
	/// Tworzy nową konwersację.
	/// </summary>
	[HttpPost]
	[ProducesResponseType(StatusCodes.Status201Created)]
	[ProducesResponseType(StatusCodes.Status400BadRequest)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	public async Task<IActionResult> CreateConversation(
		[FromBody] CreateConversationCommand command,
		CancellationToken cancellationToken)
	{
		var result = await Mediator.Send(command, cancellationToken);
		return HandleCreatedResult(result, nameof(GetConversationById), new { id = result.IsSuccess ? result.Value.Id : 0 });
	}

	/// <summary>
	/// Zmienia nazwę konwersacji.
	/// </summary>
	[HttpPatch("{id:int}")]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status400BadRequest)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType(StatusCodes.Status403Forbidden)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	public async Task<IActionResult> RenameConversation(
		int id,
		[FromBody] RenameConversationRequest request,
		CancellationToken cancellationToken)
	{
		var command = new RenameConversationCommand(id, request.Title);
		var result = await Mediator.Send(command, cancellationToken);
		return HandleResult(result);
	}

	/// <summary>
	/// Usuwa konwersację o podanym identyfikatorze.
	/// </summary>
	[HttpDelete("{id:int}")]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	public async Task<IActionResult> DeleteConversation(int id, CancellationToken cancellationToken)
	{
		var command = new DeleteConversationCommand(id);
		var result = await Mediator.Send(command, cancellationToken);
		return HandleResult(result);
	}
}
