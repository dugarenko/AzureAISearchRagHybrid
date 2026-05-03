using AzureAISearchRagHybrid.Application.Admin.DocumentReviews.Commands;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Enums;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.Extensions.Localization;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.DocumentReviews;

public partial class RejectDocumentCommandHandlerTests
{
	private readonly Mock<IDocumentUploadRepository> _uploadsMock = new();
	private readonly Mock<ICurrentUserService> _currentUserMock = new();
	private readonly RejectDocumentCommandHandler _handler;

	public RejectDocumentCommandHandlerTests()
	{
		var localizer = new Mock<IStringLocalizer<ErrorMessages>>();
		localizer.Setup(l => l[It.IsAny<string>()])
			.Returns((string name) => new LocalizedString(name, name));
		localizer.Setup(l => l[It.IsAny<string>(), It.IsAny<object[]>()])
			.Returns((string name, object[] _) => new LocalizedString(name, name));

		_handler = new RejectDocumentCommandHandler(
			_uploadsMock.Object,
			_currentUserMock.Object,
			localizer.Object);
	}

	private void SetupAdminUser(int userId = 99)
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(true);
		_currentUserMock.Setup(u => u.IsInRole("Admin")).Returns(true);
		_currentUserMock.Setup(u => u.UserId).Returns(userId);
	}

	private static DocumentUpload BuildUpload(int id = 1, DocumentUploadStatus status = DocumentUploadStatus.AwaitingReview) => new()
	{
		Id = id,
		UploadedByUserId = 5,
		FileName = "doc.pdf",
		FileSizeBytes = 1024,
		ContentType = "application/pdf",
		RawContent = "content",
		Status = (int)status,
		CreatedAt = DateTime.UtcNow,
		CreatedBy = "user@test.com"
	};
}
