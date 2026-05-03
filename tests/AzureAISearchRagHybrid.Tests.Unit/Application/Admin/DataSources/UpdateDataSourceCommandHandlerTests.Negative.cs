using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.DataSources;

public partial class UpdateDataSourceCommandHandlerTests
{
	[Fact]
	public async Task Handle_NotAdmin_ShouldReturnForbidden()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(false);
		_currentUserMock.Setup(u => u.IsInRole("Admin")).Returns(false);

		var result = await _handler.Handle(BuildCommand(), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Unauthorized);
	}

	[Fact]
	public async Task Handle_DataSourceNotFound_ShouldReturnNotFound()
	{
		SetupAdminUser();
		_dataSourcesMock.Setup(r => r.GetByIdAsync(99, default)).ReturnsAsync((DataSource?)null);

		var result = await _handler.Handle(BuildCommand(id: 99), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.NotFound);
	}

	[Fact]
	public async Task Handle_DeletedDataSource_ShouldReturnNotFound()
	{
		SetupAdminUser();
		_dataSourcesMock.Setup(r => r.GetByIdAsync(1, default))
			.ReturnsAsync(BuildDataSource(1, isDeleted: true));

		var result = await _handler.Handle(BuildCommand(), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.NotFound);
	}

	[Fact]
	public async Task Handle_DataSourceTypeNotFound_ShouldReturnNotFound()
	{
		SetupAdminUser();
		_dataSourcesMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(BuildDataSource(1, "DS"));
		_dataSourceTypesMock.Setup(r => r.GetByIdAsync(2, default)).ReturnsAsync((DataSourceType?)null);

		var result = await _handler.Handle(BuildCommand(), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.NotFound);
	}

	[Fact]
	public async Task Handle_NameAlreadyExists_ShouldReturnConflict()
	{
		SetupAdminUser();
		_dataSourcesMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(BuildDataSource(1, "Old Name"));
		_dataSourceTypesMock.Setup(r => r.GetByIdAsync(2, default)).ReturnsAsync(BuildType(2));
		_dataSourcesMock.Setup(r => r.NameExistsAsync("Updated DS", default)).ReturnsAsync(true);

		var result = await _handler.Handle(BuildCommand(), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Conflict);
	}
}
