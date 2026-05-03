using AzureAISearchRagHybrid.Infrastructure;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.SqlServer.Dac;
using System.Reflection;
using Testcontainers.MsSql;

namespace AzureAISearchRagHybrid.Tests.Integration.Common;

public sealed class DatabaseFixture : IAsyncLifetime
{
	private const string TestDatabaseName = "IntegrationTests";

	private readonly MsSqlContainer _container = new MsSqlBuilder()
		.WithImage("mcr.microsoft.com/mssql/server:2025-latest")
		.Build();

	public async Task InitializeAsync()
	{
		await _container.StartAsync();
		PrepareScripts();
		await Task.Run(DeployDacpac);
		await SeedDataAsync();
	}

	public async Task DisposeAsync()
		=> await _container.DisposeAsync();

	public AppDbContext CreateDbContext()
	{
		var options = new DbContextOptionsBuilder<AppDbContext>()
			.UseSqlServer(BuildConnectionString(TestDatabaseName))
			.Options;
		return new AppDbContext(options);
	}

	// -------------------------------------------------------------------------

	/// <summary>
	/// Kopiuje najnowszy DACPAC i skrypt danych z projektu bazodanowego
	/// do tymczasowego katalogu Scripts w AppContext.BaseDirectory.
	/// </summary>
	private static void PrepareScripts()
	{
		var versionsDir = GetVersionsDir();
		var scriptsDir = Path.Combine(AppContext.BaseDirectory, "Scripts");
		Directory.CreateDirectory(scriptsDir);

		// Szukamy najnowszego DACPAC i skryptu danych we WSZYSTKICH katalogach wersji,
		// ponieważ nowsze wersje mogą zawierać tylko skrypty migracji bez pełnego snapshotu.
		CopyNewest(
			Directory.GetFiles(versionsDir, "*.dacpac", SearchOption.AllDirectories)
					 .Where(f => !Path.GetFileNameWithoutExtension(f).Contains("_Data_", StringComparison.OrdinalIgnoreCase))
					 .OrderByDescending(File.GetLastWriteTimeUtc)
					 .First(),
			Path.Combine(scriptsDir, "AzureAISearchRagHybrid.dacpac"));

		CopyNewest(
			Directory.GetFiles(versionsDir, "*_Data_*.sql", SearchOption.AllDirectories)
					 .OrderByDescending(File.GetLastWriteTimeUtc)
					 .First(),
			Path.Combine(scriptsDir, "AzureAISearchRagHybrid_Data.sql"));
	}

	private static void CopyNewest(string source, string destination)
	{
		File.Copy(source, destination, overwrite: true);
	}

	private void DeployDacpac()
	{
		var dacpacPath = Path.Combine(AppContext.BaseDirectory, "Scripts", "AzureAISearchRagHybrid.dacpac");
		if (!File.Exists(dacpacPath))
		{
			throw new FileNotFoundException($"Brak pliku DACPAC: {dacpacPath}.");
		}

		using var dacpac = DacPackage.Load(dacpacPath);
		var services = new DacServices(BuildConnectionString("master"));
		services.Deploy(dacpac, targetDatabaseName: TestDatabaseName,
			upgradeExisting: true,
			options: new DacDeployOptions
			{
				BlockOnPossibleDataLoss = false,
				CreateNewDatabase = true,
			});
	}

	private async Task SeedDataAsync()
	{
		var sqlPath = Path.Combine(AppContext.BaseDirectory, "Scripts", "AzureAISearchRagHybrid_Data.sql");
		if (!File.Exists(sqlPath))
		{
			throw new FileNotFoundException($"Brak skryptu danych: {sqlPath}.");
		}

		var rawSql = await File.ReadAllTextAsync(sqlPath);
		var start = rawSql.IndexOf("BEGIN TRANSACTION", StringComparison.OrdinalIgnoreCase);
		if (start < 0)
		{
			throw new InvalidOperationException($"Nie znaleziono BEGIN TRANSACTION w skrypcie: {sqlPath}");
		}

		var sql = rawSql[start..];
		await using var conn = new SqlConnection(BuildConnectionString(TestDatabaseName));
		await conn.OpenAsync();
		await using var cmd = conn.CreateCommand();
		cmd.CommandText = sql;
		cmd.CommandTimeout = 120;
		await cmd.ExecuteNonQueryAsync();
	}

	// -------------------------------------------------------------------------

	private static string GetVersionsDir()
	{
		var attr = typeof(DatabaseFixture).Assembly
			.GetCustomAttributes<AssemblyMetadataAttribute>()
			.FirstOrDefault(a => a.Key == "DbScriptsVersionsPath")
			?? throw new InvalidOperationException(
				"Brak AssemblyMetadata 'DbScriptsVersionsPath' w assembly projektu testowego.");

		var path = Path.GetFullPath(attr.Value!);
		if (!Directory.Exists(path))
		{
			throw new DirectoryNotFoundException(
				$"Katalog Scripts/Versions projektu bazodanowego nie istnieje: {path}");
		}
		return path;
	}

	private string BuildConnectionString(string database)
	{
		var csb = new SqlConnectionStringBuilder(_container.GetConnectionString())
		{
			InitialCatalog = database,
		};
		return csb.ConnectionString;
	}
}
