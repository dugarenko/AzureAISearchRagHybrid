using AzureAISearchRagHybrid.Application.Admin.SearchIndexes.Queries;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.SearchIndexes;

public partial class GetSearchIndexByIdQueryHandlerTests
{
	private readonly Mock<ISearchIndexRepository> _searchIndexesMock = new();
	private readonly Mock<ICurrentUserService> _currentUserMock = new();
	private readonly GetSearchIndexByIdQueryHandler _handler;

	public GetSearchIndexByIdQueryHandlerTests()
	{
		_handler = new GetSearchIndexByIdQueryHandler(
			_searchIndexesMock.Object,
			_currentUserMock.Object);
	}

	private void SetupAdminUser()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(true);
		_currentUserMock.Setup(u => u.IsInRole("Admin")).Returns(true);
	}

	private static SearchIndex BuildSearchIndex(int id = 1, string name = "my-index") => new()
	{
		Id = id,
		Name = name,
		IsActive = true,
		SortOrder = 0,
		IndexSchema = "{\"version\":1}",
		CreatedAt = DateTime.UtcNow,
		CreatedBy = "admin"
	};
}
