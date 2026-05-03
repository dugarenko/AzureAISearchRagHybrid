using AzureAISearchRagHybrid.Application.Documents;
using FluentValidation.TestHelper;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Documents;

public partial class UploadDocumentCommandValidatorTests
{
	[Fact]
	public void Validate_ValidCommand_ShouldPass()
	{
		var result = _validator.TestValidate(Valid());
		result.ShouldNotHaveAnyValidationErrors();
	}

	[Fact]
	public void Validate_FileSizeAtMax_ShouldPass()
	{
		var result = _validator.TestValidate(Valid() with { FileSizeBytes = AcceptedFileTypes.MaxFileSizeBytes });
		result.ShouldNotHaveValidationErrorFor(x => x.FileSizeBytes);
	}

	[Fact]
	public void Validate_SupportedContentType_ShouldPass()
	{
		var result = _validator.TestValidate(Valid() with { ContentType = "text/plain" });
		result.ShouldNotHaveValidationErrorFor(x => x.ContentType);
	}

	[Fact]
	public void Validate_FileNameAtMaxLength_ShouldPass()
	{
		var result = _validator.TestValidate(Valid() with { FileName = new string('a', 496) + ".txt" });
		result.ShouldNotHaveValidationErrorFor(x => x.FileName);
	}

	[Fact]
	public void Validate_FileNameOneChar_ShouldPass()
	{
		var result = _validator.TestValidate(Valid() with { FileName = "a" });
		result.ShouldNotHaveValidationErrorFor(x => x.FileName);
	}

	[Fact]
	public void Validate_FileSizeOne_ShouldPass()
	{
		var result = _validator.TestValidate(Valid() with { FileSizeBytes = 1 });
		result.ShouldNotHaveValidationErrorFor(x => x.FileSizeBytes);
	}
}
