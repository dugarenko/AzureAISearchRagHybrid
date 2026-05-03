using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Infrastructure.Repositories;
using AzureAISearchRagHybrid.Tests.Integration.Common;
using Microsoft.EntityFrameworkCore;

namespace AzureAISearchRagHybrid.Tests.Integration.Repositories;

[Collection(nameof(DatabaseCollection))]
public sealed partial class DataSourceRepositoryTests : RepositoryTestBase
{
	private readonly DataSourceRepository _repo;

	public DataSourceRepositoryTests(DatabaseFixture fixture) : base(fixture)
	{
		_repo = new DataSourceRepository(Db, Localizer);
	}

	private async Task<DataSourceType> SeedTypeAsync(string name)
	{
		var existing = await Db.DataSourceTypes.FirstOrDefaultAsync(t => t.Name == name);
		if (existing != null)
		{
			return existing;
		}

		var type = new DataSourceType
		{
			Name = name,
			DisplayName = name,
			IsActive = true,
		};
		Db.DataSourceTypes.Add(type);
		await Db.SaveChangesAsync();
		return type;
	}

	private static DataSource NewDataSource(string name, int typeId, bool isActive = true)
	{
		return new DataSource
		{
			Name = name,
			DataSourceTypeId = typeId,
			IsActive = isActive,
			IsDeleted = false,
			CreatedAt = DateTime.UtcNow,
			CreatedBy = "test",
		};
	}
}
