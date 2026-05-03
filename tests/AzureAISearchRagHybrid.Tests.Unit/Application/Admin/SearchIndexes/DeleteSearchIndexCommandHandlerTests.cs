using AzureAISearchRagHybrid.Application.Admin.SearchIndexes.Commands;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.Extensions.Localization;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.SearchIndexes;

public partial class DeleteSearchIndexCommandHandlerTests
{
	private readonly Mock<ISearchIndexRepository> _searchIndexesMock = new();
	private readonly Mock<ICurrentUserService> _currentUserMock = new();
	private readonly Mock<ISearchService> _searchServiceMock = new();
	private readonly Mock<IStringLocalizer<ErrorMessages>> _localizerMock = new();
	private readonly DeleteSearchIndexCommandHandler _handler;

	public DeleteSearchIndexCommandHandlerTests()
	{
		_localizerMock
			.Setup(l => l[It.IsAny<string>()])
			.Returns((string key) => new LocalizedString(key, key));

		_handler = new DeleteSearchIndexCommandHandler(
			_searchIndexesMock.Object,
			_currentUserMock.Object,
			_searchServiceMock.Object,
			_localizerMock.Object);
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
		IndexSchema = "{}",
		CreatedAt = DateTime.UtcNow,
		CreatedBy = "admin"
	};
}
