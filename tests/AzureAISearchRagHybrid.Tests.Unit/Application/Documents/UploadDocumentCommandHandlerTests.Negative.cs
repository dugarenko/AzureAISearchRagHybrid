using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Documents;

public partial class UploadDocumentCommandHandlerTests
{
	[Fact]
	public async Task Handle_NotAuthenticated_ShouldReturnUnauthorized()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(false);
		_currentUserMock.Setup(u => u.UserId).Returns((int?)null);

		var result = await _handler.Handle(BuildCommand(), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Unauthorized);
	}

	[Fact]
	public async Task Handle_NotAuthenticated_ShouldNotCallAddAsync()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(false);
		_currentUserMock.Setup(u => u.UserId).Returns((int?)null);

		await _handler.Handle(BuildCommand(), default);

		_uploadsMock.Verify(r => r.AddAsync(It.IsAny<DocumentUpload>(), It.IsAny<CancellationToken>()), Times.Never);
	}
}
