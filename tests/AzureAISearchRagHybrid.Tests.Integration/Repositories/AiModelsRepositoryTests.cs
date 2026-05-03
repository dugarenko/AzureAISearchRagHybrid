using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Infrastructure.Repositories;
using AzureAISearchRagHybrid.Tests.Integration.Common;
using Microsoft.EntityFrameworkCore;

namespace AzureAISearchRagHybrid.Tests.Integration.Repositories;

[Collection(nameof(DatabaseCollection))]
public sealed partial class AiModelsRepositoryTests : RepositoryTestBase
{
	private readonly AiModelsRepository _repo;

	public AiModelsRepositoryTests(DatabaseFixture fixture) : base(fixture)
	{
		_repo = new AiModelsRepository(Db, Localizer);
	}

	private async Task<AiModelType> SeedTypeAsync(string name = "LLM")
	{
		var existing = await Db.AiModelTypes.FirstOrDefaultAsync(t => t.Name == name);
		if (existing != null)
		{
			return existing;
		}
		var type = new AiModelType { Name = name };
		Db.AiModelTypes.Add(type);
		await Db.SaveChangesAsync();
		return type;
	}

	private static AiModel NewModel(string name, int typeId, bool isActive = true, int sortOrder = 0)
	{
		return new AiModel
		{
			Name = name,
			TypeId = typeId,
			IsActive = isActive,
			SortOrder = sortOrder,
		};
	}
}
