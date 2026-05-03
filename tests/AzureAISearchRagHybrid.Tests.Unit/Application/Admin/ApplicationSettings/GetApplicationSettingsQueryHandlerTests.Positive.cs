using AzureAISearchRagHybrid.Application.Admin.ApplicationSettings.Queries;
using AzureAISearchRagHybrid.Core.Entities;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.ApplicationSettings;

public partial class GetApplicationSettingsQueryHandlerTests
{
	[Fact]
	public async Task Handle_AdminRequests_ShouldReturnSuccess()
	{
		SetupAdminUser();
		_settingsMock.Setup(r => r.GetAllAsync(default))
			.ReturnsAsync(Array.Empty<ApplicationSetting>());

		var result = await _handler.Handle(new GetApplicationSettingsQuery(), default);

		result.IsSuccess.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_SettingsExist_ShouldReturnMappedDtos()
	{
		SetupAdminUser();
		_settingsMock.Setup(r => r.GetAllAsync(default))
			.ReturnsAsync(new[]
			{
				BuildSetting(1, "SiteTitle", "My App"),
				BuildSetting(2, "MaxUploadMb", "10")
			});

		var result = await _handler.Handle(new GetApplicationSettingsQuery(), default);

		result.Value.Should().HaveCount(2);
		result.Value.Should().Contain(d => d.Key == "SiteTitle" && d.Value == "My App");
		result.Value.Should().Contain(d => d.Key == "MaxUploadMb");
	}

	[Fact]
	public async Task Handle_NoSettings_ShouldReturnEmptyList()
	{
		SetupAdminUser();
		_settingsMock.Setup(r => r.GetAllAsync(default))
			.ReturnsAsync(Array.Empty<ApplicationSetting>());

		var result = await _handler.Handle(new GetApplicationSettingsQuery(), default);

		result.Value.Should().BeEmpty();
	}

	[Fact]
	public async Task Handle_SettingsExist_ShouldMapAllDtoFields()
	{
		SetupAdminUser();
		var modifiedAt = new DateTime(2025, 5, 10, 9, 0, 0, DateTimeKind.Utc);
		_settingsMock.Setup(r => r.GetAllAsync(default))
			.ReturnsAsync(new[]
			{
				new ApplicationSetting
				{
					Id          = 7,
					Key         = "Log.Language",
					Value       = "pl",
					ValueType   = ApplicationSettingValueType.String.ToString(),
					Description = "Język logów",
					ModifiedAt  = modifiedAt,
					ModifiedBy  = "admin@test.com"
				}
			});

		var result = await _handler.Handle(new GetApplicationSettingsQuery(), default);

		var dto = result.Value.Single();
		dto.Id.Should().Be(7);
		dto.Key.Should().Be("Log.Language");
		dto.Value.Should().Be("pl");
		dto.ValueType.Should().Be(ApplicationSettingValueType.String.ToString());
		dto.Description.Should().Be("Język logów");
		dto.ModifiedAt.Should().Be(modifiedAt);
		dto.ModifiedBy.Should().Be("admin@test.com");
	}
}
