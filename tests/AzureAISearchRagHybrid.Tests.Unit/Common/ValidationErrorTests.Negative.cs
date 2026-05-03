using AzureAISearchRagHybrid.Core.Common;
using FluentAssertions;

namespace AzureAISearchRagHybrid.Tests.Unit.Common;

public partial class ValidationErrorTests
{
	[Fact]
	public void Constructor_NullFailures_ShouldThrowArgumentNullException()
	{
		var act = () => new ValidationError((IReadOnlyList<ValidationFailure>)null!);

		act.Should().Throw<ArgumentNullException>();
	}
}
