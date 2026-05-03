using AzureAISearchRagHybrid.Application.Admin.DataSources.Queries;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.DataSources;

public partial class GetDataSourcesQueryHandlerTests
{
	[Fact]
	public async Task Handle_AdminRequests_ShouldReturnSuccess()
	{
		SetupAdminUser();
		_dataSourcesMock.Setup(r => r.GetAllAsync(1, 20, false, default))
			.ReturnsAsync(PagedResult<DataSource>.Empty());

		var result = await _handler.Handle(new GetDataSourcesQuery(), default);

		result.IsSuccess.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_DataSourcesExist_ShouldFetchCountsAndMap()
	{
		SetupAdminUser();
		var ds1 = BuildDataSource(1, "Source A");
		var ds2 = BuildDataSource(2, "Source B");
		var paged = new PagedResult<DataSource>(new[] { ds1, ds2 }, 2, 1, 20);
		_dataSourcesMock.Setup(r => r.GetAllAsync(1, 20, false, default)).ReturnsAsync(paged);
		_dataSourcesMock.Setup(r => r.GetDocumentCountAsync(1, default)).ReturnsAsync(10);
		_dataSourcesMock.Setup(r => r.GetDocumentCountAsync(2, default)).ReturnsAsync(5);

		var result = await _handler.Handle(new GetDataSourcesQuery(), default);

		result.IsSuccess.Should().BeTrue();
		result.Value.Items.Should().HaveCount(2);
		result.Value.Items.First(d => d.Id == 1).DocumentCount.Should().Be(10);
		result.Value.Items.First(d => d.Id == 2).DocumentCount.Should().Be(5);
	}

	[Fact]
	public async Task Handle_EmptyRepository_ShouldReturnEmptyPage()
	{
		SetupAdminUser();
		_dataSourcesMock.Setup(r => r.GetAllAsync(1, 20, false, default))
			.ReturnsAsync(PagedResult<DataSource>.Empty());

		var result = await _handler.Handle(new GetDataSourcesQuery(), default);

		result.Value.Items.Should().BeEmpty();
	}
}
