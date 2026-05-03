using AzureAISearchRagHybrid.Application.Admin.DocumentReviews.Commands;
using FluentAssertions;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.DocumentReviews;

public partial class RejectDocumentCommandValidatorTests
{
	[Fact]
	public void Validate_EmptyReason_ShouldFail()
	{
		var command = new RejectDocumentCommand(1, "");

		var result = _validator.Validate(command);

		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "Reason");
	}

	[Fact]
	public void Validate_NullReason_ShouldFail()
	{
		var command = new RejectDocumentCommand(1, null!);

		var result = _validator.Validate(command);

		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "Reason");
	}

	[Fact]
	public void Validate_ReasonTooLong_ShouldFail()
	{
		var command = new RejectDocumentCommand(1, new string('x', 1001));

		var result = _validator.Validate(command);

		result.IsValid.Should().BeFalse();
		result.Errors.Should().Contain(e => e.PropertyName == "Reason");
	}
}
