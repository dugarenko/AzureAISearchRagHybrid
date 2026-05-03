using AzureAISearchRagHybrid.Application.Admin.PromptTemplates.Commands;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.PromptTemplates;

public partial class DeletePromptTemplateCommandHandlerTests
{
	[Fact]
	public async Task Handle_AdminDeletesNonDefaultTemplate_ShouldReturnSuccess()
	{
		SetupAdminUser();
		var template = BuildTemplate(id: 1, isDefault: false);
		_templatesMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(template);
		_templatesMock.Setup(r => r.DeleteAsync(1, default)).Returns(Task.CompletedTask);
		_templatesMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		var result = await _handler.Handle(new DeletePromptTemplateCommand(1), default);

		result.IsSuccess.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_AdminDeletes_ShouldCallDeleteAsync()
	{
		SetupAdminUser();
		var template = BuildTemplate(id: 1, isDefault: false);
		_templatesMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(template);
		_templatesMock.Setup(r => r.DeleteAsync(1, default)).Returns(Task.CompletedTask);
		_templatesMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		await _handler.Handle(new DeletePromptTemplateCommand(1), default);

		_templatesMock.Verify(r => r.DeleteAsync(1, default), Times.Once);
	}
}
