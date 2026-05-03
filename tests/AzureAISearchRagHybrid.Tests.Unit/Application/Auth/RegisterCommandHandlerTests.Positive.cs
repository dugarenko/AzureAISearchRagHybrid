using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Auth;

public partial class RegisterCommandHandlerTests
{
	[Fact]
	public async Task Handle_ValidCommand_ShouldReturnSuccess()
	{
		SetupEmailFree();
		_passwordHasherMock.Setup(h => h.Hash(It.IsAny<string>())).Returns("hashed");
		_userRepoMock.Setup(r => r.AddAsync(It.IsAny<Core.Entities.User>(), default)).ReturnsAsync(new Core.Entities.User());
		_userRepoMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);
		_emailServiceMock.Setup(e => e.SendActivationEmailAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), default))
			.Returns(Task.CompletedTask);

		var result = await _handler.Handle(BuildCommand(), default);

		result.IsSuccess.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_ValidCommand_ShouldReturnRegisteredEmail()
	{
		SetupEmailFree();
		_passwordHasherMock.Setup(h => h.Hash(It.IsAny<string>())).Returns("hashed");
		_userRepoMock.Setup(r => r.AddAsync(It.IsAny<Core.Entities.User>(), default)).ReturnsAsync(new Core.Entities.User());
		_userRepoMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);
		_emailServiceMock.Setup(e => e.SendActivationEmailAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), default))
			.Returns(Task.CompletedTask);

		var result = await _handler.Handle(BuildCommand(email: "jan@test.pl"), default);

		result.Value.Email.Should().Be("jan@test.pl");
	}

	[Fact]
	public async Task Handle_ValidCommand_ShouldHashPassword()
	{
		SetupEmailFree();
		_passwordHasherMock.Setup(h => h.Hash("Password1")).Returns("hashed_pw");
		_userRepoMock.Setup(r => r.AddAsync(It.IsAny<Core.Entities.User>(), default)).ReturnsAsync(new Core.Entities.User());
		_userRepoMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);
		_emailServiceMock.Setup(e => e.SendActivationEmailAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), default))
			.Returns(Task.CompletedTask);

		await _handler.Handle(BuildCommand(password: "Password1"), default);

		_passwordHasherMock.Verify(h => h.Hash("Password1"), Times.Once);
	}

	[Fact]
	public async Task Handle_ValidCommand_ShouldSendActivationEmail()
	{
		SetupEmailFree();
		_passwordHasherMock.Setup(h => h.Hash(It.IsAny<string>())).Returns("hashed");
		_userRepoMock.Setup(r => r.AddAsync(It.IsAny<Core.Entities.User>(), default)).ReturnsAsync(new Core.Entities.User());
		_userRepoMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);
		_emailServiceMock.Setup(e => e.SendActivationEmailAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), default))
			.Returns(Task.CompletedTask);

		await _handler.Handle(BuildCommand(email: "send@test.pl"), default);

		_emailServiceMock.Verify(e => e.SendActivationEmailAsync(
			"send@test.pl", It.IsAny<string>(), It.IsAny<string>(), default), Times.Once);
	}

	[Fact]
	public async Task Handle_ValidCommand_ShouldCallSaveChanges()
	{
		SetupEmailFree();
		_passwordHasherMock.Setup(h => h.Hash(It.IsAny<string>())).Returns("hashed");
		_userRepoMock.Setup(r => r.AddAsync(It.IsAny<Core.Entities.User>(), default)).ReturnsAsync(new Core.Entities.User());
		_userRepoMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);
		_emailServiceMock.Setup(e => e.SendActivationEmailAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), default))
			.Returns(Task.CompletedTask);

		await _handler.Handle(BuildCommand(), default);

		_userRepoMock.Verify(r => r.SaveChangesAsync(default), Times.Once);
	}

	[Fact]
	public async Task Handle_ValidCommand_ShouldSetCreatedAtAndCreatedByOnUserAndUserRole()
	{
		SetupEmailFree();
		_passwordHasherMock.Setup(h => h.Hash(It.IsAny<string>())).Returns("hashed");
		Core.Entities.User? captured = null;
		_userRepoMock
			.Setup(r => r.AddAsync(It.IsAny<Core.Entities.User>(), default))
			.Callback<Core.Entities.User, CancellationToken>((u, _) => captured = u)
			.ReturnsAsync(new Core.Entities.User());
		_userRepoMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);
		_emailServiceMock.Setup(e => e.SendActivationEmailAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), default))
			.Returns(Task.CompletedTask);

		var before = DateTime.UtcNow;
		await _handler.Handle(BuildCommand(), default);
		var after = DateTime.UtcNow;

		captured!.CreatedAt.Should().BeOnOrAfter(before).And.BeOnOrBefore(after);
		captured.CreatedBy.Should().Be("self-registration");
		var userRole = captured.UserRoles.Single();
		userRole.CreatedAt.Should().BeOnOrAfter(before).And.BeOnOrBefore(after);
		userRole.CreatedBy.Should().Be("self-registration");
	}

	[Fact]
	public async Task Handle_ValidCommand_ActivationTokenExpiresAtShouldBeExpiryHoursFromNow()
	{
		SetupEmailFree();
		_passwordHasherMock.Setup(h => h.Hash(It.IsAny<string>())).Returns("hashed");
		Core.Entities.User? captured = null;
		_userRepoMock
			.Setup(r => r.AddAsync(It.IsAny<Core.Entities.User>(), default))
			.Callback<Core.Entities.User, CancellationToken>((u, _) => captured = u)
			.ReturnsAsync(new Core.Entities.User());
		_userRepoMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);
		_emailServiceMock.Setup(e => e.SendActivationEmailAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), default))
			.Returns(Task.CompletedTask);

		var before = DateTime.UtcNow;
		await _handler.Handle(BuildCommand(), default);
		var after = DateTime.UtcNow;

		captured!.ActivationTokenExpiresAt.Should()
			.BeOnOrAfter(before.AddHours(24))
			.And.BeOnOrBefore(after.AddHours(24));
	}

	[Fact]
	public async Task Handle_ValidCommand_ActivationTokenShouldNotBeNull()
	{
		SetupEmailFree();
		_passwordHasherMock.Setup(h => h.Hash(It.IsAny<string>())).Returns("hashed");
		Core.Entities.User? captured = null;
		_userRepoMock
			.Setup(r => r.AddAsync(It.IsAny<Core.Entities.User>(), default))
			.Callback<Core.Entities.User, CancellationToken>((u, _) => captured = u)
			.ReturnsAsync(new Core.Entities.User());
		_userRepoMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);
		_emailServiceMock.Setup(e => e.SendActivationEmailAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), default))
			.Returns(Task.CompletedTask);

		await _handler.Handle(BuildCommand(), default);

		captured!.ActivationToken.Should().NotBeNullOrWhiteSpace();
	}

	[Fact]
	public async Task Handle_ValidCommand_UserShouldBeInactiveByDefault()
	{
		SetupEmailFree();
		_passwordHasherMock.Setup(h => h.Hash(It.IsAny<string>())).Returns("hashed");
		Core.Entities.User? captured = null;
		_userRepoMock
			.Setup(r => r.AddAsync(It.IsAny<Core.Entities.User>(), default))
			.Callback<Core.Entities.User, CancellationToken>((u, _) => captured = u)
			.ReturnsAsync(new Core.Entities.User());
		_userRepoMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);
		_emailServiceMock.Setup(e => e.SendActivationEmailAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), default))
			.Returns(Task.CompletedTask);

		await _handler.Handle(BuildCommand(), default);

		captured!.IsActive.Should().BeFalse();
		captured.IsDeleted.Should().BeFalse();
	}

	[Fact]
	public async Task Handle_ValidCommand_ShouldAssignDefaultUserRole()
	{
		SetupEmailFree();
		_passwordHasherMock.Setup(h => h.Hash(It.IsAny<string>())).Returns("hashed");
		Core.Entities.User? captured = null;
		_userRepoMock
			.Setup(r => r.AddAsync(It.IsAny<Core.Entities.User>(), default))
			.Callback<Core.Entities.User, CancellationToken>((u, _) => captured = u)
			.ReturnsAsync(new Core.Entities.User());
		_userRepoMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);
		_emailServiceMock.Setup(e => e.SendActivationEmailAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), default))
			.Returns(Task.CompletedTask);

		await _handler.Handle(BuildCommand(), default);

		captured!.UserRoles.Should().ContainSingle();
		captured.UserRoles.Single().RoleId.Should().Be(2);
	}
}
