using AzureAISearchRagHybrid.Application.Admin.AiModels.Commands;
using AzureAISearchRagHybrid.Core.Common;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.AiModels;

public partial class DeleteAiModelCommandHandlerTests
{
	[Fact]
	public async Task Handle_NotAdmin_ShouldReturnForbidden()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(false);
		_currentUserMock.Setup(u => u.IsInRole("Admin")).Returns(false);

		var result = await _handler.Handle(new DeleteAiModelCommand(1), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Unauthorized);
	}

	[Fact]
	public async Task Handle_ModelNotFound_ShouldReturnNotFound()
	{
		SetupAdminUser();
		_aiModelsMock.Setup(r => r.ExistsAsync(99, default)).ReturnsAsync(false);

		var result = await _handler.Handle(new DeleteAiModelCommand(99), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.NotFound);
	}

	[Fact]
	public async Task Handle_ModelUsedByRagSettings_ShouldReturnValidationError()
	{
		SetupAdminUser();
		_aiModelsMock.Setup(r => r.ExistsAsync(1, default)).ReturnsAsync(true);
		_aiModelsMock.Setup(r => r.IsUsedByRagSettingsAsync(1, default)).ReturnsAsync(true);

		var result = await _handler.Handle(new DeleteAiModelCommand(1), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Validation);
	}

	[Fact]
	public async Task Handle_ModelUsedByRagSettings_ShouldNotCallDelete()
	{
		SetupAdminUser();
		_aiModelsMock.Setup(r => r.ExistsAsync(1, default)).ReturnsAsync(true);
		_aiModelsMock.Setup(r => r.IsUsedByRagSettingsAsync(1, default)).ReturnsAsync(true);

		await _handler.Handle(new DeleteAiModelCommand(1), default);

		_aiModelsMock.Verify(r => r.DeleteAsync(It.IsAny<int>(), default), Times.Never);
	}
}
