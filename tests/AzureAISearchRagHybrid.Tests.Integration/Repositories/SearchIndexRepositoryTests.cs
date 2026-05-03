using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Infrastructure.Repositories;
using AzureAISearchRagHybrid.Tests.Integration.Common;

namespace AzureAISearchRagHybrid.Tests.Integration.Repositories;

[Collection(nameof(DatabaseCollection))]
public sealed partial class SearchIndexRepositoryTests : RepositoryTestBase
{
	private readonly SearchIndexRepository _repo;

	public SearchIndexRepositoryTests(DatabaseFixture fixture) : base(fixture)
	{
		_repo = new SearchIndexRepository(Db, Localizer);
	}

	private static SearchIndex NewIndex(string name, bool isActive = true, int sortOrder = 0)
	{
		return new SearchIndex
		{
			Name = name,
			IsActive = isActive,
			SortOrder = sortOrder,
			IndexSchema = "{}",
			CreatedAt = DateTime.UtcNow,
			CreatedBy = "test",
		};
	}
}
