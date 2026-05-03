using AzureAISearchRagHybrid.Application.Admin.DataSources.Commands;
using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.Extensions.Localization;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.DataSources;

public partial class CreateDataSourceCommandValidatorTests
{
	private readonly CreateDataSourceCommandValidator _validator;

	public CreateDataSourceCommandValidatorTests()
	{
		var localizer = new Mock<IStringLocalizer<ValidationMessages>>();
		localizer.Setup(l => l[It.IsAny<string>()])
			.Returns((string name) => new LocalizedString(name, name));
		localizer.Setup(l => l[It.IsAny<string>(), It.IsAny<object[]>()])
			.Returns((string name, object[] _) => new LocalizedString(name, name));

		_validator = new CreateDataSourceCommandValidator(localizer.Object);
	}

	private static CreateDataSourceCommand Valid() =>
		new("My Source", 1, null, null, null);
}
