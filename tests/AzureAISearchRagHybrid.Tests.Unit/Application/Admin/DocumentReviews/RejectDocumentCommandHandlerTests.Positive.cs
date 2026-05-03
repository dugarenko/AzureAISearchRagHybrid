using AzureAISearchRagHybrid.Application.Admin.DocumentReviews.Commands;
using AzureAISearchRagHybrid.Core.Enums;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.DocumentReviews;

public partial class RejectDocumentCommandHandlerTests
{
	[Fact]
	public async Task Handle_AdminRejectsAwaitingDocument_ShouldReturnSuccess()
	{
		SetupAdminUser();
		var upload = BuildUpload(id: 1);
		_uploadsMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(upload);
		_uploadsMock.Setup(r => r.UpdateAsync(upload, default)).Returns(Task.CompletedTask);
		_uploadsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		var result = await _handler.Handle(new RejectDocumentCommand(1, "  Bad content  "), default);

		result.IsSuccess.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_Rejection_ShouldSetStatusToRejected()
	{
		SetupAdminUser();
		var upload = BuildUpload(id: 1);
		_uploadsMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(upload);
		_uploadsMock.Setup(r => r.UpdateAsync(upload, default)).Returns(Task.CompletedTask);
		_uploadsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		await _handler.Handle(new RejectDocumentCommand(1, "Bad content"), default);

		upload.Status.Should().Be((int)DocumentUploadStatus.Rejected);
	}

	[Fact]
	public async Task Handle_Rejection_ShouldTrimRejectionReason()
	{
		SetupAdminUser();
		var upload = BuildUpload(id: 1);
		_uploadsMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(upload);
		_uploadsMock.Setup(r => r.UpdateAsync(upload, default)).Returns(Task.CompletedTask);
		_uploadsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		await _handler.Handle(new RejectDocumentCommand(1, "  Invalid document  "), default);

		upload.RejectionReason.Should().Be("Invalid document");
	}

	[Fact]
	public async Task Handle_Rejection_ShouldSetReviewedByUserId()
	{
		SetupAdminUser(userId: 88);
		var upload = BuildUpload(id: 1);
		_uploadsMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(upload);
		_uploadsMock.Setup(r => r.UpdateAsync(upload, default)).Returns(Task.CompletedTask);
		_uploadsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		await _handler.Handle(new RejectDocumentCommand(1, "reason"), default);

		upload.ReviewedByUserId.Should().Be(88);
	}

	[Fact]
	public async Task Handle_Rejection_ShouldSetModifiedAtAndModifiedBy()
	{
		SetupAdminUser(userId: 99);
		_currentUserMock.Setup(u => u.Email).Returns("admin@test.com");
		var upload = BuildUpload(id: 1);
		_uploadsMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(upload);
		_uploadsMock.Setup(r => r.UpdateAsync(upload, default)).Returns(Task.CompletedTask);
		_uploadsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		var before = DateTime.UtcNow;
		await _handler.Handle(new RejectDocumentCommand(1, "reason"), default);

		upload.ModifiedAt.Should().BeOnOrAfter(before);
		upload.ModifiedBy.Should().Be("admin@test.com");
	}
}
