using AzureAISearchRagHybrid.Tests.Integration.Common;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace AzureAISearchRagHybrid.Tests.Integration.Repositories;

public sealed partial class PromptTemplateRepositoryTests : RepositoryTestBase
{
	[Fact]
	public async Task GetByNameAsync_NonExistingName_ReturnsNull()
	{
		var result = await _repo.GetByNameAsync("No Such Template");

		result.Should().BeNull();
	}

	[Fact]
	public async Task GetDefaultAsync_DefaultIsInactive_ReturnsNull()
	{
		// Clear any seed active defaults within this transaction.
		await Db.PromptTemplates
			.Where(t => t.IsDefault)
			.ExecuteUpdateAsync(s => s.SetProperty(t => t.IsDefault, false));

		Db.PromptTemplates.Add(NewTemplate("InactiveDefault", isActive: false, isDefault: true));
		await Db.SaveChangesAsync();

		var result = await _repo.GetDefaultAsync();

		result.Should().BeNull();
	}

	[Fact]
	public async Task DeleteAsync_SoftDeletesSetsIsActiveAndIsDefaultFalse()
	{
		var template = NewTemplate("To Delete", isDefault: true);
		Db.PromptTemplates.Add(template);
		await Db.SaveChangesAsync();

		await _repo.DeleteAsync(template.Id);
		await _repo.SaveChangesAsync();

		var deleted = await _repo.GetByIdAsync(template.Id);
		deleted!.IsActive.Should().BeFalse();
		deleted.IsDefault.Should().BeFalse();
	}

	[Fact]
	public async Task NameExistsAsync_NonExistingName_ReturnsFalse()
	{
		var exists = await _repo.NameExistsAsync("Ghost Template");

		exists.Should().BeFalse();
	}
}
