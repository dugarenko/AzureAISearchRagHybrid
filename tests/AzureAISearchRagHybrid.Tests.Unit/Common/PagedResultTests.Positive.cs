using AzureAISearchRagHybrid.Core.Common;
using FluentAssertions;

namespace AzureAISearchRagHybrid.Tests.Unit.Common;

public partial class PagedResultTests
{
	[Fact]
	public void Constructor_ValidArguments_ShouldStoreProperties()
	{
		var items = new[] { "a", "b", "c" };

		var result = new PagedResult<string>(items, 30, 2, 10);

		result.Items.Should().BeEquivalentTo(items);
		result.TotalCount.Should().Be(30);
		result.Page.Should().Be(2);
		result.PageSize.Should().Be(10);
	}

	[Fact]
	public void Constructor_ShouldCalculateTotalPages()
	{
		var result = new PagedResult<int>([], 25, 1, 10);

		result.TotalPages.Should().Be(3);
	}

	[Fact]
	public void Constructor_ZeroItems_TotalPagesShouldBeOne()
	{
		var result = new PagedResult<int>([], 0, 1, 10);

		result.TotalPages.Should().Be(1);
	}

	[Fact]
	public void Constructor_ExactlyOnePage_TotalPagesShouldBeOne()
	{
		var result = new PagedResult<int>(Enumerable.Range(1, 10).ToList(), 10, 1, 10);

		result.TotalPages.Should().Be(1);
	}

	[Fact]
	public void HasPreviousPage_FirstPage_ShouldBeFalse()
	{
		var result = new PagedResult<int>([], 50, 1, 10);

		result.HasPreviousPage.Should().BeFalse();
	}

	[Fact]
	public void HasPreviousPage_SecondPage_ShouldBeTrue()
	{
		var result = new PagedResult<int>([], 50, 2, 10);

		result.HasPreviousPage.Should().BeTrue();
	}

	[Fact]
	public void HasNextPage_LastPage_ShouldBeFalse()
	{
		var result = new PagedResult<int>([], 10, 1, 10);

		result.HasNextPage.Should().BeFalse();
	}

	[Fact]
	public void HasNextPage_NotLastPage_ShouldBeTrue()
	{
		var result = new PagedResult<int>([], 20, 1, 10);

		result.HasNextPage.Should().BeTrue();
	}

	[Fact]
	public void Empty_ShouldReturnEmptyItems()
	{
		var result = PagedResult<string>.Empty();

		result.Items.Should().BeEmpty();
		result.TotalCount.Should().Be(0);
	}

	[Fact]
	public void Empty_ShouldUseDefaultPageValues()
	{
		var result = PagedResult<string>.Empty();

		result.Page.Should().Be(1);
		result.PageSize.Should().Be(10);
	}

	[Fact]
	public void Map_ShouldProjectItems()
	{
		var result = new PagedResult<int>([1, 2, 3], 3, 1, 10);

		var mapped = result.Map(x => x.ToString());

		mapped.Items.Should().BeEquivalentTo(["1", "2", "3"]);
		mapped.TotalCount.Should().Be(3);
		mapped.Page.Should().Be(1);
	}

	[Fact]
	public void ToResult_ShouldReturnSuccessResult()
	{
		var paged = PagedResult<string>.Empty();

		var result = paged.ToResult();

		result.IsSuccess.Should().BeTrue();
		result.Value.Should().Be(paged);
	}
}
