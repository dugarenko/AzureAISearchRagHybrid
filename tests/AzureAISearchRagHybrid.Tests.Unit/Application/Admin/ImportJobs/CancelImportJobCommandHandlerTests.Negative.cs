using AzureAISearchRagHybrid.Application.Admin.ImportJobs.Commands;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Enums;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.ImportJobs;

public partial class CancelImportJobCommandHandlerTests
{
	[Fact]
	public async Task Handle_NotAuthenticated_ShouldReturnForbidden()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(false);
		_currentUserMock.Setup(u => u.IsInRole(It.IsAny<string>())).Returns(false);

		var result = await _handler.Handle(new CancelImportJobCommand(1), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Unauthorized);
	}

	[Fact]
	public async Task Handle_AuthenticatedButNotAdmin_ShouldReturnForbidden()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(true);
		_currentUserMock.Setup(u => u.IsInRole("Admin")).Returns(false);

		var result = await _handler.Handle(new CancelImportJobCommand(1), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Unauthorized);
	}

	[Fact]
	public async Task Handle_JobNotFound_ShouldReturnNotFound()
	{
		SetupAdminUser();
		_importJobRepoMock.Setup(r => r.GetByIdAsync(99, default)).ReturnsAsync((ImportJob?)null);

		var result = await _handler.Handle(new CancelImportJobCommand(99), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.NotFound);
	}

	[Theory]
	[InlineData(ImportJobStatus.Completed)]
	[InlineData(ImportJobStatus.Failed)]
	[InlineData(ImportJobStatus.PartiallyCompleted)]
	[InlineData(ImportJobStatus.Cancelled)]
	public async Task Handle_AlreadyTerminalJob_ShouldReturnConflict(ImportJobStatus status)
	{
		SetupAdminUser();
		var job = new ImportJob { Id = 1, DataSourceId = 1, Status = (int)status };
		_importJobRepoMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(job);

		var result = await _handler.Handle(new CancelImportJobCommand(1), default);

		result.IsFailure.Should().BeTrue();
		result.Error.Type.Should().Be(ErrorType.Conflict);
	}
}
