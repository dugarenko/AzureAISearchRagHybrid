using AzureAISearchRagHybrid.Application.Admin.DocumentReviews.Commands;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Enums;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.DocumentReviews;

public partial class ApproveDocumentCommandHandlerTests
{
	[Fact]
	public async Task Handle_AdminApprovesAwaitingDocument_ShouldReturnSuccess()
	{
		SetupAdminUser();
		var upload = BuildUpload(id: 1);
		var dataSource = BuildDataSource(id: 10);

		_uploadsMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(upload);
		_dataSourcesMock.Setup(r => r.GetByIdAsync(10, default)).ReturnsAsync(dataSource);
		_sourceDocsMock
			.Setup(r => r.AddAsync(It.IsAny<SourceDocument>(), default))
			.ReturnsAsync((SourceDocument sd, CancellationToken _) => sd);
		_uploadsMock.Setup(r => r.UpdateAsync(upload, default)).Returns(Task.CompletedTask);
		_uploadsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		var result = await _handler.Handle(new ApproveDocumentCommand(1, 10), default);

		result.IsSuccess.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_Approval_ShouldSetUploadStatusToApproved()
	{
		SetupAdminUser(userId: 99);
		var upload = BuildUpload(id: 1);
		var dataSource = BuildDataSource(id: 10);

		_uploadsMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(upload);
		_dataSourcesMock.Setup(r => r.GetByIdAsync(10, default)).ReturnsAsync(dataSource);
		_sourceDocsMock
			.Setup(r => r.AddAsync(It.IsAny<SourceDocument>(), default))
			.ReturnsAsync((SourceDocument sd, CancellationToken _) => sd);
		_uploadsMock.Setup(r => r.UpdateAsync(upload, default)).Returns(Task.CompletedTask);
		_uploadsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		await _handler.Handle(new ApproveDocumentCommand(1, 10), default);

		upload.Status.Should().Be((int)DocumentUploadStatus.Approved);
	}

	[Fact]
	public async Task Handle_Approval_ShouldSetReviewedByUserId()
	{
		SetupAdminUser(userId: 99);
		var upload = BuildUpload(id: 1);
		var dataSource = BuildDataSource(id: 10);

		_uploadsMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(upload);
		_dataSourcesMock.Setup(r => r.GetByIdAsync(10, default)).ReturnsAsync(dataSource);
		_sourceDocsMock
			.Setup(r => r.AddAsync(It.IsAny<SourceDocument>(), default))
			.ReturnsAsync((SourceDocument sd, CancellationToken _) => sd);
		_uploadsMock.Setup(r => r.UpdateAsync(upload, default)).Returns(Task.CompletedTask);
		_uploadsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		await _handler.Handle(new ApproveDocumentCommand(1, 10), default);

		upload.ReviewedByUserId.Should().Be(99);
	}

	[Fact]
	public async Task Handle_Approval_ShouldCreateSourceDocument()
	{
		SetupAdminUser();
		var upload = BuildUpload(id: 1);
		var dataSource = BuildDataSource(id: 10);

		_uploadsMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(upload);
		_dataSourcesMock.Setup(r => r.GetByIdAsync(10, default)).ReturnsAsync(dataSource);
		_sourceDocsMock
			.Setup(r => r.AddAsync(It.IsAny<SourceDocument>(), default))
			.ReturnsAsync((SourceDocument sd, CancellationToken _) => sd);
		_uploadsMock.Setup(r => r.UpdateAsync(upload, default)).Returns(Task.CompletedTask);
		_uploadsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		await _handler.Handle(new ApproveDocumentCommand(1, 10), default);

		_sourceDocsMock.Verify(r => r.AddAsync(It.IsAny<SourceDocument>(), default), Times.Once);
	}

	[Fact]
	public async Task Handle_Approval_ShouldSetModifiedAtAndModifiedBy()
	{
		SetupAdminUser(userId: 99, email: "admin@test.com");
		var upload = BuildUpload(id: 1);
		var dataSource = BuildDataSource(id: 10);

		_uploadsMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(upload);
		_dataSourcesMock.Setup(r => r.GetByIdAsync(10, default)).ReturnsAsync(dataSource);
		_sourceDocsMock
			.Setup(r => r.AddAsync(It.IsAny<SourceDocument>(), default))
			.ReturnsAsync((SourceDocument sd, CancellationToken _) => sd);
		_uploadsMock.Setup(r => r.UpdateAsync(upload, default)).Returns(Task.CompletedTask);
		_uploadsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		var before = DateTime.UtcNow;
		await _handler.Handle(new ApproveDocumentCommand(1, 10), default);

		upload.ModifiedAt.Should().BeOnOrAfter(before);
		upload.ModifiedBy.Should().Be("admin@test.com");
	}
}
