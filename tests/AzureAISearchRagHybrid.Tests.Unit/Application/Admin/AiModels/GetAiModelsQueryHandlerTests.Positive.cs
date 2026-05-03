using AzureAISearchRagHybrid.Application.Admin.AiModels.Queries;
using AzureAISearchRagHybrid.Core.Entities;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.AiModels;

public partial class GetAiModelsQueryHandlerTests
{
	[Fact]
	public async Task Handle_AdminRequests_ShouldReturnSuccess()
	{
		SetupAdminUser();
		_aiModelsMock.Setup(r => r.GetAllActiveWithTypeAsync(default))
			.ReturnsAsync(new List<AiModel>());

		var result = await _handler.Handle(new GetAiModelsQuery(), default);

		result.IsSuccess.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_ModelsGroupedByType_ShouldGroupCorrectly()
	{
		SetupAdminUser();
		var chatType = BuildType(1, "Chat");
		var embeddingType = BuildType(2, "Embedding");
		var models = new List<AiModel>
		{
			BuildModel(1, "gpt-4o", chatType),
			BuildModel(2, "gpt-4o-mini", chatType),
			BuildModel(3, "text-embedding-3-large", embeddingType)
		};
		_aiModelsMock.Setup(r => r.GetAllActiveWithTypeAsync(default)).ReturnsAsync(models);

		var result = await _handler.Handle(new GetAiModelsQuery(), default);

		result.Value.Types.Should().HaveCount(2);
		result.Value.Types.First(t => t.Id == 1).Models.Should().HaveCount(2);
		result.Value.Types.First(t => t.Id == 2).Models.Should().HaveCount(1);
	}

	[Fact]
	public async Task Handle_EmptyRepository_ShouldReturnEmptyDto()
	{
		SetupAdminUser();
		_aiModelsMock.Setup(r => r.GetAllActiveWithTypeAsync(default))
			.ReturnsAsync(new List<AiModel>());

		var result = await _handler.Handle(new GetAiModelsQuery(), default);

		result.Value.Types.Should().BeEmpty();
	}

	[Fact]
	public async Task Handle_TypesOrderedById()
	{
		SetupAdminUser();
		var typeB = BuildType(2, "B");
		var typeA = BuildType(1, "A");
		var models = new List<AiModel>
		{
			BuildModel(1, "model-b", typeB),
			BuildModel(2, "model-a", typeA)
		};
		_aiModelsMock.Setup(r => r.GetAllActiveWithTypeAsync(default)).ReturnsAsync(models);

		var result = await _handler.Handle(new GetAiModelsQuery(), default);

		result.Value.Types[0].Id.Should().Be(1);
		result.Value.Types[1].Id.Should().Be(2);
	}
}
