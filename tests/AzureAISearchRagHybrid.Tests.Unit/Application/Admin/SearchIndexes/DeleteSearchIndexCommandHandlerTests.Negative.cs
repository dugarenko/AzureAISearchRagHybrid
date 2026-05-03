using AzureAISearchRagHybrid.Application.Admin.SearchIndexes.Commands;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.SearchIndexes;

public partial class DeleteSearchIndexCommandHandlerTests
{
	[Fact]
	public async Task Handle_NotAdmin_ShouldReturnForbidden()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(false);
		_currentUserMock.Setup(u => u.IsInRole("Admin")).Returns(false);

		var result = await _handler.Handle(new DeleteSearchIndexCommand(1), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Unauthorized);
	}

	[Fact]
	public async Task Handle_IndexNotFound_ShouldReturnNotFound()
	{
		SetupAdminUser();
		_searchIndexesMock.Setup(r => r.GetByIdAsync(99, default)).ReturnsAsync((SearchIndex?)null);

		var result = await _handler.Handle(new DeleteSearchIndexCommand(99), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.NotFound);
	}

	[Fact]
	public async Task Handle_IndexUsedByRagSettings_ShouldReturnValidationError()
	{
		SetupAdminUser();
		_searchIndexesMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(BuildSearchIndex());
		_searchIndexesMock.Setup(r => r.IsUsedByRagSettingsAsync(1, default)).ReturnsAsync(true);

		var result = await _handler.Handle(new DeleteSearchIndexCommand(1), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Validation);
	}

	[Fact]
	public async Task Handle_SearchServiceDeleteFailure_ShouldReturnFailure()
	{
		SetupAdminUser();
		_searchIndexesMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(BuildSearchIndex());
		_searchIndexesMock.Setup(r => r.IsUsedByRagSettingsAsync(1, default)).ReturnsAsync(false);
		_searchServiceMock.Setup(s => s.DeleteIndexAsync(It.IsAny<string>(), default))
			.ReturnsAsync(Result.Failure(Error.ExternalServiceError("AzureSearch", "delete failed")));

		var result = await _handler.Handle(new DeleteSearchIndexCommand(1), default);

		result.IsFailure.Should().BeTrue();
		_searchIndexesMock.Verify(r => r.DeleteAsync(It.IsAny<int>(), default), Times.Never);
	}

	[Fact]
	public async Task Handle_IndexUsedByRagSettings_ShouldNotCallSearchServiceDelete()
	{
		SetupAdminUser();
		_searchIndexesMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(BuildSearchIndex());
		_searchIndexesMock.Setup(r => r.IsUsedByRagSettingsAsync(1, default)).ReturnsAsync(true);

		await _handler.Handle(new DeleteSearchIndexCommand(1), default);

		_searchServiceMock.Verify(s => s.DeleteIndexAsync(It.IsAny<string>(), default), Times.Never);
	}
}
