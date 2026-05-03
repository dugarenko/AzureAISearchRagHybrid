using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.PromptTemplates;

public partial class UpdatePromptTemplateCommandHandlerTests
{
	[Fact]
	public async Task Handle_AdminUpdatesSameName_ShouldReturnSuccess()
	{
		SetupAdminUser();
		var template = BuildTemplate(id: 1, name: "Same Name");
		_templatesMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(template);
		_templatesMock.Setup(r => r.UpdateAsync(template, default)).Returns(Task.CompletedTask);
		_templatesMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		var result = await _handler.Handle(BuildCommand(id: 1, name: "Same Name"), default);

		result.IsSuccess.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_AdminUpdatesSameName_ShouldNotCheckNameUniqueness()
	{
		SetupAdminUser();
		var template = BuildTemplate(id: 1, name: "Same Name");
		_templatesMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(template);
		_templatesMock.Setup(r => r.UpdateAsync(template, default)).Returns(Task.CompletedTask);
		_templatesMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		await _handler.Handle(BuildCommand(id: 1, name: "Same Name"), default);

		_templatesMock.Verify(r => r.NameExistsAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
	}

	[Fact]
	public async Task Handle_AdminChangesNameToAvailable_ShouldReturnSuccess()
	{
		SetupAdminUser();
		var template = BuildTemplate(id: 1, name: "Old Name");
		_templatesMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(template);
		_templatesMock.Setup(r => r.NameExistsAsync("New Name", default)).ReturnsAsync(false);
		_templatesMock.Setup(r => r.UpdateAsync(template, default)).Returns(Task.CompletedTask);
		_templatesMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		var result = await _handler.Handle(BuildCommand(id: 1, name: "New Name"), default);

		result.IsSuccess.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_IsDefaultTrue_ShouldCallSetDefault()
	{
		SetupAdminUser();
		var template = BuildTemplate(id: 1, name: "Same Name");
		_templatesMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(template);
		_templatesMock.Setup(r => r.UpdateAsync(template, default)).Returns(Task.CompletedTask);
		_templatesMock.Setup(r => r.SetDefaultAsync(1, default)).Returns(Task.CompletedTask);
		_templatesMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		await _handler.Handle(BuildCommand(id: 1, name: "Same Name", isDefault: true), default);

		_templatesMock.Verify(r => r.SetDefaultAsync(1, default), Times.Once);
	}

	[Fact]
	public async Task Handle_IsDefaultFalse_ShouldNotCallSetDefault()
	{
		SetupAdminUser();
		var template = BuildTemplate(id: 1, name: "Same Name");
		_templatesMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(template);
		_templatesMock.Setup(r => r.UpdateAsync(template, default)).Returns(Task.CompletedTask);
		_templatesMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		await _handler.Handle(BuildCommand(id: 1, name: "Same Name", isDefault: false), default);

		_templatesMock.Verify(r => r.SetDefaultAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
	}
}
