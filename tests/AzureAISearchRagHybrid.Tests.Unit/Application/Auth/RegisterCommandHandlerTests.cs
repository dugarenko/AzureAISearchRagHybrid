using AzureAISearchRagHybrid.Application.Auth.Commands;
using AzureAISearchRagHybrid.Core.Configuration;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Auth;

public partial class RegisterCommandHandlerTests
{
	private readonly Mock<IUserRepository> _userRepoMock = new();
	private readonly Mock<IPasswordHasher> _passwordHasherMock = new();
	private readonly Mock<IEmailService> _emailServiceMock = new();
	private readonly RegisterCommandHandler _handler;

	public RegisterCommandHandlerTests()
	{
		var localizer = new Mock<IStringLocalizer<ErrorMessages>>();
		localizer.Setup(l => l[It.IsAny<string>()])
			.Returns((string name) => new LocalizedString(name, name));
		localizer.Setup(l => l[It.IsAny<string>(), It.IsAny<object[]>()])
			.Returns((string name, object[] _) => new LocalizedString(name, name));

		var tokenOptions = Options.Create(new ActivationTokenOptions { ExpiryHours = 24 });

		_handler = new RegisterCommandHandler(
			_userRepoMock.Object,
			_passwordHasherMock.Object,
			_emailServiceMock.Object,
			tokenOptions,
			localizer.Object);
	}

	private static RegisterCommand BuildCommand(
		string email = "new@example.com",
		string password = "Password1",
		string firstName = "Jan",
		string lastName = "Kowalski")
	{
		return new RegisterCommand(email, password, firstName, lastName);
	}

	private void SetupEmailFree()
	{
		_userRepoMock.Setup(r => r.EmailExistsAsync(It.IsAny<string>(), default)).ReturnsAsync(false);
	}

	private void SetupEmailTaken()
	{
		_userRepoMock.Setup(r => r.EmailExistsAsync(It.IsAny<string>(), default)).ReturnsAsync(true);
	}
}
