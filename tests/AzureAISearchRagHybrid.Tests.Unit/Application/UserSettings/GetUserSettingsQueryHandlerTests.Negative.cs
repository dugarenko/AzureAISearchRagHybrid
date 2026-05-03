using AzureAISearchRagHybrid.Application.UserSettings.Queries;
using AzureAISearchRagHybrid.Core.Common;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.UserSettings;

public partial class GetUserSettingsQueryHandlerTests
{
	[Fact]
	public async Task Handle_UserNotFound_ShouldReturnNotFound()
	{
		SetupAuthenticatedUser();
		_usersMock.Setup(r => r.ExistsAsync(1, default)).ReturnsAsync(false);

		var result = await _handler.Handle(new GetUserSettingsQuery(), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.NotFound);
	}

	[Fact]
	public async Task Handle_NotAuthenticated_ShouldReturnUnauthorized()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(false);

		var result = await _handler.Handle(new GetUserSettingsQuery(), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Unauthorized);
	}
}
