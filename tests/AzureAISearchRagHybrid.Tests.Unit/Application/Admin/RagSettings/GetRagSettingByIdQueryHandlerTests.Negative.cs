using AzureAISearchRagHybrid.Application.Admin.RagSettings.Queries;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.RagSettings;

public partial class GetRagSettingByIdQueryHandlerTests
{
	[Fact]
	public async Task Handle_NotAdmin_ShouldReturnForbidden()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(false);
		_currentUserMock.Setup(u => u.IsInRole("Admin")).Returns(false);

		var result = await _handler.Handle(new GetRagSettingByIdQuery(1), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Unauthorized);
	}

	[Fact]
	public async Task Handle_SettingNotFound_ShouldReturnNotFound()
	{
		SetupAdminUser();
		_ragSettingsMock.Setup(r => r.GetByIdAsync(99, default)).ReturnsAsync((RagSetting?)null);

		var result = await _handler.Handle(new GetRagSettingByIdQuery(99), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.NotFound);
	}
}
