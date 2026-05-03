using AzureAISearchRagHybrid.Application.Admin.DocumentReviews.Queries;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Enums;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.DocumentReviews;

public partial class GetReviewQueueQueryHandlerTests
{
	[Fact]
	public async Task Handle_AdminRequests_ShouldReturnSuccess()
	{
		SetupAdminUser();
		_uploadsMock.Setup(r => r.GetByStatusAsync(DocumentUploadStatus.AwaitingReview, 1, 20, default))
			.ReturnsAsync(PagedResult<DocumentUpload>.Empty());

		var result = await _handler.Handle(new GetReviewQueueQuery(), default);

		result.IsSuccess.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_UploadsExist_ShouldReturnMappedDtos()
	{
		SetupAdminUser();
		var paged = new PagedResult<DocumentUpload>(
			new[] { BuildUpload(1), BuildUpload(2) }, 2, 1, 20);
		_uploadsMock.Setup(r => r.GetByStatusAsync(DocumentUploadStatus.AwaitingReview, 1, 20, default))
			.ReturnsAsync(paged);

		var result = await _handler.Handle(new GetReviewQueueQuery(), default);

		result.Value.Items.Should().HaveCount(2);
	}

	[Fact]
	public async Task Handle_EmptyQueue_ShouldReturnEmptyPage()
	{
		SetupAdminUser();
		_uploadsMock.Setup(r => r.GetByStatusAsync(DocumentUploadStatus.AwaitingReview, 1, 20, default))
			.ReturnsAsync(PagedResult<DocumentUpload>.Empty());

		var result = await _handler.Handle(new GetReviewQueueQuery(), default);

		result.Value.Items.Should().BeEmpty();
	}

	[Fact]
	public async Task Handle_CustomStatus_ShouldPassStatusToRepository()
	{
		SetupAdminUser();
		_uploadsMock.Setup(r => r.GetByStatusAsync(DocumentUploadStatus.Approved, 1, 20, default))
			.ReturnsAsync(PagedResult<DocumentUpload>.Empty());

		var result = await _handler.Handle(
			new GetReviewQueueQuery(Status: DocumentUploadStatus.Approved), default);

		result.IsSuccess.Should().BeTrue();
		_uploadsMock.Verify(r => r.GetByStatusAsync(DocumentUploadStatus.Approved, 1, 20, default), Times.Once);
	}
}
