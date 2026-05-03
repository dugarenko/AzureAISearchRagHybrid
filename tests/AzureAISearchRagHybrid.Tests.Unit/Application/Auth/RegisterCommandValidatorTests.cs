using AzureAISearchRagHybrid.Application.Auth.Commands;
using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.Extensions.Localization;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Auth;

public partial class RegisterCommandValidatorTests
{
	private readonly RegisterCommandValidator _validator;

	public RegisterCommandValidatorTests()
	{
		var localizer = new Mock<IStringLocalizer<ValidationMessages>>();
		localizer.Setup(l => l[It.IsAny<string>()])
			.Returns((string name) => new LocalizedString(name, name));
		localizer.Setup(l => l[It.IsAny<string>(), It.IsAny<object[]>()])
			.Returns((string name, object[] _) => new LocalizedString(name, name));

		_validator = new RegisterCommandValidator(localizer.Object);
	}

	private static RegisterCommand Valid()
	{
		return new RegisterCommand("user@example.com", "Password1", "Jan", "Kowalski");
	}
}
