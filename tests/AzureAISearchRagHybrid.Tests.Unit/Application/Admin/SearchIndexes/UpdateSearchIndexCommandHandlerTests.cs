using AzureAISearchRagHybrid.Application.Admin.SearchIndexes.Commands;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.SearchIndexes;

public partial class UpdateSearchIndexCommandHandlerTests
{
	private readonly Mock<ISearchIndexRepository> _searchIndexesMock = new();
	private readonly Mock<ICurrentUserService> _currentUserMock = new();
	private readonly Mock<ISearchService> _searchServiceMock = new();
	private readonly UpdateSearchIndexCommandHandler _handler;

	public UpdateSearchIndexCommandHandlerTests()
	{
		_handler = new UpdateSearchIndexCommandHandler(
			_searchIndexesMock.Object,
			_currentUserMock.Object,
			_searchServiceMock.Object);
	}

	private void SetupAdminUser(string email = "admin@test.com")
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(true);
		_currentUserMock.Setup(u => u.IsInRole("Admin")).Returns(true);
		_currentUserMock.Setup(u => u.Email).Returns(email);
	}

	private static SearchIndex BuildSearchIndex(int id = 1, string name = "my-index") => new()
	{
		Id = id,
		Name = name,
		IsActive = true,
		SortOrder = 0,
		IndexSchema = "{}",
		CreatedAt = DateTime.UtcNow,
		CreatedBy = "admin@test.com"
	};

	private static UpdateSearchIndexCommand BuildCommand(
		int id = 1,
		string name = "my-index",
		int sortOrder = 0,
		bool isActive = true,
		string schema = "{}") =>
		new() { Id = id, Name = name, SortOrder = sortOrder, IsActive = isActive, IndexSchema = schema };
}
