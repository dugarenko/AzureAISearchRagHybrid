using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Auth;

public partial class ChangePasswordCommandHandlerTests
{
	[Fact]
	public async Task Handle_ValidCurrentPassword_ShouldReturnSuccess()
	{
		var user = BuildActiveUser();
		_userRepoMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(user);
		_passwordHasherMock.Setup(h => h.Verify("OldPass1", "old-hash")).Returns(true);
		_passwordHasherMock.Setup(h => h.Hash("NewPass1")).Returns("new-hash");

		var result = await _handler.Handle(BuildCommand(), default);

		result.IsSuccess.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_ValidCurrentPassword_ShouldUpdatePasswordHash()
	{
		var user = BuildActiveUser();
		_userRepoMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(user);
		_passwordHasherMock.Setup(h => h.Verify(It.IsAny<string>(), "old-hash")).Returns(true);
		_passwordHasherMock.Setup(h => h.Hash("NewPass1")).Returns("new-hash");

		await _handler.Handle(BuildCommand(), default);

		user.PasswordHash.Should().Be("new-hash");
	}

	[Fact]
	public async Task Handle_ValidCurrentPassword_ShouldSetModifiedAtAndModifiedBy()
	{
		var user = BuildActiveUser(hash: "old-hash");
		_userRepoMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(user);
		_passwordHasherMock.Setup(h => h.Verify(It.IsAny<string>(), It.IsAny<string>())).Returns(true);
		_passwordHasherMock.Setup(h => h.Hash(It.IsAny<string>())).Returns("new-hash");

		var before = DateTime.UtcNow;
		await _handler.Handle(BuildCommand(), default);

		user.ModifiedAt.Should().BeOnOrAfter(before);
		user.ModifiedBy.Should().Be(user.Email);
	}

	[Fact]
	public async Task Handle_ValidCurrentPassword_ShouldCallUpdateAsync()
	{
		var user = BuildActiveUser();
		_userRepoMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(user);
		_passwordHasherMock.Setup(h => h.Verify(It.IsAny<string>(), It.IsAny<string>())).Returns(true);
		_passwordHasherMock.Setup(h => h.Hash(It.IsAny<string>())).Returns("new-hash");

		await _handler.Handle(BuildCommand(), default);

		_userRepoMock.Verify(r => r.UpdateAsync(user, default), Times.Once);
	}

	[Fact]
	public async Task Handle_ValidCurrentPassword_ShouldCallSaveChangesAsync()
	{
		var user = BuildActiveUser();
		_userRepoMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(user);
		_passwordHasherMock.Setup(h => h.Verify(It.IsAny<string>(), It.IsAny<string>())).Returns(true);
		_passwordHasherMock.Setup(h => h.Hash(It.IsAny<string>())).Returns("new-hash");

		await _handler.Handle(BuildCommand(), default);

		_userRepoMock.Verify(r => r.SaveChangesAsync(default), Times.Once);
	}
}
