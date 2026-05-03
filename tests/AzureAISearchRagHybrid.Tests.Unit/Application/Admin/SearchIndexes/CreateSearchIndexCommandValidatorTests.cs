using AzureAISearchRagHybrid.Application.Admin.SearchIndexes.Commands;
using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.Extensions.Localization;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.SearchIndexes;

public partial class CreateSearchIndexCommandValidatorTests
{
	private readonly CreateSearchIndexCommandValidator _validator;

	public CreateSearchIndexCommandValidatorTests()
	{
		var localizerMock = new Mock<IStringLocalizer<ValidationMessages>>();
		localizerMock
			.Setup(l => l[It.IsAny<string>()])
			.Returns((string name) => new LocalizedString(name, name));

		_validator = new CreateSearchIndexCommandValidator(localizerMock.Object);
	}

	private static CreateSearchIndexCommand ValidCommand()
	{
		return new CreateSearchIndexCommand
		{
			Name = "my-index",
			SortOrder = 0,
			IsActive = true,
			IndexSchema = "{}"
		};
	}
}
