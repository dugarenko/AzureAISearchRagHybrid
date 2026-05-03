using AzureAISearchRagHybrid.Core.Common;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Auth;

public partial class RegisterCommandHandlerTests
{
	[Fact]
	public async Task Handle_EmailAlreadyTaken_ShouldReturnConflict()
	{
		SetupEmailTaken();

		var result = await _handler.Handle(BuildCommand(), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Conflict);
	}

	[Fact]
	public async Task Handle_EmailAlreadyTaken_ShouldNotHashPassword()
	{
		SetupEmailTaken();

		await _handler.Handle(BuildCommand(), default);

		_passwordHasherMock.Verify(h => h.Hash(It.IsAny<string>()), Times.Never);
	}

	[Fact]
	public async Task Handle_EmailAlreadyTaken_ShouldNotSendEmail()
	{
		SetupEmailTaken();

		await _handler.Handle(BuildCommand(), default);

		_emailServiceMock.Verify(e => e.SendActivationEmailAsync(
			It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
	}
}
