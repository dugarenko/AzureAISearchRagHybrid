using AzureAISearchRagHybrid.Application.Admin.RagSettings.Queries;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.RagSettings;

public partial class GetRagSettingByIdQueryHandlerTests
{
	[Fact]
	public async Task Handle_AdminRequestsExistingSetting_ShouldReturnSuccess()
	{
		SetupAdminUser();
		_ragSettingsMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(BuildRagSetting());

		var result = await _handler.Handle(new GetRagSettingByIdQuery(1), default);

		result.IsSuccess.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_ExistingSetting_ShouldReturnCorrectDto()
	{
		SetupAdminUser();
		_ragSettingsMock.Setup(r => r.GetByIdAsync(7, default)).ReturnsAsync(BuildRagSetting(7, "Specific RAG"));

		var result = await _handler.Handle(new GetRagSettingByIdQuery(7), default);

		result.Value.Id.Should().Be(7);
		result.Value.Name.Should().Be("Specific RAG");
	}
}
