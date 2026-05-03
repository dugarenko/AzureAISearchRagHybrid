using AzureAISearchRagHybrid.Application.Admin.PromptTemplates.Queries;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.PromptTemplates;

public partial class GetPromptTemplateByIdQueryHandlerTests
{
	[Fact]
	public async Task Handle_NotAdmin_ShouldReturnForbidden()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(false);
		_currentUserMock.Setup(u => u.IsInRole("Admin")).Returns(false);

		var result = await _handler.Handle(new GetPromptTemplateByIdQuery(1), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Unauthorized);
	}

	[Fact]
	public async Task Handle_TemplateNotFound_ShouldReturnNotFound()
	{
		SetupAdminUser();
		_templatesMock.Setup(r => r.GetByIdAsync(99, default)).ReturnsAsync((PromptTemplate?)null);

		var result = await _handler.Handle(new GetPromptTemplateByIdQuery(99), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.NotFound);
	}
}
