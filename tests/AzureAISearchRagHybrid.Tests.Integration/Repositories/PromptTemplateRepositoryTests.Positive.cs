using AzureAISearchRagHybrid.Tests.Integration.Common;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace AzureAISearchRagHybrid.Tests.Integration.Repositories;

public sealed partial class PromptTemplateRepositoryTests : RepositoryTestBase
{
	[Fact]
	public async Task GetAllAsync_IncludeInactiveFalse_ReturnsOnlyActive()
	{
		Db.PromptTemplates.AddRange(
			NewTemplate("Active1"),
			NewTemplate("Active2"),
			NewTemplate("Inactive", isActive: false));
		await Db.SaveChangesAsync();

		var result = await _repo.GetAllAsync(page: 1, pageSize: 50, includeInactive: false);

		result.Items.Should().Contain(t => t.Name == "Active1");
		result.Items.Should().Contain(t => t.Name == "Active2");
		result.Items.Should().NotContain(t => t.Name == "Inactive");
	}

	[Fact]
	public async Task GetAllAsync_IncludeInactiveTrue_ReturnsAll()
	{
		Db.PromptTemplates.AddRange(
			NewTemplate("ActiveForAll"),
			NewTemplate("InactiveForAll", isActive: false));
		await Db.SaveChangesAsync();

		var result = await _repo.GetAllAsync(page: 1, pageSize: 50, includeInactive: true);

		result.Items.Should().Contain(t => t.Name == "ActiveForAll");
		result.Items.Should().Contain(t => t.Name == "InactiveForAll");
	}

	[Fact]
	public async Task GetAllAsync_Paged_ReturnsCorrectPage()
	{
		for (var i = 1; i <= 5; i++)
			Db.PromptTemplates.Add(NewTemplate($"Template{i:D2}"));
		await Db.SaveChangesAsync();

		var result = await _repo.GetAllAsync(page: 2, pageSize: 2);

		result.Items.Should().HaveCount(2);
		result.TotalCount.Should().BeGreaterThanOrEqualTo(5);
		result.Page.Should().Be(2);
	}

	[Fact]
	public async Task GetAllAsync_OrderedByName()
	{
		Db.PromptTemplates.AddRange(
			NewTemplate("Zebra"),
			NewTemplate("Apple"),
			NewTemplate("Mango"));
		await Db.SaveChangesAsync();

		var result = await _repo.GetAllAsync(page: 1, pageSize: 50);

		result.Items.Select(t => t.Name).Should().BeInAscendingOrder();
	}

	[Fact]
	public async Task GetActiveAsync_ReturnsOnlyActiveOrderedByName()
	{
		Db.PromptTemplates.AddRange(
			NewTemplate("B-Active"),
			NewTemplate("A-Active"),
			NewTemplate("Inactive", isActive: false));
		await Db.SaveChangesAsync();

		var result = await _repo.GetActiveAsync();

		result.Should().NotContain(t => t.Name == "Inactive");
		result.Select(t => t.Name).Should().BeInAscendingOrder();
		var inserted = result.Where(t => t.Name is "A-Active" or "B-Active").ToList();
		inserted[0].Name.Should().Be("A-Active");
		inserted[1].Name.Should().Be("B-Active");
	}

	[Fact]
	public async Task GetByIdAsync_ExistingId_ReturnsTemplate()
	{
		var template = NewTemplate("RAG Default");
		Db.PromptTemplates.Add(template);
		await Db.SaveChangesAsync();

		var result = await _repo.GetByIdAsync(template.Id);

		result.Should().NotBeNull();
		result!.Name.Should().Be("RAG Default");
	}

	[Fact]
	public async Task GetByNameAsync_ExistingName_ReturnsTemplate()
	{
		Db.PromptTemplates.Add(NewTemplate("Named Template"));
		await Db.SaveChangesAsync();

		var result = await _repo.GetByNameAsync("Named Template");

		result.Should().NotBeNull();
		result!.SystemPrompt.Should().Be("You are Named Template.");
	}

	[Fact]
	public async Task GetDefaultAsync_ActiveDefaultExists_ReturnsIt()
	{
		// Clear any seed defaults within this transaction before asserting own data.
		await Db.PromptTemplates
			.Where(t => t.IsDefault)
			.ExecuteUpdateAsync(s => s.SetProperty(t => t.IsDefault, false));

		Db.PromptTemplates.AddRange(
			NewTemplate("Regular"),
			NewTemplate("TheDefault", isDefault: true));
		await Db.SaveChangesAsync();

		var result = await _repo.GetDefaultAsync();

		result.Should().NotBeNull();
		result!.Name.Should().Be("TheDefault");
	}

	[Fact]
	public async Task AddAsync_PersistsTemplate()
	{
		var template = await _repo.AddAsync(NewTemplate("New Template"));
		await _repo.SaveChangesAsync();

		var exists = await _repo.ExistsAsync(template.Id);
		exists.Should().BeTrue();
	}

	[Fact]
	public async Task NameExistsAsync_ExistingName_ReturnsTrue()
	{
		Db.PromptTemplates.Add(NewTemplate("Existing"));
		await Db.SaveChangesAsync();

		var exists = await _repo.NameExistsAsync("Existing");

		exists.Should().BeTrue();
	}

	[Fact]
	public async Task SetDefaultAsync_SetsOnlyOneAsDefault()
	{
		var t1 = NewTemplate("T1", isDefault: true);
		var t2 = NewTemplate("T2");
		var t3 = NewTemplate("T3");
		Db.PromptTemplates.AddRange(t1, t2, t3);
		await Db.SaveChangesAsync();

		await _repo.SetDefaultAsync(t2.Id);
		await _repo.SaveChangesAsync();

		var all = await _repo.GetAllAsync(1, 50, includeInactive: true);
		all.Items.Single(t => t.IsDefault).Id.Should().Be(t2.Id);
		all.Items.Where(t => !t.IsDefault).Select(t => t.Id).Should().Contain([t1.Id, t3.Id]);
	}
}
