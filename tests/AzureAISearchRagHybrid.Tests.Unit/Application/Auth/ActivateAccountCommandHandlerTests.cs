using AzureAISearchRagHybrid.Application.Auth.Commands;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.Extensions.Localization;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Auth;

public partial class ActivateAccountCommandHandlerTests
{
	private readonly Mock<IUserRepository> _userRepoMock = new();
	private readonly ActivateAccountCommandHandler _handler;

	public ActivateAccountCommandHandlerTests()
	{
		var localizer = new Mock<IStringLocalizer<ErrorMessages>>();
		localizer.Setup(l => l[It.IsAny<string>()])
			.Returns((string name) => new LocalizedString(name, name));

		_handler = new ActivateAccountCommandHandler(_userRepoMock.Object, localizer.Object);
	}

	private static User BuildInactiveUser(DateTime? tokenExpiry = null) => new()
	{
		Id = 1,
		Email = "user@example.com",
		PasswordHash = "hash",
		FirstName = "Jan",
		LastName = "Kowalski",
		IsActive = false,
		ActivationToken = "valid-token",
		ActivationTokenExpiresAt = tokenExpiry ?? DateTime.UtcNow.AddHours(1)
	};
}
