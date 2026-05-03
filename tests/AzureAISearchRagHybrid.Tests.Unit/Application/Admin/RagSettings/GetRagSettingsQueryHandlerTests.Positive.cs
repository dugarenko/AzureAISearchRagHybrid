using AzureAISearchRagHybrid.Application.Admin.RagSettings.Queries;
using AzureAISearchRagHybrid.Core.Entities;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.RagSettings;

public partial class GetRagSettingsQueryHandlerTests
{
	[Fact]
	public async Task Handle_AdminRequests_ShouldReturnSuccess()
	{
		SetupAdminUser();
		_ragSettingsMock.Setup(r => r.GetAllActiveAsync(default)).ReturnsAsync(new List<RagSetting>());

		var result = await _handler.Handle(new GetRagSettingsQuery(), default);

		result.IsSuccess.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_SettingsExist_ShouldReturnAllActive()
	{
		SetupAdminUser();
		var settings = new List<RagSetting>
		{
			BuildRagSetting(1, "RAG A"),
			BuildRagSetting(2, "RAG B", isDefault: true)
		};
		_ragSettingsMock.Setup(r => r.GetAllActiveAsync(default)).ReturnsAsync(settings);

		var result = await _handler.Handle(new GetRagSettingsQuery(), default);

		result.Value.Should().HaveCount(2);
	}

	[Fact]
	public async Task Handle_SettingsExist_ShouldMapToDto()
	{
		SetupAdminUser();
		var settings = new List<RagSetting> { BuildRagSetting(3, "My RAG", isDefault: true) };
		_ragSettingsMock.Setup(r => r.GetAllActiveAsync(default)).ReturnsAsync(settings);

		var result = await _handler.Handle(new GetRagSettingsQuery(), default);

		result.Value[0].Id.Should().Be(3);
		result.Value[0].Name.Should().Be("My RAG");
		result.Value[0].IsDefault.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_EmptyRepository_ShouldReturnEmptyList()
	{
		SetupAdminUser();
		_ragSettingsMock.Setup(r => r.GetAllActiveAsync(default)).ReturnsAsync(new List<RagSetting>());

		var result = await _handler.Handle(new GetRagSettingsQuery(), default);

		result.Value.Should().BeEmpty();
	}
}
