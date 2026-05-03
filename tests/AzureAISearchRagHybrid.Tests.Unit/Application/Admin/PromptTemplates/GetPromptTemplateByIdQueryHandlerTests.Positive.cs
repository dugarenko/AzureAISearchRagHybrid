using AzureAISearchRagHybrid.Application.Admin.PromptTemplates.Queries;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.PromptTemplates;

public partial class GetPromptTemplateByIdQueryHandlerTests
{
	[Fact]
	public async Task Handle_ExistingTemplate_ShouldReturnSuccess()
	{
		SetupAdminUser();
		_templatesMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(BuildTemplate(1));

		var result = await _handler.Handle(new GetPromptTemplateByIdQuery(1), default);

		result.IsSuccess.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_ExistingTemplate_ShouldReturnCorrectDto()
	{
		SetupAdminUser();
		_templatesMock.Setup(r => r.GetByIdAsync(5, default)).ReturnsAsync(BuildTemplate(5, "My Template"));

		var result = await _handler.Handle(new GetPromptTemplateByIdQuery(5), default);

		result.Value.Id.Should().Be(5);
		result.Value.Name.Should().Be("My Template");
	}
}
