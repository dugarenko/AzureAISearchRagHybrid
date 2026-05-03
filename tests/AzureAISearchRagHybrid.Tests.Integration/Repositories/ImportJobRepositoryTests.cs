using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Enums;
using AzureAISearchRagHybrid.Infrastructure.Repositories;
using AzureAISearchRagHybrid.Tests.Integration.Common;

namespace AzureAISearchRagHybrid.Tests.Integration.Repositories;

[Collection(nameof(DatabaseCollection))]
public sealed partial class ImportJobRepositoryTests : RepositoryTestBase
{
	private readonly ImportJobRepository _repo;

	public ImportJobRepositoryTests(DatabaseFixture fixture) : base(fixture)
	{
		_repo = new ImportJobRepository(Db, Localizer);
	}

	private async Task<DataSource> SeedDataSourceAsync(string name)
	{
		var type = new DataSourceType
		{
			Name = $"DST-{Guid.NewGuid():N}",
			DisplayName = "Test",
			IsActive = true,
		};
		Db.DataSourceTypes.Add(type);
		await Db.SaveChangesAsync();

		var ds = new DataSource
		{
			Name = name,
			DataSourceTypeId = type.Id,
			IsActive = true,
			CreatedAt = DateTime.UtcNow,
			CreatedBy = "test",
		};
		Db.DataSources.Add(ds);
		await Db.SaveChangesAsync();
		return ds;
	}

	private static ImportJob NewJob(int dataSourceId, ImportJobStatus status = ImportJobStatus.Pending)
	{
		return new ImportJob
		{
			DataSourceId = dataSourceId,
			Status = (int)status,
			CreatedAt = DateTime.UtcNow,
			CreatedBy = "test",
		};
	}
}
