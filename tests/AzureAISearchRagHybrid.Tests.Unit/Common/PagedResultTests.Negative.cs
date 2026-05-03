using AzureAISearchRagHybrid.Core.Common;
using FluentAssertions;

namespace AzureAISearchRagHybrid.Tests.Unit.Common;

public partial class PagedResultTests
{
	[Fact]
	public void Constructor_PageZero_ShouldThrow()
	{
		var act = () => new PagedResult<string>([], 0, 0, 10);

		act.Should().Throw<ArgumentOutOfRangeException>().WithParameterName("page");
	}

	[Fact]
	public void Constructor_PageSizeZero_ShouldThrow()
	{
		var act = () => new PagedResult<string>([], 0, 1, 0);

		act.Should().Throw<ArgumentOutOfRangeException>().WithParameterName("pageSize");
	}

	[Fact]
	public void Constructor_NullItems_ShouldThrow()
	{
		var act = () => new PagedResult<string>(null!, 0, 1, 10);

		act.Should().Throw<ArgumentNullException>();
	}
}
