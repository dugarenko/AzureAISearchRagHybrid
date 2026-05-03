using AzureAISearchRagHybrid.Tests.Integration.Common;
using FluentAssertions;

namespace AzureAISearchRagHybrid.Tests.Integration.Repositories;

public sealed partial class AiModelsRepositoryTests : RepositoryTestBase
{
	[Fact]
	public async Task GetAllActiveWithTypeAsync_ReturnsOnlyActiveModels()
	{
		var type = await SeedTypeAsync();
		Db.AiModels.AddRange(
			NewModel("gpt-4", type.Id, isActive: true),
			NewModel("disabled", type.Id, isActive: false));
		await Db.SaveChangesAsync();

		var result = await _repo.GetAllActiveWithTypeAsync();

		result.Should().Contain(m => m.Name == "gpt-4");
		result.Should().NotContain(m => m.Name == "disabled");
	}

	[Fact]
	public async Task GetAllActiveWithTypeAsync_LoadsTypeNavigationProperty()
	{
		var type = await SeedTypeAsync("NavPropType");
		Db.AiModels.Add(NewModel("nav-prop-model", type.Id));
		await Db.SaveChangesAsync();

		var result = await _repo.GetAllActiveWithTypeAsync();

		var model = result.Should().ContainSingle(m => m.Name == "nav-prop-model").Subject;
		model.Type.Should().NotBeNull();
		model.Type.Name.Should().Be("NavPropType");
	}

	[Fact]
	public async Task GetAllActiveWithTypeAsync_OrdersByTypeThenSortOrderThenName()
	{
		var typeA = await SeedTypeAsync("AAA");
		var typeB = await SeedTypeAsync("BBB");
		Db.AiModels.AddRange(
			NewModel("z-model", typeA.Id, sortOrder: 2),
			NewModel("a-model", typeA.Id, sortOrder: 1),
			NewModel("b-model", typeB.Id, sortOrder: 0));
		await Db.SaveChangesAsync();

		var result = await _repo.GetAllActiveWithTypeAsync();

		var aaaModels = result.Where(m => m.Type.Name == "AAA").ToList();
		var bbbModels = result.Where(m => m.Type.Name == "BBB").ToList();

		aaaModels.Should().HaveCount(2);
		aaaModels[0].SortOrder.Should().Be(1);   // a-model
		aaaModels[1].SortOrder.Should().Be(2);   // z-model

		// AAA must appear before BBB in the full result
		var aaaLastIndex = result.Select((m, i) => (m, i)).Last(x => x.m.Type.Name == "AAA").i;
		var bbbFirstIndex = result.Select((m, i) => (m, i)).First(x => x.m.Type.Name == "BBB").i;
		aaaLastIndex.Should().BeLessThan(bbbFirstIndex);
	}

	[Fact]
	public async Task GetAllWithTypeAsync_ReturnsActiveAndInactiveModels()
	{
		var type = await SeedTypeAsync();
		Db.AiModels.AddRange(
			NewModel("active-model", type.Id, isActive: true),
			NewModel("inactive-model", type.Id, isActive: false));
		await Db.SaveChangesAsync();

		var result = await _repo.GetAllWithTypeAsync();

		result.Should().Contain(m => m.Name == "active-model");
		result.Should().Contain(m => m.Name == "inactive-model");
	}

	[Fact]
	public async Task GetByIdWithTypeAsync_ExistingId_ReturnsModelWithType()
	{
		var type = await SeedTypeAsync("EmbType");
		var model = NewModel("text-embedding-3-small", type.Id);
		Db.AiModels.Add(model);
		await Db.SaveChangesAsync();

		var result = await _repo.GetByIdWithTypeAsync(model.Id);

		result.Should().NotBeNull();
		result!.Name.Should().Be("text-embedding-3-small");
		result.Type.Name.Should().Be("EmbType");
	}

	[Fact]
	public async Task NameExistsInTypeAsync_ExistingNameInSameType_ReturnsTrue()
	{
		var type = await SeedTypeAsync();
		Db.AiModels.Add(NewModel("gpt-4", type.Id));
		await Db.SaveChangesAsync();

		var exists = await _repo.NameExistsInTypeAsync("gpt-4", type.Id);

		exists.Should().BeTrue();
	}

	[Fact]
	public async Task AddAsync_PersistsModel()
	{
		var type = await SeedTypeAsync();

		var model = await _repo.AddAsync(NewModel("new-model", type.Id));
		await _repo.SaveChangesAsync();

		var exists = await _repo.ExistsAsync(model.Id);
		exists.Should().BeTrue();
	}

	[Fact]
	public async Task UpdateAsync_ChangesModelName()
	{
		var type = await SeedTypeAsync();
		var model = NewModel("old-name", type.Id);
		Db.AiModels.Add(model);
		await Db.SaveChangesAsync();

		model.Name = "new-name";
		await _repo.UpdateAsync(model);
		await _repo.SaveChangesAsync();

		var updated = await _repo.GetByIdWithTypeAsync(model.Id);
		updated!.Name.Should().Be("new-name");
	}
}
