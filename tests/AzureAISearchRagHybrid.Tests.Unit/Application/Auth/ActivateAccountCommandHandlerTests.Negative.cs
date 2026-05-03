using AzureAISearchRagHybrid.Application.Auth.Commands;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Auth;

public partial class ActivateAccountCommandHandlerTests
{
	[Fact]
	public async Task Handle_TokenNotFound_ShouldReturnNotFound()
	{
		_userRepoMock.Setup(r => r.GetByActivationTokenAsync(It.IsAny<string>(), default)).ReturnsAsync((User?)null);

		var result = await _handler.Handle(new ActivateAccountCommand("ghost-token"), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.NotFound);
	}

	[Fact]
	public async Task Handle_ExpiredToken_ShouldReturnValidationError()
	{
		var user = BuildInactiveUser(tokenExpiry: DateTime.UtcNow.AddHours(-1));
		_userRepoMock.Setup(r => r.GetByActivationTokenAsync("expired-token", default)).ReturnsAsync(user);

		var result = await _handler.Handle(new ActivateAccountCommand("expired-token"), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Validation);
	}

	[Fact]
	public async Task Handle_AlreadyActiveUser_ShouldReturnConflict()
	{
		var user = BuildInactiveUser();
		user.IsActive = true;
		_userRepoMock.Setup(r => r.GetByActivationTokenAsync("token", default)).ReturnsAsync(user);

		var result = await _handler.Handle(new ActivateAccountCommand("token"), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Conflict);
	}
}
