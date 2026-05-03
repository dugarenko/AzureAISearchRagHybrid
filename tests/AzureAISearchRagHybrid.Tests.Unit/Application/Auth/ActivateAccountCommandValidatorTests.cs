using AzureAISearchRagHybrid.Application.Auth.Commands;
using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.Extensions.Localization;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Auth;

public partial class ActivateAccountCommandValidatorTests
{
	private readonly ActivateAccountCommandValidator _validator;

	public ActivateAccountCommandValidatorTests()
	{
		var localizer = new Mock<IStringLocalizer<ValidationMessages>>();
		localizer.Setup(l => l[It.IsAny<string>()])
			.Returns((string name) => new LocalizedString(name, name));

		_validator = new ActivateAccountCommandValidator(localizer.Object);
	}
}
