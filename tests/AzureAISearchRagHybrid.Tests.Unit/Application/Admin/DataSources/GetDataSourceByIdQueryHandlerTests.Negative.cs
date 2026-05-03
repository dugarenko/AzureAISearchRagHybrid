using AzureAISearchRagHybrid.Application.Admin.DataSources.Queries;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.DataSources;

public partial class GetDataSourceByIdQueryHandlerTests
{
	[Fact]
	public async Task Handle_NotAdmin_ShouldReturnForbidden()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(false);
		_currentUserMock.Setup(u => u.IsInRole("Admin")).Returns(false);

		var result = await _handler.Handle(new GetDataSourceByIdQuery(1), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Unauthorized);
	}

	[Fact]
	public async Task Handle_SourceNotFound_ShouldReturnNotFound()
	{
		SetupAdminUser();
		_dataSourcesMock.Setup(r => r.GetByIdAsync(99, default)).ReturnsAsync((DataSource?)null);

		var result = await _handler.Handle(new GetDataSourceByIdQuery(99), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.NotFound);
	}

	[Fact]
	public async Task Handle_DeletedSource_ShouldReturnNotFound()
	{
		SetupAdminUser();
		_dataSourcesMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(BuildDataSource(isDeleted: true));

		var result = await _handler.Handle(new GetDataSourceByIdQuery(1), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.NotFound);
	}
}
