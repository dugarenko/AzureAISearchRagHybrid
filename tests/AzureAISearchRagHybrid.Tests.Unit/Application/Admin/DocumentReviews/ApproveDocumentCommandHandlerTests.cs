using AzureAISearchRagHybrid.Application.Admin.DocumentReviews.Commands;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Enums;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.Extensions.Localization;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.DocumentReviews;

public partial class ApproveDocumentCommandHandlerTests
{
	private readonly Mock<IDocumentUploadRepository> _uploadsMock = new();
	private readonly Mock<ISourceDocumentRepository> _sourceDocsMock = new();
	private readonly Mock<IDataSourceRepository> _dataSourcesMock = new();
	private readonly Mock<ICurrentUserService> _currentUserMock = new();
	private readonly ApproveDocumentCommandHandler _handler;

	public ApproveDocumentCommandHandlerTests()
	{
		var localizer = new Mock<IStringLocalizer<ErrorMessages>>();
		localizer.Setup(l => l[It.IsAny<string>()])
			.Returns((string name) => new LocalizedString(name, name));
		localizer.Setup(l => l[It.IsAny<string>(), It.IsAny<object[]>()])
			.Returns((string name, object[] _) => new LocalizedString(name, name));

		_handler = new ApproveDocumentCommandHandler(
			_uploadsMock.Object,
			_sourceDocsMock.Object,
			_dataSourcesMock.Object,
			_currentUserMock.Object,
			localizer.Object);
	}

	private void SetupAdminUser(int userId = 99, string email = "admin@test.com")
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(true);
		_currentUserMock.Setup(u => u.IsInRole("Admin")).Returns(true);
		_currentUserMock.Setup(u => u.UserId).Returns(userId);
		_currentUserMock.Setup(u => u.Email).Returns(email);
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

	private static DataSource BuildDataSource(int id = 10) => new()
	{
		Id = id,
		Name = "Manual",
		DataSourceTypeId = 1,
		IsActive = true,
		IsDeleted = false,
		CreatedAt = DateTime.UtcNow,
		CreatedBy = "system",
		DataSourceType = new DataSourceType { Id = 1, Name = "Manual", DisplayName = "Manual" }
	};
}
