using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.AiModels;

public partial class UpdateAiModelCommandHandlerTests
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
	public async Task Handle_ModelNotFound_ShouldReturnNotFound()
	{
		SetupAdminUser();
		_aiModelsMock.Setup(r => r.GetByIdWithTypeAsync(99, default)).ReturnsAsync((AiModel?)null);

		var result = await _handler.Handle(BuildCommand(id: 99), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.NotFound);
	}

	[Fact]
	public async Task Handle_NameChangedToExistingName_ShouldReturnConflict()
	{
		SetupAdminUser();
		var model = BuildAiModel(name: "old-name");
		_aiModelsMock.Setup(r => r.GetByIdWithTypeAsync(1, default)).ReturnsAsync(model);
		_aiModelsMock.Setup(r => r.NameExistsInTypeAsync("new-name", 2, 1, default)).ReturnsAsync(true);

		var result = await _handler.Handle(BuildCommand(name: "new-name"), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Conflict);
	}
}
