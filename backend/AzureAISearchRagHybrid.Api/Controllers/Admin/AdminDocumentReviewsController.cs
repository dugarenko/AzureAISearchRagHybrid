using AzureAISearchRagHybrid.Application.Admin.DocumentReviews.Commands;
using AzureAISearchRagHybrid.Application.Admin.DocumentReviews.Queries;
using AzureAISearchRagHybrid.Core.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AzureAISearchRagHybrid.Api.Controllers.Admin;

/// <summary>
/// Kontroler administracyjny do przeglądu i zatwierdzania przesłanych dokumentów.
/// </summary>
[Authorize(Policy = "AdminOnly")]
[Route("api/v1/admin/document-reviews")]
public sealed class AdminDocumentReviewsController : ApiControllerBase
{
	/// <summary>
	/// Zwraca stronicowaną listę prześlą dokumentów filtrowaną po statusie (domyślnie: AwaitingReview).
	/// </summary>
	[HttpGet]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType(StatusCodes.Status403Forbidden)]
	public async Task<IActionResult> GetReviewQueue(
		[FromQuery] int page = 1,
		[FromQuery] int pageSize = 20,
		[FromQuery] DocumentUploadStatus status = DocumentUploadStatus.AwaitingReview,
		CancellationToken cancellationToken = default)
	{
		var result = await Mediator.Send(new GetReviewQueueQuery(page, pageSize, status), cancellationToken);
		return HandleResult(result);
	}

	/// <summary>
	/// Zwraca pełne szczegóły przesłanego dokumentu wraz z jego zawartością.
	/// </summary>
	[HttpGet("{id:int}")]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType(StatusCodes.Status403Forbidden)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	public async Task<IActionResult> GetReviewDetail(int id, CancellationToken cancellationToken)
	{
		var result = await Mediator.Send(new GetReviewDetailQuery(id), cancellationToken);
		return HandleResult(result);
	}

	/// <summary>
	/// Zatwierdza prześlany dokument i tworzy oczekujący SourceDocument do indeksowania.
	/// </summary>
	[HttpPost("{id:int}/approve")]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType(StatusCodes.Status403Forbidden)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	[ProducesResponseType(StatusCodes.Status409Conflict)]
	public async Task<IActionResult> ApproveDocument(
		int id,
		[FromBody] ApproveDocumentRequest request,
		CancellationToken cancellationToken)
	{
		var result = await Mediator.Send(new ApproveDocumentCommand(id, request.DataSourceId), cancellationToken);
		return HandleResult(result);
	}

	/// <summary>
	/// Odrzuca prześlany dokument z obowiązkowym podaniem powodu.
	/// </summary>
	[HttpPost("{id:int}/reject")]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType(StatusCodes.Status400BadRequest)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType(StatusCodes.Status403Forbidden)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	[ProducesResponseType(StatusCodes.Status409Conflict)]
	public async Task<IActionResult> RejectDocument(
		int id,
		[FromBody] RejectDocumentRequest request,
		CancellationToken cancellationToken)
	{
		var result = await Mediator.Send(new RejectDocumentCommand(id, request.Reason), cancellationToken);
		return HandleResult(result);
	}
}

public sealed record ApproveDocumentRequest(int DataSourceId);
public sealed record RejectDocumentRequest(string Reason);
