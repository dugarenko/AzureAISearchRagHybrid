using AzureAISearchRagHybrid.Application.Admin.DataSources.Commands;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.DataSources;

public partial class CreateDataSourceCommandHandlerTests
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
	public async Task Handle_AuthenticatedButNotAdmin_ShouldReturnForbidden()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(true);
		_currentUserMock.Setup(u => u.IsInRole("Admin")).Returns(false);

		var result = await _handler.Handle(BuildCommand(), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Unauthorized);
	}

	[Fact]
	public async Task Handle_TypeNotFound_ShouldReturnNotFound()
	{
		SetupAdminUser();
		_dataSourceTypesMock.Setup(r => r.GetByIdAsync(99, default)).ReturnsAsync((DataSourceType?)null);

		var result = await _handler.Handle(BuildCommand(typeId: 99), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.NotFound);
	}

	[Fact]
	public async Task Handle_NameAlreadyExists_ShouldReturnConflict()
	{
		SetupAdminUser();
		var type = BuildType();
		_dataSourceTypesMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(type);
		_dataSourcesMock.Setup(r => r.NameExistsAsync(It.IsAny<string>(), default)).ReturnsAsync(true);

		var result = await _handler.Handle(BuildCommand("Existing"), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Conflict);
	}

	[Fact]
	public async Task Handle_TypeIdZero_ShouldReturnNotFound()
	{
		SetupAdminUser();
		_dataSourceTypesMock.Setup(r => r.GetByIdAsync(0, default)).ReturnsAsync((DataSourceType?)null);

		var result = await _handler.Handle(new CreateDataSourceCommand("DS", 0, null, null, null), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.NotFound);
	}
}
