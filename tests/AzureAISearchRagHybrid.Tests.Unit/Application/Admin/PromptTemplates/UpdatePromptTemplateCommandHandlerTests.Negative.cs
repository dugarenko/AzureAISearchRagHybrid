using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.PromptTemplates;

public partial class UpdatePromptTemplateCommandHandlerTests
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
	public async Task Handle_TemplateNotFound_ShouldReturnNotFound()
	{
		SetupAdminUser();
		_templatesMock.Setup(r => r.GetByIdAsync(99, default)).ReturnsAsync((PromptTemplate?)null);

		var result = await _handler.Handle(BuildCommand(id: 99), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.NotFound);
	}

	[Fact]
	public async Task Handle_NewNameAlreadyExists_ShouldReturnConflict()
	{
		SetupAdminUser();
		var template = BuildTemplate(id: 1, name: "Old Name");
		_templatesMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(template);
		_templatesMock.Setup(r => r.NameExistsAsync("Taken Name", default)).ReturnsAsync(true);

		var result = await _handler.Handle(BuildCommand(id: 1, name: "Taken Name"), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Conflict);
	}
}
