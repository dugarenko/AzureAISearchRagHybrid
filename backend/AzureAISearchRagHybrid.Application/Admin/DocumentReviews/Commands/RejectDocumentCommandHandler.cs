using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Enums;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using AzureAISearchRagHybrid.Localization.Resources;
using MediatR;
using Microsoft.Extensions.Localization;

namespace AzureAISearchRagHybrid.Application.Admin.DocumentReviews.Commands;

/// <summary>
/// Obsługuje polecenie <see cref="RejectDocumentCommand"/>.
/// Zmienia status dokumentu na odrzucony i zapisuje powód odrzucenia. Wymaga roli Admin.
/// </summary>
public sealed class RejectDocumentCommandHandler : IRequestHandler<RejectDocumentCommand, Result>
{
	private readonly IDocumentUploadRepository _uploads;
	private readonly ICurrentUserService _currentUser;
	private readonly IStringLocalizer<ErrorMessages> _localizer;

	public RejectDocumentCommandHandler(
		IDocumentUploadRepository uploads,
		ICurrentUserService currentUser,
		IStringLocalizer<ErrorMessages> localizer)
	{
		_uploads = uploads;
		_currentUser = currentUser;
		_localizer = localizer;
	}

	public async Task<Result> Handle(RejectDocumentCommand request, CancellationToken cancellationToken)
	{
		if (!_currentUser.IsAuthenticated || !_currentUser.IsInRole("Admin"))
		{
			return Result.Failure(Error.Forbidden);
		}

		var upload = await _uploads.GetByIdAsync(request.Id, cancellationToken);
		if (upload is null)
		{
			return Result.Failure(Error.NotFound(nameof(DocumentUpload), request.Id));
		}

		if (upload.Status != (int)DocumentUploadStatus.AwaitingReview)
		{
			return Result.Failure(new Error(
				nameof(ErrorMessages.DocumentUpload_InvalidStatus).Replace("_", "."),
				_localizer[nameof(ErrorMessages.DocumentUpload_InvalidStatus), (DocumentUploadStatus)upload.Status],
				ErrorType.Conflict));
		}

		var now = DateTime.UtcNow;
		var userEmail = _currentUser.Email ?? "system";

		upload.Status = (int)DocumentUploadStatus.Rejected;
		upload.RejectionReason = request.Reason.Trim();
		upload.ReviewedByUserId = _currentUser.UserId;
		upload.ReviewedAt = now;
		upload.ModifiedAt = now;
		upload.ModifiedBy = userEmail;

		await _uploads.UpdateAsync(upload, cancellationToken);
		await _uploads.SaveChangesAsync(cancellationToken);

		return Result.Success();
	}
}
