using AzureAISearchRagHybrid.Application.Documents.Queries.GetMyDocuments;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Documents;

public partial class GetMyDocumentsQueryHandlerTests
{
	[Fact]
	public async Task Handle_AuthenticatedUser_ShouldReturnSuccess()
	{
		SetupAuthenticatedUser(1);
		_uploadsMock.Setup(r => r.GetByUserIdAsync(1, 1, 20, default))
			.ReturnsAsync(PagedResult<DocumentUpload>.Empty());

		var result = await _handler.Handle(new GetMyDocumentsQuery(), default);

		result.IsSuccess.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_UploadsExist_ShouldReturnPagedDtos()
	{
		SetupAuthenticatedUser(1);
		var paged = new PagedResult<DocumentUpload>(
			new[] { BuildUpload(1), BuildUpload(2) }, 2, 1, 20);
		_uploadsMock.Setup(r => r.GetByUserIdAsync(1, 1, 20, default)).ReturnsAsync(paged);

		var result = await _handler.Handle(new GetMyDocumentsQuery(), default);

		result.Value.Items.Should().HaveCount(2);
	}

	[Fact]
	public async Task Handle_AuthenticatedUser_ShouldPassUserIdToRepository()
	{
		SetupAuthenticatedUser(7);
		_uploadsMock.Setup(r => r.GetByUserIdAsync(7, 1, 20, default))
			.ReturnsAsync(PagedResult<DocumentUpload>.Empty());

		var result = await _handler.Handle(new GetMyDocumentsQuery(), default);

		result.IsSuccess.Should().BeTrue();
		_uploadsMock.Verify(r => r.GetByUserIdAsync(7, 1, 20, default), Times.Once);
	}
}
