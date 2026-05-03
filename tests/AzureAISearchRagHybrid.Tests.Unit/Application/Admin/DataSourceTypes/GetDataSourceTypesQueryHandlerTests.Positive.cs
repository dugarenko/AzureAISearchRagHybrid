using AzureAISearchRagHybrid.Application.Admin.DataSourceTypes.Queries;
using AzureAISearchRagHybrid.Core.Entities;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.DataSourceTypes;

public partial class GetDataSourceTypesQueryHandlerTests
{
	[Fact]
	public async Task Handle_ActiveTypesExist_ShouldReturnSuccess()
	{
		_repoMock.Setup(r => r.GetAllActiveAsync(default))
			.ReturnsAsync(new[] { BuildType(1, "Manual"), BuildType(2, "Azure") });

		var result = await _handler.Handle(new GetDataSourceTypesQuery(), default);

		result.IsSuccess.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_ActiveTypesExist_ShouldReturnMappedDtos()
	{
		_repoMock.Setup(r => r.GetAllActiveAsync(default))
			.ReturnsAsync(new[] { BuildType(1, "Manual"), BuildType(2, "Azure") });

		var result = await _handler.Handle(new GetDataSourceTypesQuery(), default);

		result.Value.Should().HaveCount(2);
		result.Value.Should().Contain(d => d.Name == "Manual");
		result.Value.Should().Contain(d => d.Name == "Azure");
	}

	[Fact]
	public async Task Handle_NoActiveTypes_ShouldReturnEmptyList()
	{
		_repoMock.Setup(r => r.GetAllActiveAsync(default))
			.ReturnsAsync(Array.Empty<DataSourceType>());

		var result = await _handler.Handle(new GetDataSourceTypesQuery(), default);

		result.IsSuccess.Should().BeTrue();
		result.Value.Should().BeEmpty();
	}
}
