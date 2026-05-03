using AzureAISearchRagHybrid.Application.Admin.DocumentReviews.Queries;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Enums;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.DocumentReviews;

public partial class GetReviewDetailQueryHandlerTests
{
	private readonly Mock<IDocumentUploadRepository> _uploadsMock = new();
	private readonly Mock<ICurrentUserService> _currentUserMock = new();
	private readonly GetReviewDetailQueryHandler _handler;

	public GetReviewDetailQueryHandlerTests()
	{
		_handler = new GetReviewDetailQueryHandler(_uploadsMock.Object, _currentUserMock.Object);
	}

	private void SetupAdminUser()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(true);
		_currentUserMock.Setup(u => u.IsInRole("Admin")).Returns(true);
	}

	private static DocumentUpload BuildUpload(int id = 1, string fileName = "doc.pdf") => new()
	{
		Id = id,
		FileName = fileName,
		FileSizeBytes = 2048,
		ContentType = "application/pdf",
		RawContent = "raw text content",
		Status = (int)DocumentUploadStatus.AwaitingReview,
		UploadedByUserId = 1,
		CreatedAt = DateTime.UtcNow,
		CreatedBy = "user@test.com",
		UploadedByUser = new User
		{
			Id = 1,
			Email = "user@test.com",
			FirstName = "Jan",
			LastName = "K",
			IsActive = true,
			IsBlocked = false,
			PasswordHash = "hash",
			CreatedAt = DateTime.UtcNow,
			CreatedBy = "system"
		}
	};
}
