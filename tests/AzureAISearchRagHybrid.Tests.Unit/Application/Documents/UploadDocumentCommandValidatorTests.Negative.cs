using AzureAISearchRagHybrid.Application.Documents;
using AzureAISearchRagHybrid.Application.Documents.Commands.UploadDocument;
using FluentAssertions;
using FluentValidation.TestHelper;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Documents;

public partial class UploadDocumentCommandValidatorTests
{
	[Fact]
	public void Validate_EmptyFileName_ShouldFail()
	{
		var result = _validator.TestValidate(Valid() with { FileName = "" });
		result.ShouldHaveValidationErrorFor(x => x.FileName);
	}

	[Fact]
	public void Validate_FileNameTooLong_ShouldFail()
	{
		var result = _validator.TestValidate(Valid() with { FileName = new string('a', 501) + ".txt" });
		result.ShouldHaveValidationErrorFor(x => x.FileName);
	}

	[Fact]
	public void Validate_FileSizeZero_ShouldFail()
	{
		var result = _validator.TestValidate(Valid() with { FileSizeBytes = 0 });
		result.ShouldHaveValidationErrorFor(x => x.FileSizeBytes);
	}

	[Fact]
	public void Validate_FileSizeNegative_ShouldFail()
	{
		var result = _validator.TestValidate(Valid() with { FileSizeBytes = -1 });
		result.ShouldHaveValidationErrorFor(x => x.FileSizeBytes);
	}

	[Fact]
	public void Validate_FileSizeAboveMax_ShouldFail()
	{
		var result = _validator.TestValidate(Valid() with { FileSizeBytes = AcceptedFileTypes.MaxFileSizeBytes + 1 });
		result.ShouldHaveValidationErrorFor(x => x.FileSizeBytes);
	}

	[Fact]
	public void Validate_EmptyContentType_ShouldFail()
	{
		var result = _validator.TestValidate(Valid() with { ContentType = "" });
		result.ShouldHaveValidationErrorFor(x => x.ContentType);
	}

	[Fact]
	public void Validate_UnsupportedContentType_ShouldFail()
	{
		var result = _validator.TestValidate(Valid() with { ContentType = "application/pdf" });
		result.ShouldHaveValidationErrorFor(x => x.ContentType);
	}

	[Fact]
	public void Validate_EmptyContent_ShouldFail()
	{
		var result = _validator.TestValidate(Valid() with { Content = "" });
		result.ShouldHaveValidationErrorFor(x => x.Content);
	}

	[Fact]
	public void Validate_WhitespaceContentType_ShouldFail()
	{
		var result = _validator.TestValidate(Valid() with { ContentType = "   " });
		result.ShouldHaveValidationErrorFor(x => x.ContentType);
	}

	[Fact]
	public void Validate_AllFieldsInvalid_ShouldReturnMultipleErrors()
	{
		var validation = _validator.Validate(new UploadDocumentCommand("", 0, "", ""));
		validation.IsValid.Should().BeFalse();
		validation.Errors.Count.Should().BeGreaterThan(1);
	}
}
