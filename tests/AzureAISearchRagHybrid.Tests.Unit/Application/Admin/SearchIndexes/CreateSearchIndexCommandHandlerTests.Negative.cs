using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.SearchIndexes;

public partial class CreateSearchIndexCommandHandlerTests
{
	[Fact]
	public async Task Handle_NotAdmin_ShouldReturnForbidden()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(false);
		_currentUserMock.Setup(u => u.IsInRole("Admin")).Returns(false);

		var result = await _handler.Handle(BuildCommand(), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Unauthorized);
	}

	[Fact]
	public async Task Handle_AuthenticatedButNotAdmin_ShouldReturnForbidden()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(true);
		_currentUserMock.Setup(u => u.IsInRole("Admin")).Returns(false);

		var result = await _handler.Handle(BuildCommand(), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Unauthorized);
	}

	[Fact]
	public async Task Handle_NameAlreadyExists_ShouldReturnConflict()
	{
		SetupAdminUser();
		_searchIndexesMock.Setup(r => r.NameExistsAsync("my-index", default)).ReturnsAsync(true);

		var result = await _handler.Handle(BuildCommand(), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Conflict);
	}

	[Fact]
	public async Task Handle_SearchServiceFailure_ShouldReturnFailure()
	{
		SetupAdminUser();
		_searchIndexesMock.Setup(r => r.NameExistsAsync(It.IsAny<string>(), default)).ReturnsAsync(false);
		_searchIndexesMock
			.Setup(r => r.AddAsync(It.IsAny<SearchIndex>(), default))
			.ReturnsAsync((SearchIndex si, CancellationToken _) => { si.Id = 1; return si; });
		_searchIndexesMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);
		_searchServiceMock.Setup(s => s.CreateIndexAsync(It.IsAny<string>(), default))
			.ReturnsAsync(Result.Failure(Error.ExternalServiceError("AzureSearch", "unavailable")));

		var result = await _handler.Handle(BuildCommand(), default);

		result.IsFailure.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_NameAlreadyExists_ShouldNotCallSearchService()
	{
		SetupAdminUser();
		_searchIndexesMock.Setup(r => r.NameExistsAsync(It.IsAny<string>(), default)).ReturnsAsync(true);

		await _handler.Handle(BuildCommand(), default);

		_searchServiceMock.Verify(s => s.CreateIndexAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
	}
}
