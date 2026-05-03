using AzureAISearchRagHybrid.Application.Admin.Users.Commands;
using AzureAISearchRagHybrid.Application.Admin.Users.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AzureAISearchRagHybrid.Api.Controllers.Admin;

/// <summary>
/// Kontroler administracyjny do zarządzania kontami użytkowników.
/// </summary>
[Authorize(Policy = "AdminOnly")]
[Route("api/v1/admin/users")]
public sealed class AdminUsersController : ApiControllerBase
{
	/// <summary>
	/// Zwraca stronicowana listę użytkowników.
	/// </summary>
	[HttpGet]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType(StatusCodes.Status403Forbidden)]
	public async Task<IActionResult> GetUsers(
		[FromQuery] int page = 1,
		[FromQuery] int pageSize = 10,
		[FromQuery] bool includeInactive = false,
		CancellationToken cancellationToken = default)
	{
		var query = new GetUsersQuery { Page = page, PageSize = pageSize, IncludeInactive = includeInactive };
		var result = await Mediator.Send(query, cancellationToken);
		return HandleResult(result);
	}

	/// <summary>
	/// Blokuje konto użytkownika, uniemożliwiając mu logowanie.
	/// </summary>
	[HttpPost("{id:int}/block")]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType(StatusCodes.Status403Forbidden)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	[ProducesResponseType(StatusCodes.Status409Conflict)]
	public async Task<IActionResult> BlockUser(int id, CancellationToken cancellationToken)
	{
		var result = await Mediator.Send(new BlockUserCommand(id), cancellationToken);
		return HandleResult(result);
	}

	/// <summary>
	/// Odblokowuje wcześniej zablokowane konto użytkownika.
	/// </summary>
	[HttpPost("{id:int}/unblock")]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType(StatusCodes.Status403Forbidden)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	[ProducesResponseType(StatusCodes.Status409Conflict)]
	public async Task<IActionResult> UnblockUser(int id, CancellationToken cancellationToken)
	{
		var result = await Mediator.Send(new UnblockUserCommand(id), cancellationToken);
		return HandleResult(result);
	}
}
