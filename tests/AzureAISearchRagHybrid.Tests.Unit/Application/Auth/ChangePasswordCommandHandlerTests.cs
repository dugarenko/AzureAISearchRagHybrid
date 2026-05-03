using AzureAISearchRagHybrid.Application.Auth.Commands;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.Extensions.Localization;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Auth;

public partial class ChangePasswordCommandHandlerTests
{
	private readonly Mock<IUserRepository> _userRepoMock = new();
	private readonly Mock<IPasswordHasher> _passwordHasherMock = new();
	private readonly Mock<ICurrentUserService> _currentUserMock = new();
	private readonly ChangePasswordCommandHandler _handler;

	public ChangePasswordCommandHandlerTests()
	{
		var localizer = new Mock<IStringLocalizer<ErrorMessages>>();
		localizer.Setup(l => l[It.IsAny<string>()])
			.Returns((string name) => new LocalizedString(name, name));

		_currentUserMock.Setup(u => u.UserId).Returns(1);

		_handler = new ChangePasswordCommandHandler(
			_userRepoMock.Object,
			_passwordHasherMock.Object,
			localizer.Object,
			_currentUserMock.Object);
	}

	private static User BuildActiveUser(int id = 1, string hash = "old-hash") => new()
	{
		Id = id,
		Email = "user@example.com",
		PasswordHash = hash,
		FirstName = "Jan",
		LastName = "Kowalski",
		IsActive = true,
		IsDeleted = false
	};

	private static ChangePasswordCommand BuildCommand(
		string current = "OldPass1",
		string newPass = "NewPass1") =>
		new(current, newPass);
}
