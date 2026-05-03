using AzureAISearchRagHybrid.Tests.Integration.Common;
using FluentAssertions;

namespace AzureAISearchRagHybrid.Tests.Integration.Repositories;

public sealed partial class DataSourceTypeRepositoryTests : RepositoryTestBase
{
	[Fact]
	public async Task GetAllActiveAsync_OnlyActiveTypes_ReturnsActiveOrderedBySortOrder()
	{
		Db.DataSourceTypes.AddRange(
			NewType("CloudStorage", isActive: true, sortOrder: 2),
			NewType("AzureBlob", isActive: true, sortOrder: 1),
			NewType("Disabled", isActive: false, sortOrder: 0));
		await Db.SaveChangesAsync();

		var result = await _repo.GetAllActiveAsync();

		result.Should().NotContain(t => t.Name == "Disabled");
		result.Select(t => t.SortOrder).Should().BeInAscendingOrder();
		var inserted = result.Where(t => t.Name is "CloudStorage" or "AzureBlob").ToList();
		inserted[0].Name.Should().Be("AzureBlob");
		inserted[1].Name.Should().Be("CloudStorage");
	}

	[Fact]
	public async Task GetByIdAsync_ExistingId_ReturnsType()
	{
		var type = NewType("SharePoint");
		Db.DataSourceTypes.Add(type);
		await Db.SaveChangesAsync();

		var result = await _repo.GetByIdAsync(type.Id);

		result.Should().NotBeNull();
		result!.Name.Should().Be("SharePoint");
		result.DisplayName.Should().Be("SharePoint Display");
	}
}
