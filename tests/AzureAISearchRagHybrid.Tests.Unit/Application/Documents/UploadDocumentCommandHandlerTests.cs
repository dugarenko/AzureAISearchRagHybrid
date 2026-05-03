using AzureAISearchRagHybrid.Application.Documents.Commands.UploadDocument;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Documents;

public partial class UploadDocumentCommandHandlerTests
{
	private readonly Mock<IDocumentUploadRepository> _uploadsMock = new();
	private readonly Mock<ICurrentUserService> _currentUserMock = new();
	private readonly UploadDocumentCommandHandler _handler;

	public UploadDocumentCommandHandlerTests()
	{
		_handler = new UploadDocumentCommandHandler(
			_uploadsMock.Object,
			_currentUserMock.Object);
	}

	private void SetupAuthenticatedUser(int userId = 1, string email = "user@test.com")
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(true);
		_currentUserMock.Setup(u => u.UserId).Returns(userId);
		_currentUserMock.Setup(u => u.Email).Returns(email);
	}

	private static UploadDocumentCommand BuildCommand(string fileName = "  doc.pdf  ")
	{
		return new UploadDocumentCommand(fileName, 1024, "application/pdf", "content");
	}
}
