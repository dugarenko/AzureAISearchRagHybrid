using AzureAISearchRagHybrid.Application.Admin.SearchIndexes.Queries;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.SearchIndexes;

public partial class GetSearchIndexesQueryHandlerTests
{
	private readonly Mock<ISearchIndexRepository> _searchIndexesMock = new();
	private readonly Mock<ICurrentUserService> _currentUserMock = new();
	private readonly GetSearchIndexesQueryHandler _handler;

	public GetSearchIndexesQueryHandlerTests()
	{
		_handler = new GetSearchIndexesQueryHandler(
			_searchIndexesMock.Object,
			_currentUserMock.Object);
	}

	private void SetupAdminUser()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(true);
		_currentUserMock.Setup(u => u.IsInRole("Admin")).Returns(true);
	}

	private static SearchIndex BuildSearchIndex(int id, string name, bool isActive = true) => new()
	{
		Id = id,
		Name = name,
		IsActive = isActive,
		SortOrder = 0,
		IndexSchema = "{}",
		CreatedAt = DateTime.UtcNow,
		CreatedBy = "admin"
	};
}
