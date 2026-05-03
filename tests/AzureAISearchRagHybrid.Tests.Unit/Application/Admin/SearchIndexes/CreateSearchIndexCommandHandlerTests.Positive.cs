using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.SearchIndexes;

public partial class CreateSearchIndexCommandHandlerTests
{
	[Fact]
	public async Task Handle_AdminCreatesSearchIndex_ShouldReturnSuccess()
	{
		SetupAdminUser();
		_searchIndexesMock.Setup(r => r.NameExistsAsync("my-index", default)).ReturnsAsync(false);
		_searchIndexesMock
			.Setup(r => r.AddAsync(It.IsAny<SearchIndex>(), default))
			.ReturnsAsync((SearchIndex si, CancellationToken _) => { si.Id = 1; return si; });
		_searchIndexesMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);
		_searchServiceMock.Setup(s => s.CreateIndexAsync(It.IsAny<string>(), default))
			.ReturnsAsync(Result.Success());

		var result = await _handler.Handle(BuildCommand(), default);

		result.IsSuccess.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_AdminCreates_ShouldTrimName()
	{
		SetupAdminUser();
		SearchIndex? captured = null;
		_searchIndexesMock.Setup(r => r.NameExistsAsync(It.IsAny<string>(), default)).ReturnsAsync(false);
		_searchIndexesMock
			.Setup(r => r.AddAsync(It.IsAny<SearchIndex>(), default))
			.Callback<SearchIndex, CancellationToken>((si, _) => { captured = si; si.Id = 1; })
			.ReturnsAsync((SearchIndex si, CancellationToken _) => si);
		_searchIndexesMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);
		_searchServiceMock.Setup(s => s.CreateIndexAsync(It.IsAny<string>(), default))
			.ReturnsAsync(Result.Success());

		await _handler.Handle(BuildCommand("  my-index  "), default);

		captured!.Name.Should().Be("my-index");
	}

	[Fact]
	public async Task Handle_AdminCreates_ShouldCallCreateIndexOnSearchService()
	{
		SetupAdminUser();
		_searchIndexesMock.Setup(r => r.NameExistsAsync(It.IsAny<string>(), default)).ReturnsAsync(false);
		_searchIndexesMock
			.Setup(r => r.AddAsync(It.IsAny<SearchIndex>(), default))
			.ReturnsAsync((SearchIndex si, CancellationToken _) => { si.Id = 1; return si; });
		_searchIndexesMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);
		_searchServiceMock.Setup(s => s.CreateIndexAsync("{}", default))
			.ReturnsAsync(Result.Success());

		await _handler.Handle(BuildCommand(schema: "{}"), default);

		_searchServiceMock.Verify(s => s.CreateIndexAsync("{}", default), Times.Once);
	}

	[Fact]
	public async Task Handle_NullEmail_ShouldUseSystemAsCreatedBy()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(true);
		_currentUserMock.Setup(u => u.IsInRole("Admin")).Returns(true);
		_currentUserMock.Setup(u => u.Email).Returns((string?)null);
		SearchIndex? captured = null;
		_searchIndexesMock.Setup(r => r.NameExistsAsync(It.IsAny<string>(), default)).ReturnsAsync(false);
		_searchIndexesMock
			.Setup(r => r.AddAsync(It.IsAny<SearchIndex>(), default))
			.Callback<SearchIndex, CancellationToken>((si, _) => { captured = si; si.Id = 1; })
			.ReturnsAsync((SearchIndex si, CancellationToken _) => si);
		_searchIndexesMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);
		_searchServiceMock.Setup(s => s.CreateIndexAsync(It.IsAny<string>(), default)).ReturnsAsync(Result.Success());

		await _handler.Handle(BuildCommand(), default);

		captured!.CreatedBy.Should().Be("system");
	}

	[Fact]
	public async Task Handle_AdminCreates_ShouldSetCreatedAtAndCreatedBy()
	{
		SetupAdminUser("idx-creator@test.com");
		SearchIndex? captured = null;
		_searchIndexesMock.Setup(r => r.NameExistsAsync(It.IsAny<string>(), default)).ReturnsAsync(false);
		_searchIndexesMock
			.Setup(r => r.AddAsync(It.IsAny<SearchIndex>(), default))
			.Callback<SearchIndex, CancellationToken>((si, _) => { captured = si; si.Id = 1; })
			.ReturnsAsync((SearchIndex si, CancellationToken _) => si);
		_searchIndexesMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);
		_searchServiceMock.Setup(s => s.CreateIndexAsync(It.IsAny<string>(), default)).ReturnsAsync(Result.Success());

		var before = DateTime.UtcNow;
		await _handler.Handle(BuildCommand(), default);
		var after = DateTime.UtcNow;

		captured!.CreatedAt.Should().BeOnOrAfter(before).And.BeOnOrBefore(after);
		captured.CreatedBy.Should().Be("idx-creator@test.com");
	}
}
