using AzureAISearchRagHybrid.Application.Admin.AiModels.Queries;
using AzureAISearchRagHybrid.Core.Entities;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.AiModels;

public partial class GetAllAiModelsQueryHandlerTests
{
	[Fact]
	public async Task Handle_AdminRequests_ShouldReturnSuccess()
	{
		SetupAdminUser();
		_aiModelsMock.Setup(r => r.GetAllWithTypeAsync(default))
			.ReturnsAsync(new List<AiModel>());

		var result = await _handler.Handle(new GetAllAiModelsQuery(), default);

		result.IsSuccess.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_ModelsExist_ShouldReturnAllIncludingInactive()
	{
		SetupAdminUser();
		var models = new List<AiModel>
		{
			BuildModel(1, "active-model", isActive: true),
			BuildModel(2, "inactive-model", isActive: false)
		};
		_aiModelsMock.Setup(r => r.GetAllWithTypeAsync(default)).ReturnsAsync(models);

		var result = await _handler.Handle(new GetAllAiModelsQuery(), default);

		result.Value.Should().HaveCount(2);
	}

	[Fact]
	public async Task Handle_ModelsExist_ShouldMapToDetailDto()
	{
		SetupAdminUser();
		var models = new List<AiModel> { BuildModel(5, "gpt-4o") };
		_aiModelsMock.Setup(r => r.GetAllWithTypeAsync(default)).ReturnsAsync(models);

		var result = await _handler.Handle(new GetAllAiModelsQuery(), default);

		result.Value[0].Id.Should().Be(5);
		result.Value[0].Name.Should().Be("gpt-4o");
		result.Value[0].TypeName.Should().Be("Chat");
	}

	[Fact]
	public async Task Handle_EmptyRepository_ShouldReturnEmptyList()
	{
		SetupAdminUser();
		_aiModelsMock.Setup(r => r.GetAllWithTypeAsync(default))
			.ReturnsAsync(new List<AiModel>());

		var result = await _handler.Handle(new GetAllAiModelsQuery(), default);

		result.Value.Should().BeEmpty();
	}
}
