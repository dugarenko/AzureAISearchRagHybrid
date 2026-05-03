using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.RagSettings;

public partial class CreateRagSettingsCommandHandlerTests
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
	public async Task Handle_AuthenticatedNotAdmin_ShouldReturnForbidden()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(true);
		_currentUserMock.Setup(u => u.IsInRole("Admin")).Returns(false);

		var result = await _handler.Handle(BuildCommand(), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Unauthorized);
	}

	[Fact]
	public async Task Handle_NameAlreadyExists_ShouldReturnConflict()
	{
		SetupAdminUser();
		_ragSettingsMock.Setup(r => r.NameExistsAsync("Default RAG", default)).ReturnsAsync(true);

		var result = await _handler.Handle(BuildCommand(), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Conflict);
	}

	[Fact]
	public async Task Handle_NameAlreadyExists_ShouldNotCallAddAsync()
	{
		SetupAdminUser();
		_ragSettingsMock.Setup(r => r.NameExistsAsync("Default RAG", default)).ReturnsAsync(true);

		await _handler.Handle(BuildCommand(), default);

		_ragSettingsMock.Verify(r => r.AddAsync(It.IsAny<RagSetting>(), default), Times.Never);
	}
}
