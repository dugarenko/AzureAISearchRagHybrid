using AzureAISearchRagHybrid.Core.Common;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.SearchIndexes;

public partial class UpdateSearchIndexCommandHandlerTests
{
	[Fact]
	public async Task Handle_AdminUpdatesSearchIndex_ShouldReturnSuccess()
	{
		SetupAdminUser();
		var index = BuildSearchIndex();
		_searchIndexesMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(index);
		_searchIndexesMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);
		_searchServiceMock.Setup(s => s.CreateIndexAsync(It.IsAny<string>(), default))
			.ReturnsAsync(Result.Success());

		var result = await _handler.Handle(BuildCommand(), default);

		result.IsSuccess.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_SameName_ShouldSkipDuplicateCheck()
	{
		SetupAdminUser();
		var index = BuildSearchIndex(name: "my-index");
		_searchIndexesMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(index);
		_searchIndexesMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);
		_searchServiceMock.Setup(s => s.CreateIndexAsync(It.IsAny<string>(), default))
			.ReturnsAsync(Result.Success());

		await _handler.Handle(BuildCommand(name: "my-index"), default);

		_searchIndexesMock.Verify(r => r.NameExistsAsync(It.IsAny<string>(), It.IsAny<int>(), default), Times.Never);
	}

	[Fact]
	public async Task Handle_ChangedName_ShouldTrimAndUpdate()
	{
		SetupAdminUser();
		var index = BuildSearchIndex(name: "old-index");
		_searchIndexesMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(index);
		_searchIndexesMock.Setup(r => r.NameExistsAsync(It.IsAny<string>(), 1, default)).ReturnsAsync(false);
		_searchIndexesMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);
		_searchServiceMock.Setup(s => s.CreateIndexAsync(It.IsAny<string>(), default))
			.ReturnsAsync(Result.Success());

		await _handler.Handle(BuildCommand(name: "  new-index  "), default);

		index.Name.Should().Be("new-index");
	}

	[Fact]
	public async Task Handle_Update_ShouldSetModifiedByFromEmail()
	{
		SetupAdminUser("editor@test.com");
		var index = BuildSearchIndex();
		_searchIndexesMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(index);
		_searchIndexesMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);
		_searchServiceMock.Setup(s => s.CreateIndexAsync(It.IsAny<string>(), default))
			.ReturnsAsync(Result.Success());

		await _handler.Handle(BuildCommand(), default);

		index.ModifiedBy.Should().Be("editor@test.com");
	}

	[Fact]
	public async Task Handle_Update_ShouldCallCreateIndexOnSearchService()
	{
		SetupAdminUser();
		var index = BuildSearchIndex();
		index.IndexSchema = "{\"new\":true}";
		_searchIndexesMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(index);
		_searchIndexesMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);
		_searchServiceMock.Setup(s => s.CreateIndexAsync(It.IsAny<string>(), default))
			.ReturnsAsync(Result.Success());

		await _handler.Handle(BuildCommand(schema: "{\"new\":true}"), default);

		_searchServiceMock.Verify(s => s.CreateIndexAsync(It.IsAny<string>(), default), Times.Once);
	}
}
