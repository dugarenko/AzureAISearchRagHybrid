using AzureAISearchRagHybrid.Application.Documents.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Enums;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Documents.Commands.UploadDocument;

/// <summary>
/// Obsługuje polecenie <see cref="UploadDocumentCommand"/>.
/// Zapisuje przesłany dokument w bazie danych ze statusem <c>AwaitingReview</c>.
/// </summary>
public sealed class UploadDocumentCommandHandler
	: IRequestHandler<UploadDocumentCommand, Result<DocumentUploadDto>>
{
	private readonly IDocumentUploadRepository _uploads;
	private readonly ICurrentUserService _currentUser;

	public UploadDocumentCommandHandler(
		IDocumentUploadRepository uploads,
		ICurrentUserService currentUser)
	{
		_uploads = uploads;
		_currentUser = currentUser;
	}

	public async Task<Result<DocumentUploadDto>> Handle(
		UploadDocumentCommand request,
		CancellationToken cancellationToken)
	{
		if (!_currentUser.IsAuthenticated || _currentUser.UserId is null)
		{
			return Result.Failure<DocumentUploadDto>(Error.Unauthorized);
		}

		var now = DateTime.UtcNow;
		var userEmail = _currentUser.Email ?? "system";

		var upload = new DocumentUpload
		{
			UploadedByUserId = _currentUser.UserId.Value,
			FileName = request.FileName.Trim(),
			FileSizeBytes = request.FileSizeBytes,
			ContentType = request.ContentType,
			RawContent = request.Content,
			Status = (int)DocumentUploadStatus.AwaitingReview,
			CreatedAt = now,
			CreatedBy = userEmail
		};

		await _uploads.AddAsync(upload, cancellationToken);
		await _uploads.SaveChangesAsync(cancellationToken);

		return Result.Success(upload.ToDto());
	}
}
