using AzureAISearchRagHybrid.Core.Common;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.PromptTemplates;

public partial class CreatePromptTemplateCommandHandlerTests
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
	public async Task Handle_NameAlreadyExists_ShouldReturnConflict()
	{
		SetupAdminUser();
		_templatesMock.Setup(r => r.NameExistsAsync(It.IsAny<string>(), default)).ReturnsAsync(true);

		var result = await _handler.Handle(BuildCommand("Existing"), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Conflict);
	}

	[Fact]
	public async Task Handle_NameAlreadyExists_ShouldNotCallSetDefault()
	{
		SetupAdminUser();
		_templatesMock.Setup(r => r.NameExistsAsync(It.IsAny<string>(), default)).ReturnsAsync(true);

		await _handler.Handle(BuildCommand(isDefault: true), default);

		_templatesMock.Verify(r => r.SetDefaultAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
	}
}
