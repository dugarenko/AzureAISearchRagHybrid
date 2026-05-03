using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Infrastructure.Repositories;
using AzureAISearchRagHybrid.Tests.Integration.Common;

namespace AzureAISearchRagHybrid.Tests.Integration.Repositories;

[Collection(nameof(DatabaseCollection))]
public sealed partial class ApplicationSettingRepositoryTests : RepositoryTestBase
{
	private readonly ApplicationSettingRepository _repo;

	public ApplicationSettingRepositoryTests(DatabaseFixture fixture) : base(fixture)
	{
		_repo = new ApplicationSettingRepository(Db, Localizer);
	}

	/// <summary>
	/// Tworzy ustawienie ze wszystkimi kolumnami tabeli ApplicationSettings.
	/// Kolumny: Id (auto), ModifiedAt, ModifiedBy, Key, Value, ValueType, Description.
	/// </summary>
	private static ApplicationSetting NewSetting(
		string key,
		string value = "v",
		string valueType = "String",
		string? description = null,
		DateTime? modifiedAt = null,
		string? modifiedBy = null)
	{
		return new ApplicationSetting
		{
			Key = key,
			Value = value,
			ValueType = valueType,
			Description = description,
			ModifiedAt = modifiedAt,
			ModifiedBy = modifiedBy
		};
	}
}
