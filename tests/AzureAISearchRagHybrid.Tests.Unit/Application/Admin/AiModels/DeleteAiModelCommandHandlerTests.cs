using AzureAISearchRagHybrid.Application.Admin.AiModels.Commands;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.Extensions.Localization;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.AiModels;

public partial class DeleteAiModelCommandHandlerTests
{
	private readonly Mock<IAiModelsRepository> _aiModelsMock = new();
	private readonly Mock<ICurrentUserService> _currentUserMock = new();
	private readonly Mock<IStringLocalizer<ErrorMessages>> _localizerMock = new();
	private readonly DeleteAiModelCommandHandler _handler;

	public DeleteAiModelCommandHandlerTests()
	{
		_localizerMock
			.Setup(l => l[It.IsAny<string>()])
			.Returns((string key) => new LocalizedString(key, key));

		_handler = new DeleteAiModelCommandHandler(
			_aiModelsMock.Object,
			_currentUserMock.Object,
			_localizerMock.Object);
	}

	private void SetupAdminUser()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(true);
		_currentUserMock.Setup(u => u.IsInRole("Admin")).Returns(true);
	}
}