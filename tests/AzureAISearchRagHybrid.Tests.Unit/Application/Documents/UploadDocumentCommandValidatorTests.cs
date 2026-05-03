using AzureAISearchRagHybrid.Application.Documents.Commands.UploadDocument;
using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.Extensions.Localization;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Documents;

public partial class UploadDocumentCommandValidatorTests
{
	private readonly UploadDocumentCommandValidator _validator;

	public UploadDocumentCommandValidatorTests()
	{
		var localizer = new Mock<IStringLocalizer<ValidationMessages>>();
		localizer.Setup(l => l[It.IsAny<string>()])
			.Returns((string name) => new LocalizedString(name, name));
		localizer.Setup(l => l[It.IsAny<string>(), It.IsAny<object[]>()])
			.Returns((string name, object[] _) => new LocalizedString(name, name));

		_validator = new UploadDocumentCommandValidator(localizer.Object);
	}

	private static UploadDocumentCommand Valid()
	{
		return new UploadDocumentCommand("document.txt", 1024, "text/plain", "Some file content");
	}
}
