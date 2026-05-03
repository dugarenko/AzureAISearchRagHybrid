using AzureAISearchRagHybrid.Tests.Integration.Common;
using FluentAssertions;

namespace AzureAISearchRagHybrid.Tests.Integration.Repositories;

public sealed partial class ApplicationSettingRepositoryTests : RepositoryTestBase
{
	[Fact]
	public async Task GetAllAsync_MultipleSettings_ReturnsAllOrderedByKey()
	{
		Db.ApplicationSettings.AddRange(
			NewSetting("zzz.setting"),
			NewSetting("aaa.setting"),
			NewSetting("mmm.setting"));
		await Db.SaveChangesAsync();

		var result = await _repo.GetAllAsync();

		var inserted = result.Where(s => s.Key is "aaa.setting" or "mmm.setting" or "zzz.setting").ToList();
		inserted.Select(s => s.Key).Should().BeInAscendingOrder();
		inserted[0].Key.Should().Be("aaa.setting");
	}

	[Fact]
	public async Task GetAllAsync_ReturnsAllColumns()
	{
		var modifiedAt = new DateTime(2025, 6, 1, 12, 0, 0, DateTimeKind.Utc);
		Db.ApplicationSettings.Add(NewSetting(
			key: "columns.test",
			value: "testValue",
			valueType: "Integer",
			description: "Test description",
			modifiedAt: modifiedAt,
			modifiedBy: "setup@test.com"));
		await Db.SaveChangesAsync();

		var result = await _repo.GetAllAsync();

		var s = result.Single(x => x.Key == "columns.test");
		s.Id.Should().BeGreaterThan(0);
		s.Key.Should().Be("columns.test");
		s.Value.Should().Be("testValue");
		s.ValueType.Should().Be("Integer");
		s.Description.Should().Be("Test description");
		s.ModifiedAt.Should().Be(modifiedAt);
		s.ModifiedBy.Should().Be("setup@test.com");
	}

	[Fact]
	public async Task GetByKeyAsync_ExistingKey_ReturnsSetting()
	{
		Db.ApplicationSettings.Add(NewSetting("Feature.Enabled", "true", "Boolean"));
		await Db.SaveChangesAsync();

		var result = await _repo.GetByKeyAsync("Feature.Enabled");

		result.Should().NotBeNull();
		result!.Value.Should().Be("true");
		result.ValueType.Should().Be("Boolean");
	}

	[Fact]
	public async Task GetByIdAsync_ExistingId_ReturnsSettingWithAllColumns()
	{
		var modifiedAt = new DateTime(2025, 3, 15, 8, 30, 0, DateTimeKind.Utc);
		var setting = NewSetting(
			key: "db.timeout",
			value: "30",
			valueType: "Integer",
			description: "Timeout in seconds",
			modifiedAt: modifiedAt,
			modifiedBy: "admin@test.com");
		Db.ApplicationSettings.Add(setting);
		await Db.SaveChangesAsync();

		var result = await _repo.GetByIdAsync(setting.Id);

		result.Should().NotBeNull();
		result!.Id.Should().Be(setting.Id);
		result.Key.Should().Be("db.timeout");
		result.Value.Should().Be("30");
		result.ValueType.Should().Be("Integer");
		result.Description.Should().Be("Timeout in seconds");
		result.ModifiedAt.Should().Be(modifiedAt);
		result.ModifiedBy.Should().Be("admin@test.com");
	}

	[Fact]
	public async Task UpdateAsync_ChangesValue_IsPersisted()
	{
		var setting = NewSetting("max.retries", "3");
		Db.ApplicationSettings.Add(setting);
		await Db.SaveChangesAsync();

		setting.Value = "5";
		await _repo.UpdateAsync(setting);
		await _repo.SaveChangesAsync();

		var updated = await _repo.GetByIdAsync(setting.Id);
		updated!.Value.Should().Be("5");
	}

	[Fact]
	public async Task UpdateAsync_ChangesValueType_IsPersisted()
	{
		var setting = NewSetting("type.change", "hello", "String");
		Db.ApplicationSettings.Add(setting);
		await Db.SaveChangesAsync();

		setting.ValueType = "Boolean";
		await _repo.UpdateAsync(setting);
		await _repo.SaveChangesAsync();

		var updated = await _repo.GetByIdAsync(setting.Id);
		updated!.ValueType.Should().Be("Boolean");
	}

	[Fact]
	public async Task UpdateAsync_ChangesDescription_IsPersisted()
	{
		var setting = NewSetting("desc.change", "v", description: "Old desc");
		Db.ApplicationSettings.Add(setting);
		await Db.SaveChangesAsync();

		setting.Description = "New desc";
		await _repo.UpdateAsync(setting);
		await _repo.SaveChangesAsync();

		var updated = await _repo.GetByIdAsync(setting.Id);
		updated!.Description.Should().Be("New desc");
	}

	[Fact]
	public async Task UpdateAsync_SetsModifiedAtAndModifiedBy_IsPersisted()
	{
		var setting = NewSetting("audit.field", "v");
		Db.ApplicationSettings.Add(setting);
		await Db.SaveChangesAsync();

		var before = DateTime.UtcNow;
		setting.ModifiedAt = DateTime.UtcNow;
		setting.ModifiedBy = "editor@test.com";
		await _repo.UpdateAsync(setting);
		await _repo.SaveChangesAsync();

		var updated = await _repo.GetByIdAsync(setting.Id);
		updated!.ModifiedAt.Should().NotBeNull();
		updated.ModifiedAt.Should().BeOnOrAfter(before);
		updated.ModifiedBy.Should().Be("editor@test.com");
	}
}
