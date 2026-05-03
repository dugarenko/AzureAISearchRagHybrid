using AzureAISearchRagHybrid.Infrastructure;
using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Localization;

namespace AzureAISearchRagHybrid.Tests.Integration.Common;

/// <summary>
/// Base class for repository integration tests.
/// Each test runs inside a DB transaction that is rolled back on disposal,
/// ensuring full isolation without needing to recreate the schema per test.
/// </summary>
public abstract class RepositoryTestBase : IAsyncLifetime
{
	protected readonly AppDbContext Db;
	protected readonly IStringLocalizer<ErrorMessages> Localizer = TestLocalizer.Instance;

	private IDbContextTransaction _tx = null!;

	protected RepositoryTestBase(DatabaseFixture fixture)
	{
		Db = fixture.CreateDbContext();
	}

	public async Task InitializeAsync()
		=> _tx = await Db.Database.BeginTransactionAsync();

	public async Task DisposeAsync()
	{
		await _tx.RollbackAsync();
		await Db.DisposeAsync();
	}
}
