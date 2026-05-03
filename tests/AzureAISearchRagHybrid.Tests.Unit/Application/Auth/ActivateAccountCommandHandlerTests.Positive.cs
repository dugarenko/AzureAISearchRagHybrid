using AzureAISearchRagHybrid.Application.Auth.Commands;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Auth;

public partial class ActivateAccountCommandHandlerTests
{
	[Fact]
	public async Task Handle_ValidToken_ShouldReturnSuccess()
	{
		var user = BuildInactiveUser();
		_userRepoMock.Setup(r => r.GetByActivationTokenAsync("valid-token", default)).ReturnsAsync(user);
		_userRepoMock.Setup(r => r.UpdateAsync(user, default)).Returns(Task.CompletedTask);
		_userRepoMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		var result = await _handler.Handle(new ActivateAccountCommand("valid-token"), default);

		result.IsSuccess.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_ValidToken_ShouldActivateUser()
	{
		var user = BuildInactiveUser();
		_userRepoMock.Setup(r => r.GetByActivationTokenAsync("valid-token", default)).ReturnsAsync(user);
		_userRepoMock.Setup(r => r.UpdateAsync(user, default)).Returns(Task.CompletedTask);
		_userRepoMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		await _handler.Handle(new ActivateAccountCommand("valid-token"), default);

		user.IsActive.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_ValidToken_ShouldClearActivationToken()
	{
		var user = BuildInactiveUser();
		_userRepoMock.Setup(r => r.GetByActivationTokenAsync("valid-token", default)).ReturnsAsync(user);
		_userRepoMock.Setup(r => r.UpdateAsync(user, default)).Returns(Task.CompletedTask);
		_userRepoMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		await _handler.Handle(new ActivateAccountCommand("valid-token"), default);

		user.ActivationToken.Should().BeNull();
		user.ActivationTokenExpiresAt.Should().BeNull();
	}

	[Fact]
	public async Task Handle_ValidToken_ShouldSetModifiedAt()
	{
		var user = BuildInactiveUser();
		_userRepoMock.Setup(r => r.GetByActivationTokenAsync("valid-token", default)).ReturnsAsync(user);
		_userRepoMock.Setup(r => r.UpdateAsync(user, default)).Returns(Task.CompletedTask);
		_userRepoMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		var before = DateTime.UtcNow;
		await _handler.Handle(new ActivateAccountCommand("valid-token"), default);

		user.ModifiedAt.Should().BeOnOrAfter(before);
		user.ModifiedBy.Should().Be("system");
	}

	[Fact]
	public async Task Handle_ValidToken_ShouldCallSaveChanges()
	{
		var user = BuildInactiveUser();
		_userRepoMock.Setup(r => r.GetByActivationTokenAsync("valid-token", default)).ReturnsAsync(user);
		_userRepoMock.Setup(r => r.UpdateAsync(user, default)).Returns(Task.CompletedTask);
		_userRepoMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		await _handler.Handle(new ActivateAccountCommand("valid-token"), default);

		_userRepoMock.Verify(r => r.SaveChangesAsync(default), Times.Once);
	}
}
