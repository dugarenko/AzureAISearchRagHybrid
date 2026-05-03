using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.AiModels;

public partial class UpdateAiModelCommandHandlerTests
{
	[Fact]
	public async Task Handle_AdminUpdatesAiModel_ShouldReturnSuccess()
	{
		SetupAdminUser();
		var model = BuildAiModel();
		_aiModelsMock.Setup(r => r.GetByIdWithTypeAsync(1, default)).ReturnsAsync(model);
		_aiModelsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);
		_aiModelsMock.Setup(r => r.GetByIdWithTypeAsync(model.Id, default)).ReturnsAsync(model);

		var result = await _handler.Handle(BuildCommand(), default);

		result.IsSuccess.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_SameNameSameType_ShouldSkipDuplicateCheck()
	{
		SetupAdminUser();
		var model = BuildAiModel(name: "gpt-4o", typeId: 2);
		_aiModelsMock.Setup(r => r.GetByIdWithTypeAsync(1, default)).ReturnsAsync(model);
		_aiModelsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);
		_aiModelsMock.Setup(r => r.GetByIdWithTypeAsync(model.Id, default)).ReturnsAsync(model);

		var result = await _handler.Handle(BuildCommand(name: "gpt-4o", typeId: 2), default);

		result.IsSuccess.Should().BeTrue();
		_aiModelsMock.Verify(r => r.NameExistsInTypeAsync(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>(), default), Times.Never);
	}

	[Fact]
	public async Task Handle_ChangedName_ShouldTrimAndUpdate()
	{
		SetupAdminUser();
		var model = BuildAiModel(name: "old-model");
		_aiModelsMock.Setup(r => r.GetByIdWithTypeAsync(1, default)).ReturnsAsync(model);
		_aiModelsMock.Setup(r => r.NameExistsInTypeAsync(It.IsAny<string>(), It.IsAny<int>(), 1, default)).ReturnsAsync(false);
		_aiModelsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);
		_aiModelsMock.Setup(r => r.GetByIdWithTypeAsync(model.Id, default)).ReturnsAsync(model);

		await _handler.Handle(BuildCommand(name: "  new-model  "), default);

		model.Name.Should().Be("new-model");
	}

	[Fact]
	public async Task Handle_AdminUpdatesAiModel_ShouldSetModifiedAtAndModifiedBy()
	{
		SetupAdminUser();
		var model = BuildAiModel();
		_aiModelsMock.Setup(r => r.GetByIdWithTypeAsync(1, default)).ReturnsAsync(model);
		_aiModelsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);
		_aiModelsMock.Setup(r => r.GetByIdWithTypeAsync(model.Id, default)).ReturnsAsync(model);

		var before = DateTime.UtcNow;
		await _handler.Handle(BuildCommand(), default);

		model.ModifiedAt.Should().BeOnOrAfter(before);
		model.ModifiedBy.Should().Be("admin@test.com");
	}
}
