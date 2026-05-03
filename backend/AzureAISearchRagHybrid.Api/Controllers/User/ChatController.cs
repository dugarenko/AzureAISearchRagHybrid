using AzureAISearchRagHybrid.Application.Chat.Commands;
using AzureAISearchRagHybrid.Application.Chat.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AzureAISearchRagHybrid.Api.Controllers.User;

/// <summary>
/// Kontroler obsługujący wysyłanie wiadomości w ramach konwersacji i odbieranie odpowiedzi AI.
/// </summary>
[Authorize]
[Route("api/v1/conversations/{conversationId:int}/messages")]
public sealed class ChatController : ApiControllerBase
{
	/// <summary>
	/// Wysyła wiadomość do konwersacji i zwraca odpowiedź wygenerowaną przez AI.
	/// </summary>
	[HttpPost]
	[ProducesResponseType(typeof(SendMessageResponse), StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status400BadRequest)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	public async Task<IActionResult> SendMessage(
		int conversationId,
		[FromBody] SendMessageRequest request,
		CancellationToken cancellationToken)
	{
		var command = new SendMessageCommand(
			conversationId,
			request.Question,
			request.SearchFilter);

		var result = await Mediator.Send(command, cancellationToken);
		return HandleResult(result);
	}
}
