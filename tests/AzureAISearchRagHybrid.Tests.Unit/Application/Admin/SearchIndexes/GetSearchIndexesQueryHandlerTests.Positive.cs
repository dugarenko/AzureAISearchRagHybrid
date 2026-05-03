using AzureAISearchRagHybrid.Application.Admin.SearchIndexes.Queries;
using AzureAISearchRagHybrid.Core.Entities;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.SearchIndexes;

public partial class GetSearchIndexesQueryHandlerTests
{
	[Fact]
	public async Task Handle_AdminRequests_ShouldReturnSuccess()
	{
		SetupAdminUser();
		_searchIndexesMock.Setup(r => r.GetAllAsync(default)).ReturnsAsync(new List<SearchIndex>());

		var result = await _handler.Handle(new GetSearchIndexesQuery(), default);

		result.IsSuccess.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_IndexesExist_ShouldReturnAllIncludingInactive()
	{
		SetupAdminUser();
		var indexes = new List<SearchIndex>
		{
			BuildSearchIndex(1, "index-active",   isActive: true),
			BuildSearchIndex(2, "index-inactive", isActive: false)
		};
		_searchIndexesMock.Setup(r => r.GetAllAsync(default)).ReturnsAsync(indexes);

		var result = await _handler.Handle(new GetSearchIndexesQuery(), default);

		result.Value.Should().HaveCount(2);
	}

	[Fact]
	public async Task Handle_IndexesExist_ShouldMapToDto()
	{
		SetupAdminUser();
		var indexes = new List<SearchIndex> { BuildSearchIndex(5, "production-index") };
		_searchIndexesMock.Setup(r => r.GetAllAsync(default)).ReturnsAsync(indexes);

		var result = await _handler.Handle(new GetSearchIndexesQuery(), default);

		result.Value[0].Id.Should().Be(5);
		result.Value[0].Name.Should().Be("production-index");
	}

	[Fact]
	public async Task Handle_EmptyRepository_ShouldReturnEmptyList()
	{
		SetupAdminUser();
		_searchIndexesMock.Setup(r => r.GetAllAsync(default)).ReturnsAsync(new List<SearchIndex>());

		var result = await _handler.Handle(new GetSearchIndexesQuery(), default);

		result.Value.Should().BeEmpty();
	}
}
