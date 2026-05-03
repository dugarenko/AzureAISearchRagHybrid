using AzureAISearchRagHybrid.Application.Documents.Commands.UploadDocument;
using AzureAISearchRagHybrid.Application.Documents.Queries.GetMyDocuments;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AzureAISearchRagHybrid.Api.Controllers.User;

/// <summary>
/// Kontroler do zarządzania dokumentami przesłanymi przez bieżącego użytkownika.
/// </summary>
[Authorize]
[Route("api/v1/documents")]
public sealed class DocumentsController : ApiControllerBase
{
	/// <summary>
	/// Zwraca stronicowana listę dokumentów przesłanych przez bieżącego użytkownika.
	/// </summary>
	[HttpGet]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	public async Task<IActionResult> GetMyDocuments(
		[FromQuery] int page = 1,
		[FromQuery] int pageSize = 20,
		CancellationToken cancellationToken = default)
	{
		var result = await Mediator.Send(new GetMyDocumentsQuery(page, pageSize), cancellationToken);
		return HandleResult(result);
	}

	/// <summary>
	/// Przesła dokument do przeglądu przez administratora.
	/// </summary>
	[HttpPost]
	[ProducesResponseType(StatusCodes.Status201Created)]
	[ProducesResponseType(StatusCodes.Status400BadRequest)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	public async Task<IActionResult> UploadDocument(
		[FromBody] UploadDocumentCommand command,
		CancellationToken cancellationToken)
	{
		var result = await Mediator.Send(command, cancellationToken);
		return HandleCreatedResult(result, nameof(GetMyDocuments));
	}
}
