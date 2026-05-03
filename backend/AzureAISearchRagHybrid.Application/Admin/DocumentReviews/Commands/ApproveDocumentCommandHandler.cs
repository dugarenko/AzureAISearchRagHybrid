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
/// Obsługuje polecenie <see cref="ApproveDocumentCommand"/>.
/// Zmienia status dokumentu na zatwierdzony i tworzy dokument źródłowy. Wymaga roli Admin.
/// </summary>
public sealed class ApproveDocumentCommandHandler : IRequestHandler<ApproveDocumentCommand, Result>
{
	private readonly IDocumentUploadRepository _uploads;
	private readonly ISourceDocumentRepository _sourceDocs;
	private readonly IDataSourceRepository _dataSources;
	private readonly ICurrentUserService _currentUser;
	private readonly IStringLocalizer<ErrorMessages> _localizer;

	public ApproveDocumentCommandHandler(
		IDocumentUploadRepository uploads,
		ISourceDocumentRepository sourceDocs,
		IDataSourceRepository dataSources,
		ICurrentUserService currentUser,
		IStringLocalizer<ErrorMessages> localizer)
	{
		_uploads = uploads;
		_sourceDocs = sourceDocs;
		_dataSources = dataSources;
		_currentUser = currentUser;
		_localizer = localizer;
	}

	public async Task<Result> Handle(ApproveDocumentCommand request, CancellationToken cancellationToken)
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

		var dataSource = await _dataSources.GetByIdAsync(request.DataSourceId, cancellationToken);
		if (dataSource is null)
		{
			return Result.Failure(Error.NotFound(nameof(DataSource), request.DataSourceId));
		}

		var now = DateTime.UtcNow;
		var userEmail = _currentUser.Email ?? "system";

		// Mark upload as approved
		upload.Status = (int)DocumentUploadStatus.Approved;
		upload.ReviewedByUserId = _currentUser.UserId;
		upload.ReviewedAt = now;
		upload.ModifiedAt = now;
		upload.ModifiedBy = userEmail;

		await _uploads.UpdateAsync(upload, cancellationToken);

		// Create a pending SourceDocument so the import job can pick it up
		var sourceDoc = new SourceDocument
		{
			DataSourceId = dataSource.Id,
			ExternalId = upload.Id.ToString(),
			Title = upload.FileName,
			Status = (int)SourceDocumentStatus.Pending,
			IsActive = true,
			UploadedByUserId = upload.UploadedByUserId,
			CreatedAt = now,
			CreatedBy = userEmail
		};

		await _sourceDocs.AddAsync(sourceDoc, cancellationToken);

		// Link the upload to the newly created source document after SaveChanges
		await _uploads.SaveChangesAsync(cancellationToken);

		upload.SourceDocumentId = sourceDoc.Id;
		await _uploads.UpdateAsync(upload, cancellationToken);
		await _uploads.SaveChangesAsync(cancellationToken);

		return Result.Success();
	}
}
