using AzureAISearchRagHybrid.Application.Admin.DataSources.Commands;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.DataSources;

public partial class DeleteDataSourceCommandHandlerTests
{
	[Fact]
	public async Task Handle_AdminDeletesExistingDataSource_ShouldReturnSuccess()
	{
		SetupAdminUser();
		_dataSourcesMock.Setup(r => r.ExistsAsync(1, default)).ReturnsAsync(true);
		_dataSourcesMock.Setup(r => r.DeleteAsync(1, default)).Returns(Task.CompletedTask);
		_dataSourcesMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		var result = await _handler.Handle(new DeleteDataSourceCommand(1), default);

		result.IsSuccess.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_AdminDeletes_ShouldCallDeleteAsync()
	{
		SetupAdminUser();
		_dataSourcesMock.Setup(r => r.ExistsAsync(1, default)).ReturnsAsync(true);
		_dataSourcesMock.Setup(r => r.DeleteAsync(1, default)).Returns(Task.CompletedTask);
		_dataSourcesMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		await _handler.Handle(new DeleteDataSourceCommand(1), default);

		_dataSourcesMock.Verify(r => r.DeleteAsync(1, default), Times.Once);
	}
}
