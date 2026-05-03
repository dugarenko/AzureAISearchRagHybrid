using AzureAISearchRagHybrid.Application.Documents.Queries.GetMyDocuments;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Enums;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Documents;

public partial class GetMyDocumentsQueryHandlerTests
{
	private readonly Mock<IDocumentUploadRepository> _uploadsMock = new();
	private readonly Mock<ICurrentUserService> _currentUserMock = new();
	private readonly GetMyDocumentsQueryHandler _handler;

	public GetMyDocumentsQueryHandlerTests()
	{
		_handler = new GetMyDocumentsQueryHandler(_uploadsMock.Object, _currentUserMock.Object);
	}

	private void SetupAuthenticatedUser(int userId = 1)
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(true);
		_currentUserMock.Setup(u => u.UserId).Returns(userId);
	}

	private static DocumentUpload BuildUpload(int id, int userId = 1) => new()
	{
		Id = id,
		FileName = $"file{id}.pdf",
		FileSizeBytes = 1000,
		ContentType = "application/pdf",
		RawContent = "content",
		Status = (int)DocumentUploadStatus.AwaitingReview,
		UploadedByUserId = userId,
		CreatedAt = DateTime.UtcNow,
		CreatedBy = "user",
		UploadedByUser = new User
		{
			Id = userId,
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
