using AzureAISearchRagHybrid.Application.Admin.DataSources.Commands;
using AzureAISearchRagHybrid.Core.Entities;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.DataSources;

public partial class UpdateDataSourceCommandHandlerTests
{
	[Fact]
	public async Task Handle_ValidCommand_ShouldReturnSuccess()
	{
		SetupAdminUser();
		_dataSourcesMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(BuildDataSource(1, "DS"));
		_dataSourceTypesMock.Setup(r => r.GetByIdAsync(2, default)).ReturnsAsync(BuildType(2));
		_dataSourcesMock.Setup(r => r.NameExistsAsync("Updated DS", default)).ReturnsAsync(false);
		_dataSourcesMock.Setup(r => r.UpdateAsync(It.IsAny<DataSource>(), default)).Returns(Task.CompletedTask);
		_dataSourcesMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		var result = await _handler.Handle(BuildCommand(), default);

		result.IsSuccess.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_ValidCommand_ShouldUpdateFields()
	{
		SetupAdminUser("admin@test.com");
		var ds = BuildDataSource(1, "Old Name");
		_dataSourcesMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(ds);
		_dataSourceTypesMock.Setup(r => r.GetByIdAsync(2, default)).ReturnsAsync(BuildType(2));
		_dataSourcesMock.Setup(r => r.NameExistsAsync("  New Name  ", default)).ReturnsAsync(false);
		_dataSourcesMock.Setup(r => r.UpdateAsync(It.IsAny<DataSource>(), default)).Returns(Task.CompletedTask);
		_dataSourcesMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		var result = await _handler.Handle(new UpdateDataSourceCommand(1, "  New Name  ", 2, null, null, null, true), default);

		result.IsSuccess.Should().BeTrue();
		result.Value.Name.Should().Be("New Name");
	}

	[Fact]
	public async Task Handle_SameName_ShouldSkipNameConflictCheck()
	{
		SetupAdminUser();
		_dataSourcesMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(BuildDataSource(1, "DS"));
		_dataSourceTypesMock.Setup(r => r.GetByIdAsync(2, default)).ReturnsAsync(BuildType(2));
		_dataSourcesMock.Setup(r => r.UpdateAsync(It.IsAny<DataSource>(), default)).Returns(Task.CompletedTask);
		_dataSourcesMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		var result = await _handler.Handle(new UpdateDataSourceCommand(1, "DS", 2, null, null, null, true), default);

		result.IsSuccess.Should().BeTrue();
		_dataSourcesMock.Verify(r => r.NameExistsAsync(It.IsAny<string>(), default), Times.Never);
	}
}
