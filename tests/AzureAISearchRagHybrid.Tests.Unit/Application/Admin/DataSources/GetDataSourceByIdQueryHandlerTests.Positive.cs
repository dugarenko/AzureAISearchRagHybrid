using AzureAISearchRagHybrid.Application.Admin.DataSources.Queries;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.DataSources;

public partial class GetDataSourceByIdQueryHandlerTests
{
	[Fact]
	public async Task Handle_AdminRequestsExistingSource_ShouldReturnSuccess()
	{
		SetupAdminUser();
		_dataSourcesMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(BuildDataSource());

		var result = await _handler.Handle(new GetDataSourceByIdQuery(1), default);

		result.IsSuccess.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_ExistingSource_ShouldReturnCorrectDto()
	{
		SetupAdminUser();
		_dataSourcesMock.Setup(r => r.GetByIdAsync(5, default)).ReturnsAsync(BuildDataSource(5, "My Source"));

		var result = await _handler.Handle(new GetDataSourceByIdQuery(5), default);

		result.Value.Id.Should().Be(5);
		result.Value.Name.Should().Be("My Source");
	}
}
