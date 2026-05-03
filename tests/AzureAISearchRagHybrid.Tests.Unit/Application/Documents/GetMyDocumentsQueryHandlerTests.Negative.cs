using AzureAISearchRagHybrid.Application.Documents.Queries.GetMyDocuments;
using AzureAISearchRagHybrid.Core.Common;
using FluentAssertions;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Documents;

public partial class GetMyDocumentsQueryHandlerTests
{
	[Fact]
	public async Task Handle_NotAuthenticated_ShouldReturnUnauthorized()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(false);
		_currentUserMock.Setup(u => u.UserId).Returns((int?)null);

		var result = await _handler.Handle(new GetMyDocumentsQuery(), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Unauthorized);
	}

	[Fact]
	public async Task Handle_NullUserId_ShouldReturnUnauthorized()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(true);
		_currentUserMock.Setup(u => u.UserId).Returns((int?)null);

		var result = await _handler.Handle(new GetMyDocumentsQuery(), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Unauthorized);
	}
}
