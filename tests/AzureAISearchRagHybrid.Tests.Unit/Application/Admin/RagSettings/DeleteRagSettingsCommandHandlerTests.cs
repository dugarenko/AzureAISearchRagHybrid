using AzureAISearchRagHybrid.Application.Admin.RagSettings.Commands;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.Extensions.Localization;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.RagSettings;

public partial class DeleteRagSettingsCommandHandlerTests
{
	private readonly Mock<IRagSettingsRepository> _ragSettingsMock = new();
	private readonly Mock<ICurrentUserService> _currentUserMock = new();
	private readonly Mock<IStringLocalizer<ErrorMessages>> _localizerMock = new();
	private readonly DeleteRagSettingsCommandHandler _handler;

	public DeleteRagSettingsCommandHandlerTests()
	{
		_localizerMock
			.Setup(l => l[It.IsAny<string>()])
			.Returns((string key) => new LocalizedString(key, key));

		_handler = new DeleteRagSettingsCommandHandler(
			_ragSettingsMock.Object,
			_currentUserMock.Object,
			_localizerMock.Object);
	}

	private void SetupAdminUser()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(true);
		_currentUserMock.Setup(u => u.IsInRole("Admin")).Returns(true);
	}

	private static RagSetting BuildRagSetting(int id = 1, bool isDefault = false) => new()
	{
		Id = id,
		Name = "My RAG",
		ChunkSize = 800,
		ChunkOverlap = 100,
		TopK = 5,
		Temperature = 0.7m,
		MaxTokens = 2000,
		EmbeddingModelId = 1,
		ChatModelId = 2,
		SearchIndexId = 1,
		IsDefault = isDefault,
		CreatedAt = DateTime.UtcNow,
		CreatedBy = "admin"
	};
}
