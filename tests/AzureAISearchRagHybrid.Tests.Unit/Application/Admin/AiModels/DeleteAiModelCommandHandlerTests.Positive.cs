using AzureAISearchRagHybrid.Application.Admin.AiModels.Commands;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.AiModels;

public partial class DeleteAiModelCommandHandlerTests
{
	[Fact]
	public async Task Handle_AdminDeletesUnusedModel_ShouldReturnSuccess()
	{
		SetupAdminUser();
		_aiModelsMock.Setup(r => r.ExistsAsync(1, default)).ReturnsAsync(true);
		_aiModelsMock.Setup(r => r.IsUsedByRagSettingsAsync(1, default)).ReturnsAsync(false);
		_aiModelsMock.Setup(r => r.DeleteAsync(1, default)).Returns(Task.CompletedTask);
		_aiModelsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		var result = await _handler.Handle(new DeleteAiModelCommand(1), default);

		result.IsSuccess.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_AdminDeletesModel_ShouldCallDeleteAndSave()
	{
		SetupAdminUser();
		_aiModelsMock.Setup(r => r.ExistsAsync(1, default)).ReturnsAsync(true);
		_aiModelsMock.Setup(r => r.IsUsedByRagSettingsAsync(1, default)).ReturnsAsync(false);
		_aiModelsMock.Setup(r => r.DeleteAsync(1, default)).Returns(Task.CompletedTask);
		_aiModelsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		await _handler.Handle(new DeleteAiModelCommand(1), default);

		_aiModelsMock.Verify(r => r.DeleteAsync(1, default), Times.Once);
		_aiModelsMock.Verify(r => r.SaveChangesAsync(default), Times.Once);
	}
}
