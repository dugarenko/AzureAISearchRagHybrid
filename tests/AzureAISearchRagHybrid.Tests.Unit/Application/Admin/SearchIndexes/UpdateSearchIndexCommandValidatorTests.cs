using AzureAISearchRagHybrid.Application.Admin.SearchIndexes.Commands;
using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.Extensions.Localization;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.SearchIndexes;

public partial class UpdateSearchIndexCommandValidatorTests
{
	private readonly UpdateSearchIndexCommandValidator _validator;

	public UpdateSearchIndexCommandValidatorTests()
	{
		var localizerMock = new Mock<IStringLocalizer<ValidationMessages>>();
		localizerMock
			.Setup(l => l[It.IsAny<string>()])
			.Returns((string name) => new LocalizedString(name, name));

		_validator = new UpdateSearchIndexCommandValidator(localizerMock.Object);
	}

	private static UpdateSearchIndexCommand ValidCommand()
	{
		return new UpdateSearchIndexCommand
		{
			Id = 1,
			Name = "my-index",
			SortOrder = 0,
			IsActive = true,
			IndexSchema = "{}"
		};
	}
}
