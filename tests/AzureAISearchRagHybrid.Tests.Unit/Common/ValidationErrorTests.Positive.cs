using AzureAISearchRagHybrid.Core.Common;
using FluentAssertions;

namespace AzureAISearchRagHybrid.Tests.Unit.Common;

public partial class ValidationErrorTests
{
	[Fact]
	public void Constructor_WithFailures_ShouldStoreFailures()
	{
		var failures = new[] { new ValidationFailure("Email", "Invalid email") };

		var error = new ValidationError(failures);

		error.Failures.Should().HaveCount(1);
		error.Failures[0].PropertyName.Should().Be("Email");
		error.Failures[0].ErrorMessage.Should().Be("Invalid email");
	}

	[Fact]
	public void Constructor_WithFailures_ShouldHaveValidationType()
	{
		var error = new ValidationError([new ValidationFailure("Name", "Required")]);

		error.Type.Should().Be(ErrorType.Validation);
	}

	[Fact]
	public void Constructor_WithFailures_ShouldHaveValidationCode()
	{
		var error = new ValidationError([new ValidationFailure("Name", "Required")]);

		error.Code.Should().Be("ValidationError.DefaultMessage");
	}

	[Fact]
	public void Constructor_PropertyAndMessage_ShouldCreateSingleFailure()
	{
		var error = new ValidationError("Password", "Too short");

		error.Failures.Should().HaveCount(1);
		error.Failures[0].PropertyName.Should().Be("Password");
		error.Failures[0].ErrorMessage.Should().Be("Too short");
	}

	[Fact]
	public void FromDictionary_MultipleProperties_ShouldCreateFailures()
	{
		var dict = new Dictionary<string, IEnumerable<string>>
		{
			["Email"] = ["Invalid format", "Too long"],
			["Name"] = ["Required"]
		};

		var error = ValidationError.FromDictionary(dict);

		error.Failures.Should().HaveCount(3);
	}

	[Fact]
	public void FromDictionary_EmptyDictionary_ShouldCreateEmptyFailures()
	{
		var error = ValidationError.FromDictionary(new Dictionary<string, IEnumerable<string>>());

		error.Failures.Should().BeEmpty();
	}

	[Fact]
	public void ToFailureResult_Generic_ShouldReturnFailure()
	{
		var error = new ValidationError("Email", "Invalid");

		var result = error.ToFailureResult<string>();

		result.IsFailure.Should().BeTrue();
		result.Error.Should().Be(error);
	}

	[Fact]
	public void ToFailureResult_NonGeneric_ShouldReturnFailure()
	{
		var error = new ValidationError("Email", "Invalid");

		var result = error.ToFailureResult();

		result.IsFailure.Should().BeTrue();
		result.Error.Should().Be(error);
	}
}
