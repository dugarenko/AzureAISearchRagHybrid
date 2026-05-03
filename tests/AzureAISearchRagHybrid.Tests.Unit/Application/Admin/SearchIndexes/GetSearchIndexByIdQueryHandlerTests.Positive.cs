using AzureAISearchRagHybrid.Application.Admin.SearchIndexes.Queries;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.SearchIndexes;

public partial class GetSearchIndexByIdQueryHandlerTests
{
	[Fact]
	public async Task Handle_AdminRequestsExistingIndex_ShouldReturnSuccess()
	{
		SetupAdminUser();
		_searchIndexesMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(BuildSearchIndex());

		var result = await _handler.Handle(new GetSearchIndexByIdQuery(1), default);

		result.IsSuccess.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_ExistingIndex_ShouldReturnCorrectDto()
	{
		SetupAdminUser();
		_searchIndexesMock.Setup(r => r.GetByIdAsync(3, default))
			.ReturnsAsync(BuildSearchIndex(3, "production-index"));

		var result = await _handler.Handle(new GetSearchIndexByIdQuery(3), default);

		result.Value.Id.Should().Be(3);
		result.Value.Name.Should().Be("production-index");
		result.Value.IndexSchema.Should().Be("{\"version\":1}");
	}
}
