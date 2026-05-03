using AzureAISearchRagHybrid.Application.Admin.DocumentReviews.Commands;
using FluentAssertions;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.DocumentReviews;

public partial class RejectDocumentCommandValidatorTests
{
	[Fact]
	public void Validate_ValidCommand_ShouldPass()
	{
		var command = new RejectDocumentCommand(1, "Content does not meet quality standards.");

		var result = _validator.Validate(command);

		result.IsValid.Should().BeTrue();
	}

	[Fact]
	public void Validate_ReasonAtMaxLength_ShouldPass()
	{
		var command = new RejectDocumentCommand(1, new string('x', 1000));

		var result = _validator.Validate(command);

		result.IsValid.Should().BeTrue();
	}
}
