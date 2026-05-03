using AzureAISearchRagHybrid.Application.Admin.SearchIndexes.Queries;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.SearchIndexes;

public partial class GetSearchIndexByIdQueryHandlerTests
{
	[Fact]
	public async Task Handle_NotAdmin_ShouldReturnForbidden()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(false);
		_currentUserMock.Setup(u => u.IsInRole("Admin")).Returns(false);

		var result = await _handler.Handle(new GetSearchIndexByIdQuery(1), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Unauthorized);
	}

	[Fact]
	public async Task Handle_IndexNotFound_ShouldReturnNotFound()
	{
		SetupAdminUser();
		_searchIndexesMock.Setup(r => r.GetByIdAsync(99, default)).ReturnsAsync((SearchIndex?)null);

		var result = await _handler.Handle(new GetSearchIndexByIdQuery(99), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.NotFound);
	}
}
