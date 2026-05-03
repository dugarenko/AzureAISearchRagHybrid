using AzureAISearchRagHybrid.Application.Admin.DataSourceTypes.Queries;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.DataSourceTypes;

public partial class GetDataSourceTypesQueryHandlerTests
{
	private readonly Mock<IDataSourceTypeRepository> _repoMock = new();
	private readonly GetDataSourceTypesQueryHandler _handler;

	public GetDataSourceTypesQueryHandlerTests()
	{
		_handler = new GetDataSourceTypesQueryHandler(_repoMock.Object);
	}

	private static DataSourceType BuildType(int id, string name = "Type") => new()
	{
		Id = id,
		Name = name,
		DisplayName = $"{name} Display",
		IsActive = true,
		SortOrder = id
	};
}
