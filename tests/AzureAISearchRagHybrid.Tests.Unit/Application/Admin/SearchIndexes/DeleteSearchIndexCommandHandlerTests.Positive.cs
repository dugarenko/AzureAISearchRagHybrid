using AzureAISearchRagHybrid.Application.Admin.SearchIndexes.Commands;
using AzureAISearchRagHybrid.Core.Common;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.SearchIndexes;

public partial class DeleteSearchIndexCommandHandlerTests
{
	[Fact]
	public async Task Handle_AdminDeletesUnusedIndex_ShouldReturnSuccess()
	{
		SetupAdminUser();
		_searchIndexesMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(BuildSearchIndex());
		_searchIndexesMock.Setup(r => r.IsUsedByRagSettingsAsync(1, default)).ReturnsAsync(false);
		_searchServiceMock.Setup(s => s.DeleteIndexAsync("my-index", default))
			.ReturnsAsync(Result.Success());
		_searchIndexesMock.Setup(r => r.DeleteAsync(1, default)).Returns(Task.CompletedTask);
		_searchIndexesMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		var result = await _handler.Handle(new DeleteSearchIndexCommand(1), default);

		result.IsSuccess.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_AdminDeletesIndex_ShouldCallDeleteOnSearchService()
	{
		SetupAdminUser();
		_searchIndexesMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(BuildSearchIndex(name: "target-index"));
		_searchIndexesMock.Setup(r => r.IsUsedByRagSettingsAsync(1, default)).ReturnsAsync(false);
		_searchServiceMock.Setup(s => s.DeleteIndexAsync("target-index", default))
			.ReturnsAsync(Result.Success());
		_searchIndexesMock.Setup(r => r.DeleteAsync(1, default)).Returns(Task.CompletedTask);
		_searchIndexesMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		await _handler.Handle(new DeleteSearchIndexCommand(1), default);

		_searchServiceMock.Verify(s => s.DeleteIndexAsync("target-index", default), Times.Once);
	}

	[Fact]
	public async Task Handle_AdminDeletesIndex_ShouldCallDeleteAndSaveOnRepository()
	{
		SetupAdminUser();
		_searchIndexesMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(BuildSearchIndex());
		_searchIndexesMock.Setup(r => r.IsUsedByRagSettingsAsync(1, default)).ReturnsAsync(false);
		_searchServiceMock.Setup(s => s.DeleteIndexAsync(It.IsAny<string>(), default))
			.ReturnsAsync(Result.Success());
		_searchIndexesMock.Setup(r => r.DeleteAsync(1, default)).Returns(Task.CompletedTask);
		_searchIndexesMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		await _handler.Handle(new DeleteSearchIndexCommand(1), default);

		_searchIndexesMock.Verify(r => r.DeleteAsync(1, default), Times.Once);
		_searchIndexesMock.Verify(r => r.SaveChangesAsync(default), Times.Once);
	}
}
