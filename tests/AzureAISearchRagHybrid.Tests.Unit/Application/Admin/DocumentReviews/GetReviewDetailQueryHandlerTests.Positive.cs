using AzureAISearchRagHybrid.Application.Admin.DocumentReviews.Queries;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.DocumentReviews;

public partial class GetReviewDetailQueryHandlerTests
{
	[Fact]
	public async Task Handle_ExistingUpload_ShouldReturnSuccess()
	{
		SetupAdminUser();
		_uploadsMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(BuildUpload(1));

		var result = await _handler.Handle(new GetReviewDetailQuery(1), default);

		result.IsSuccess.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_ExistingUpload_ShouldReturnCorrectDto()
	{
		SetupAdminUser();
		_uploadsMock.Setup(r => r.GetByIdAsync(3, default)).ReturnsAsync(BuildUpload(3, "report.pdf"));

		var result = await _handler.Handle(new GetReviewDetailQuery(3), default);

		result.Value.Id.Should().Be(3);
		result.Value.FileName.Should().Be("report.pdf");
	}
}
