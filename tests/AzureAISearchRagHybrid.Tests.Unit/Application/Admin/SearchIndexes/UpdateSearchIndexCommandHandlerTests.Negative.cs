using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.SearchIndexes;

public partial class UpdateSearchIndexCommandHandlerTests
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
	public async Task Handle_IndexNotFound_ShouldReturnNotFound()
	{
		SetupAdminUser();
		_searchIndexesMock.Setup(r => r.GetByIdAsync(99, default)).ReturnsAsync((SearchIndex?)null);

		var result = await _handler.Handle(BuildCommand(id: 99), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.NotFound);
	}

	[Fact]
	public async Task Handle_NameChangedToExistingName_ShouldReturnConflict()
	{
		SetupAdminUser();
		var index = BuildSearchIndex(name: "old-name");
		_searchIndexesMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(index);
		_searchIndexesMock.Setup(r => r.NameExistsAsync("taken-name", 1, default)).ReturnsAsync(true);

		var result = await _handler.Handle(BuildCommand(name: "taken-name"), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Conflict);
	}

	[Fact]
	public async Task Handle_SearchServiceFailure_ShouldReturnFailure()
	{
		SetupAdminUser();
		var index = BuildSearchIndex();
		_searchIndexesMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(index);
		_searchIndexesMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);
		_searchServiceMock.Setup(s => s.CreateIndexAsync(It.IsAny<string>(), default))
			.ReturnsAsync(Result.Failure(Error.ExternalServiceError("AzureSearch", "error")));

		var result = await _handler.Handle(BuildCommand(), default);

		result.IsFailure.Should().BeTrue();
	}
}
