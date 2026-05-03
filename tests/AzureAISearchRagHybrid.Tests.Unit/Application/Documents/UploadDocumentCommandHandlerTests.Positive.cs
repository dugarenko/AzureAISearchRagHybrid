using AzureAISearchRagHybrid.Application.Documents.Commands.UploadDocument;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Enums;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Documents;

public partial class UploadDocumentCommandHandlerTests
{
	[Fact]
	public async Task Handle_AuthenticatedUser_ShouldReturnSuccess()
	{
		SetupAuthenticatedUser();
		_uploadsMock
			.Setup(r => r.AddAsync(It.IsAny<DocumentUpload>(), default))
			.ReturnsAsync((DocumentUpload d, CancellationToken _) => d);
		_uploadsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		var result = await _handler.Handle(BuildCommand(), default);

		result.IsSuccess.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_AuthenticatedUser_ShouldSetStatusToAwaitingReview()
	{
		SetupAuthenticatedUser(userId: 7);
		DocumentUpload? captured = null;
		_uploadsMock
			.Setup(r => r.AddAsync(It.IsAny<DocumentUpload>(), default))
			.Callback<DocumentUpload, CancellationToken>((d, _) => captured = d)
			.ReturnsAsync((DocumentUpload d, CancellationToken _) => d);
		_uploadsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		await _handler.Handle(BuildCommand(), default);

		captured!.Status.Should().Be((int)DocumentUploadStatus.AwaitingReview);
	}

	[Fact]
	public async Task Handle_AuthenticatedUser_ShouldTrimFileName()
	{
		SetupAuthenticatedUser(userId: 1);
		DocumentUpload? captured = null;
		_uploadsMock
			.Setup(r => r.AddAsync(It.IsAny<DocumentUpload>(), default))
			.Callback<DocumentUpload, CancellationToken>((d, _) => captured = d)
			.ReturnsAsync((DocumentUpload d, CancellationToken _) => d);
		_uploadsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		await _handler.Handle(BuildCommand("  my file.pdf  "), default);

		captured!.FileName.Should().Be("my file.pdf");
	}

	[Fact]
	public async Task Handle_AuthenticatedUser_ShouldSetUploadedByUserId()
	{
		SetupAuthenticatedUser(userId: 42);
		DocumentUpload? captured = null;
		_uploadsMock
			.Setup(r => r.AddAsync(It.IsAny<DocumentUpload>(), default))
			.Callback<DocumentUpload, CancellationToken>((d, _) => captured = d)
			.ReturnsAsync((DocumentUpload d, CancellationToken _) => d);
		_uploadsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		await _handler.Handle(BuildCommand(), default);

		captured!.UploadedByUserId.Should().Be(42);
	}

	[Fact]
	public async Task Handle_NullEmail_ShouldUseSystemAsCreatedBy()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(true);
		_currentUserMock.Setup(u => u.UserId).Returns(1);
		_currentUserMock.Setup(u => u.Email).Returns((string?)null);

		DocumentUpload? captured = null;
		_uploadsMock
			.Setup(r => r.AddAsync(It.IsAny<DocumentUpload>(), default))
			.Callback<DocumentUpload, CancellationToken>((d, _) => captured = d)
			.ReturnsAsync((DocumentUpload d, CancellationToken _) => d);
		_uploadsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		await _handler.Handle(BuildCommand(), default);

		captured!.CreatedBy.Should().Be("system");
	}

	[Fact]
	public async Task Handle_FileSizeOne_ShouldSucceed()
	{
		SetupAuthenticatedUser();
		_uploadsMock
			.Setup(r => r.AddAsync(It.IsAny<DocumentUpload>(), default))
			.ReturnsAsync((DocumentUpload d, CancellationToken _) => d);
		_uploadsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		var result = await _handler.Handle(new UploadDocumentCommand("doc.pdf", 1, "application/pdf", "c"), default);

		result.IsSuccess.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_AuthenticatedUser_ShouldSetCreatedAt()
	{
		var before = DateTime.UtcNow;
		SetupAuthenticatedUser();
		DocumentUpload? captured = null;
		_uploadsMock
			.Setup(r => r.AddAsync(It.IsAny<DocumentUpload>(), default))
			.Callback<DocumentUpload, CancellationToken>((d, _) => captured = d)
			.ReturnsAsync((DocumentUpload d, CancellationToken _) => d);
		_uploadsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		await _handler.Handle(BuildCommand(), default);

		captured!.CreatedAt.Should().BeOnOrAfter(before);
	}
}
