using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Infrastructure.Repositories;
using AzureAISearchRagHybrid.Tests.Integration.Common;

namespace AzureAISearchRagHybrid.Tests.Integration.Repositories;

[Collection(nameof(DatabaseCollection))]
public sealed partial class DataSourceTypeRepositoryTests : RepositoryTestBase
{
	private readonly DataSourceTypeRepository _repo;

	public DataSourceTypeRepositoryTests(DatabaseFixture fixture) : base(fixture)
	{
		_repo = new DataSourceTypeRepository(Db, Localizer);
	}

	private static DataSourceType NewType(string name, bool isActive = true, int sortOrder = 0)
	{
		return new DataSourceType
		{
			Name = name,
			DisplayName = $"{name} Display",
			IsActive = isActive,
			SortOrder = sortOrder,
		};
	}
}
