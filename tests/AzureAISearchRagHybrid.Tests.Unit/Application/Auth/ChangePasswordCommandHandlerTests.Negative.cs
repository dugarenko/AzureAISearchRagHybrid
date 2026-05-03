using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Auth;

public partial class ChangePasswordCommandHandlerTests
{
	[Fact]
	public async Task Handle_UserNotFound_ShouldReturnUnauthorized()
	{
		_userRepoMock.Setup(r => r.GetByIdAsync(It.IsAny<int>(), default)).ReturnsAsync((User?)null);

		var result = await _handler.Handle(BuildCommand(), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Unauthorized);
	}

	[Fact]
	public async Task Handle_UserIsDeleted_ShouldReturnUnauthorized()
	{
		var user = BuildActiveUser();
		user.IsDeleted = true;
		_userRepoMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(user);

		var result = await _handler.Handle(BuildCommand(), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Unauthorized);
	}

	[Fact]
	public async Task Handle_UserIsInactive_ShouldReturnUnauthorized()
	{
		var user = BuildActiveUser();
		user.IsActive = false;
		_userRepoMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(user);

		var result = await _handler.Handle(BuildCommand(), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Unauthorized);
	}

	[Fact]
	public async Task Handle_WrongCurrentPassword_ShouldReturnValidationFailure()
	{
		var user = BuildActiveUser();
		_userRepoMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(user);
		_passwordHasherMock.Setup(h => h.Verify(It.IsAny<string>(), "old-hash")).Returns(false);

		var result = await _handler.Handle(BuildCommand(), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Validation);
		result.Error.Code.Should().Be("Auth.InvalidCurrentPassword");
	}

	[Fact]
	public async Task Handle_WrongCurrentPassword_ShouldNotHashNewPassword()
	{
		var user = BuildActiveUser();
		_userRepoMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(user);
		_passwordHasherMock.Setup(h => h.Verify(It.IsAny<string>(), It.IsAny<string>())).Returns(false);

		await _handler.Handle(BuildCommand(), default);

		_passwordHasherMock.Verify(h => h.Hash(It.IsAny<string>()), Times.Never);
	}

	[Fact]
	public async Task Handle_WrongCurrentPassword_ShouldNotPersistChanges()
	{
		var user = BuildActiveUser();
		_userRepoMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(user);
		_passwordHasherMock.Setup(h => h.Verify(It.IsAny<string>(), It.IsAny<string>())).Returns(false);

		await _handler.Handle(BuildCommand(), default);

		_userRepoMock.Verify(r => r.UpdateAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Never);
		_userRepoMock.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
	}
}
