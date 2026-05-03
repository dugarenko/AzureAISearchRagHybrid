using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Enums;
using AzureAISearchRagHybrid.Infrastructure.Repositories;
using AzureAISearchRagHybrid.Tests.Integration.Common;

namespace AzureAISearchRagHybrid.Tests.Integration.Repositories;

[Collection(nameof(DatabaseCollection))]
public sealed partial class SourceDocumentRepositoryTests : RepositoryTestBase
{
	private readonly SourceDocumentRepository _repo;

	public SourceDocumentRepositoryTests(DatabaseFixture fixture) : base(fixture)
	{
		_repo = new SourceDocumentRepository(Db, Localizer);
	}

	private async Task<DataSource> SeedDataSourceAsync(string name)
	{
		var type = new DataSourceType { Name = $"DST-{Guid.NewGuid():N}", DisplayName = "T", IsActive = true };
		Db.DataSourceTypes.Add(type);
		await Db.SaveChangesAsync();

		var ds = new DataSource { Name = name, DataSourceTypeId = type.Id, IsActive = true, CreatedAt = DateTime.UtcNow, CreatedBy = "test" };
		Db.DataSources.Add(ds);
		await Db.SaveChangesAsync();
		return ds;
	}

	private static SourceDocument NewDoc(int dataSourceId, string externalId, string title,
		SourceDocumentStatus status = SourceDocumentStatus.Indexed, bool isActive = true)
	{
		return new SourceDocument
		{
			DataSourceId = dataSourceId,
			ExternalId = externalId,
			Title = title,
			Status = (int)status,
			IsActive = isActive,
			IsDeleted = false,
			CreatedAt = DateTime.UtcNow,
			CreatedBy = "test",
		};
	}
}
