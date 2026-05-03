using AzureAISearchRagHybrid.Tests.Integration.Common;
using FluentAssertions;

namespace AzureAISearchRagHybrid.Tests.Integration.Repositories;

public sealed partial class AiModelsRepositoryTests : RepositoryTestBase
{
	[Fact]
	public async Task GetByIdWithTypeAsync_NonExistingId_ReturnsNull()
	{
		var result = await _repo.GetByIdWithTypeAsync(int.MaxValue);

		result.Should().BeNull();
	}

	[Fact]
	public async Task NameExistsInTypeAsync_SameNameDifferentType_ReturnsFalse()
	{
		var typeA = await SeedTypeAsync("TypeA");
		var typeB = await SeedTypeAsync("TypeB");
		Db.AiModels.Add(NewModel("gpt-4", typeA.Id));
		await Db.SaveChangesAsync();

		var exists = await _repo.NameExistsInTypeAsync("gpt-4", typeB.Id);

		exists.Should().BeFalse();
	}

	[Fact]
	public async Task NameExistsInTypeAsync_WithExcludeId_IgnoresOwnRecord()
	{
		var type = await SeedTypeAsync();
		var model = NewModel("gpt-4", type.Id);
		Db.AiModels.Add(model);
		await Db.SaveChangesAsync();

		var exists = await _repo.NameExistsInTypeAsync("gpt-4", type.Id, model.Id);

		exists.Should().BeFalse();
	}

	[Fact]
	public async Task DeleteAsync_RemovesModel()
	{
		var type = await SeedTypeAsync();
		var model = NewModel("to-delete", type.Id);
		Db.AiModels.Add(model);
		await Db.SaveChangesAsync();

		await _repo.DeleteAsync(model.Id);
		await _repo.SaveChangesAsync();

		var exists = await _repo.ExistsAsync(model.Id);
		exists.Should().BeFalse();
	}

	[Fact]
	public async Task ExistsAsync_NonExistingId_ReturnsFalse()
	{
		var exists = await _repo.ExistsAsync(int.MaxValue);

		exists.Should().BeFalse();
	}
}
