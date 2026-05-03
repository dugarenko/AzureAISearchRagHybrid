using AzureAISearchRagHybrid.Application.Admin.DocumentReviews.Commands;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Enums;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.DocumentReviews;

public partial class ApproveDocumentCommandHandlerTests
{
	[Fact]
	public async Task Handle_NotAdmin_ShouldReturnForbidden()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(false);
		_currentUserMock.Setup(u => u.IsInRole("Admin")).Returns(false);

		var result = await _handler.Handle(new ApproveDocumentCommand(1, 10), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Unauthorized);
	}

	[Fact]
	public async Task Handle_UploadNotFound_ShouldReturnNotFound()
	{
		SetupAdminUser();
		_uploadsMock.Setup(r => r.GetByIdAsync(99, default)).ReturnsAsync((DocumentUpload?)null);

		var result = await _handler.Handle(new ApproveDocumentCommand(99, 10), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.NotFound);
	}

	[Fact]
	public async Task Handle_DataSourceNotFound_ShouldReturnNotFound()
	{
		SetupAdminUser();
		var upload = BuildUpload(id: 1);
		_uploadsMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(upload);
		_dataSourcesMock.Setup(r => r.GetByIdAsync(99, default)).ReturnsAsync((DataSource?)null);

		var result = await _handler.Handle(new ApproveDocumentCommand(1, 99), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.NotFound);
	}

	[Theory]
	[InlineData(DocumentUploadStatus.Approved)]
	[InlineData(DocumentUploadStatus.Rejected)]
	public async Task Handle_UploadNotAwaitingReview_ShouldReturnConflict(DocumentUploadStatus status)
	{
		SetupAdminUser();
		var upload = BuildUpload(id: 1, status: status);
		_uploadsMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(upload);

		var result = await _handler.Handle(new ApproveDocumentCommand(1, 10), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Conflict);
		result.Error.Code.Should().Be("DocumentUpload.InvalidStatus");
	}
}
