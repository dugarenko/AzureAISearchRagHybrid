using AzureAISearchRagHybrid.Application.Admin.PromptTemplates.Commands;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.PromptTemplates;

public partial class DeletePromptTemplateCommandHandlerTests
{
	[Fact]
	public async Task Handle_NotAdmin_ShouldReturnForbidden()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(false);
		_currentUserMock.Setup(u => u.IsInRole("Admin")).Returns(false);

		var result = await _handler.Handle(new DeletePromptTemplateCommand(1), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Unauthorized);
	}

	[Fact]
	public async Task Handle_TemplateNotFound_ShouldReturnNotFound()
	{
		SetupAdminUser();
		_templatesMock.Setup(r => r.GetByIdAsync(99, default)).ReturnsAsync((PromptTemplate?)null);

		var result = await _handler.Handle(new DeletePromptTemplateCommand(99), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.NotFound);
	}

	[Fact]
	public async Task Handle_DefaultTemplate_ShouldReturnValidationError()
	{
		SetupAdminUser();
		var template = BuildTemplate(id: 1, isDefault: true);
		_templatesMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(template);

		var result = await _handler.Handle(new DeletePromptTemplateCommand(1), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Validation);
		result.Error.Code.Should().Be("PromptTemplate.IsDefault");
	}

	[Fact]
	public async Task Handle_DefaultTemplate_ShouldNotCallDelete()
	{
		SetupAdminUser();
		var template = BuildTemplate(id: 1, isDefault: true);
		_templatesMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(template);

		await _handler.Handle(new DeletePromptTemplateCommand(1), default);

		_templatesMock.Verify(r => r.DeleteAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
	}
}
