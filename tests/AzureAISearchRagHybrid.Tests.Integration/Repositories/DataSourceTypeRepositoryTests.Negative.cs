using AzureAISearchRagHybrid.Tests.Integration.Common;
using FluentAssertions;

namespace AzureAISearchRagHybrid.Tests.Integration.Repositories;

public sealed partial class DataSourceTypeRepositoryTests : RepositoryTestBase
{
	[Fact]
	public async Task GetAllActiveAsync_InactiveTypeIsExcluded()
	{
		Db.DataSourceTypes.Add(NewType("OnlyInactive", isActive: false));
		await Db.SaveChangesAsync();

		var result = await _repo.GetAllActiveAsync();

		result.Should().NotContain(t => t.Name == "OnlyInactive");
	}

	[Fact]
	public async Task GetByIdAsync_NonExistingId_ReturnsNull()
	{
		var result = await _repo.GetByIdAsync(int.MaxValue);

		result.Should().BeNull();
	}

	[Fact]
	public async Task GetByIdAsync_InactiveType_ReturnsIt()
	{
		var type = NewType("Legacy", isActive: false);
		Db.DataSourceTypes.Add(type);
		await Db.SaveChangesAsync();

		var result = await _repo.GetByIdAsync(type.Id);

		result.Should().NotBeNull();
		result!.IsActive.Should().BeFalse();
	}
}
