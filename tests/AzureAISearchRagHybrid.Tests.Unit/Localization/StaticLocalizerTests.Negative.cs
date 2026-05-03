using AzureAISearchRagHybrid.Localization;
using AzureAISearchRagHybrid.Localization.Resources;
using FluentAssertions;
using System.Globalization;

namespace AzureAISearchRagHybrid.Tests.Unit.Localization;

public partial class StaticLocalizerTests
{
	[Fact]
	public void ForCulture_WithInvalidCultureName_ThrowsCultureNotFoundException()
	{
		var act = () => StaticLocalizer.ForCulture(LogMessages.ResourceManager, "xx-INVALID-999");

		act.Should().Throw<CultureNotFoundException>();
	}
}
