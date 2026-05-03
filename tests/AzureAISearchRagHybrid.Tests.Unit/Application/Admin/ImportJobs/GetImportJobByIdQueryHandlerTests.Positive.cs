using AzureAISearchRagHybrid.Application.Admin.ImportJobs.Queries;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.ImportJobs;

public partial class GetImportJobByIdQueryHandlerTests
{
	[Fact]
	public async Task Handle_ExistingJob_ShouldReturnSuccess()
	{
		SetupAdminUser();
		_importJobsMock.Setup(r => r.GetWithItemsAsync(1, default)).ReturnsAsync(BuildJob(1));

		var result = await _handler.Handle(new GetImportJobByIdQuery(1), default);

		result.IsSuccess.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_ExistingJob_ShouldReturnCorrectDto()
	{
		SetupAdminUser();
		_importJobsMock.Setup(r => r.GetWithItemsAsync(7, default)).ReturnsAsync(BuildJob(7));

		var result = await _handler.Handle(new GetImportJobByIdQuery(7), default);

		result.Value.Id.Should().Be(7);
	}
}
