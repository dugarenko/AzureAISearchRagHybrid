using AzureAISearchRagHybrid.Application.Admin.PromptTemplates.Queries;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.PromptTemplates;

public partial class GetPromptTemplatesQueryHandlerTests
{
	[Fact]
	public async Task Handle_OnlyActive_ShouldCallGetActiveAsync()
	{
		SetupAdminUser();
		_templatesMock.Setup(r => r.GetActiveAsync(default))
			.ReturnsAsync(new[] { BuildTemplate(1), BuildTemplate(2) });

		var result = await _handler.Handle(new GetPromptTemplatesQuery(OnlyActive: true), default);

		result.IsSuccess.Should().BeTrue();
		_templatesMock.Verify(r => r.GetActiveAsync(default), Times.Once);
	}

	[Fact]
	public async Task Handle_OnlyActive_ShouldReturnActiveDtos()
	{
		SetupAdminUser();
		_templatesMock.Setup(r => r.GetActiveAsync(default))
			.ReturnsAsync(new[] { BuildTemplate(1, "T1"), BuildTemplate(2, "T2") });

		var result = await _handler.Handle(new GetPromptTemplatesQuery(OnlyActive: true), default);

		result.Value.Should().HaveCount(2);
	}

	[Fact]
	public async Task Handle_AllTemplates_ShouldCallGetAllAsync()
	{
		SetupAdminUser();
		var paged = new PagedResult<PromptTemplate>(
			new[] { BuildTemplate(1), BuildTemplate(2, isActive: false) }, 2, 1, int.MaxValue);
		_templatesMock.Setup(r => r.GetAllAsync(1, int.MaxValue, true, default)).ReturnsAsync(paged);

		var result = await _handler.Handle(new GetPromptTemplatesQuery(OnlyActive: false), default);

		result.IsSuccess.Should().BeTrue();
		_templatesMock.Verify(r => r.GetAllAsync(1, int.MaxValue, true, default), Times.Once);
	}

	[Fact]
	public async Task Handle_AllTemplates_ShouldReturnBothActiveAndInactive()
	{
		SetupAdminUser();
		var paged = new PagedResult<PromptTemplate>(
			new[] { BuildTemplate(1), BuildTemplate(2, isActive: false) }, 2, 1, int.MaxValue);
		_templatesMock.Setup(r => r.GetAllAsync(1, int.MaxValue, true, default)).ReturnsAsync(paged);

		var result = await _handler.Handle(new GetPromptTemplatesQuery(OnlyActive: false), default);

		result.Value.Should().HaveCount(2);
	}
}
