using AzureAISearchRagHybrid.Application.Admin.DataSources.Commands;
using AzureAISearchRagHybrid.Core.Common;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.DataSources;

public partial class DeleteDataSourceCommandHandlerTests
{
	[Fact]
	public async Task Handle_NotAdmin_ShouldReturnForbidden()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(false);
		_currentUserMock.Setup(u => u.IsInRole("Admin")).Returns(false);

		var result = await _handler.Handle(new DeleteDataSourceCommand(1), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Unauthorized);
	}

	[Fact]
	public async Task Handle_DataSourceNotFound_ShouldReturnNotFound()
	{
		SetupAdminUser();
		_dataSourcesMock.Setup(r => r.ExistsAsync(99, default)).ReturnsAsync(false);

		var result = await _handler.Handle(new DeleteDataSourceCommand(99), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.NotFound);
	}

	[Fact]
	public async Task Handle_NotFound_ShouldNotCallDeleteAsync()
	{
		SetupAdminUser();
		_dataSourcesMock.Setup(r => r.ExistsAsync(99, default)).ReturnsAsync(false);

		await _handler.Handle(new DeleteDataSourceCommand(99), default);

		_dataSourcesMock.Verify(r => r.DeleteAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
	}
}
