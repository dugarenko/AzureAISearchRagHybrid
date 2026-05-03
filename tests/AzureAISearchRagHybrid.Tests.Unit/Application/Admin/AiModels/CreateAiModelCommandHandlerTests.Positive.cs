using AzureAISearchRagHybrid.Core.Entities;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.AiModels;

public partial class CreateAiModelCommandHandlerTests
{
	[Fact]
	public async Task Handle_AdminCreatesAiModel_ShouldReturnSuccess()
	{
		SetupAdminUser();
		var model = BuildAiModel();
		_aiModelsMock.Setup(r => r.NameExistsInTypeAsync("gpt-4o", 2, default)).ReturnsAsync(false);
		_aiModelsMock
			.Setup(r => r.AddAsync(It.IsAny<AiModel>(), default))
			.ReturnsAsync((AiModel m, CancellationToken _) => { m.Id = 1; return m; });
		_aiModelsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);
		_aiModelsMock.Setup(r => r.GetByIdWithTypeAsync(1, default)).ReturnsAsync(model);

		var result = await _handler.Handle(BuildCommand(), default);

		result.IsSuccess.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_AdminCreates_ShouldTrimName()
	{
		SetupAdminUser();
		AiModel? captured = null;
		var model = BuildAiModel(name: "gpt-4o");
		_aiModelsMock.Setup(r => r.NameExistsInTypeAsync(It.IsAny<string>(), It.IsAny<int>(), default)).ReturnsAsync(false);
		_aiModelsMock
			.Setup(r => r.AddAsync(It.IsAny<AiModel>(), default))
			.Callback<AiModel, CancellationToken>((m, _) => { captured = m; m.Id = 1; })
			.ReturnsAsync((AiModel m, CancellationToken _) => m);
		_aiModelsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);
		_aiModelsMock.Setup(r => r.GetByIdWithTypeAsync(1, default)).ReturnsAsync(model);

		await _handler.Handle(BuildCommand("  gpt-4o  "), default);

		captured!.Name.Should().Be("gpt-4o");
	}

	[Fact]
	public async Task Handle_AdminCreates_ShouldSetIsActiveFromCommand()
	{
		SetupAdminUser();
		AiModel? captured = null;
		var model = BuildAiModel();
		_aiModelsMock.Setup(r => r.NameExistsInTypeAsync(It.IsAny<string>(), It.IsAny<int>(), default)).ReturnsAsync(false);
		_aiModelsMock
			.Setup(r => r.AddAsync(It.IsAny<AiModel>(), default))
			.Callback<AiModel, CancellationToken>((m, _) => { captured = m; m.Id = 1; })
			.ReturnsAsync((AiModel m, CancellationToken _) => m);
		_aiModelsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);
		_aiModelsMock.Setup(r => r.GetByIdWithTypeAsync(1, default)).ReturnsAsync(model);

		await _handler.Handle(BuildCommand(isActive: false), default);

		captured!.IsActive.Should().BeFalse();
	}

	[Fact]
	public async Task Handle_AdminCreates_ShouldReturnDetailDto()
	{
		SetupAdminUser();
		var model = BuildAiModel(name: "gpt-4o", typeId: 2);
		_aiModelsMock.Setup(r => r.NameExistsInTypeAsync(It.IsAny<string>(), It.IsAny<int>(), default)).ReturnsAsync(false);
		_aiModelsMock
			.Setup(r => r.AddAsync(It.IsAny<AiModel>(), default))
			.ReturnsAsync((AiModel m, CancellationToken _) => { m.Id = 1; return m; });
		_aiModelsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);
		_aiModelsMock.Setup(r => r.GetByIdWithTypeAsync(1, default)).ReturnsAsync(model);

		var result = await _handler.Handle(BuildCommand(), default);

		result.Value.Name.Should().Be("gpt-4o");
		result.Value.TypeId.Should().Be(2);
	}

	[Fact]
	public async Task Handle_AdminCreates_ShouldSetCreatedAtAndCreatedBy()
	{
		SetupAdminUser("creator@test.com");
		AiModel? captured = null;
		var model = BuildAiModel();
		_aiModelsMock.Setup(r => r.NameExistsInTypeAsync(It.IsAny<string>(), It.IsAny<int>(), default)).ReturnsAsync(false);
		_aiModelsMock
			.Setup(r => r.AddAsync(It.IsAny<AiModel>(), default))
			.Callback<AiModel, CancellationToken>((m, _) => { captured = m; m.Id = 1; })
			.ReturnsAsync((AiModel m, CancellationToken _) => m);
		_aiModelsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);
		_aiModelsMock.Setup(r => r.GetByIdWithTypeAsync(1, default)).ReturnsAsync(model);

		var before = DateTime.UtcNow;
		await _handler.Handle(BuildCommand(), default);
		var after = DateTime.UtcNow;

		captured!.CreatedAt.Should().BeOnOrAfter(before).And.BeOnOrBefore(after);
		captured.CreatedBy.Should().Be("creator@test.com");
	}

	[Fact]
	public async Task Handle_NullEmail_ShouldUseSystemAsCreatedBy()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(true);
		_currentUserMock.Setup(u => u.IsInRole("Admin")).Returns(true);
		_currentUserMock.Setup(u => u.Email).Returns((string?)null);
		AiModel? captured = null;
		var model = BuildAiModel();
		_aiModelsMock.Setup(r => r.NameExistsInTypeAsync(It.IsAny<string>(), It.IsAny<int>(), default)).ReturnsAsync(false);
		_aiModelsMock
			.Setup(r => r.AddAsync(It.IsAny<AiModel>(), default))
			.Callback<AiModel, CancellationToken>((m, _) => { captured = m; m.Id = 1; })
			.ReturnsAsync((AiModel m, CancellationToken _) => m);
		_aiModelsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);
		_aiModelsMock.Setup(r => r.GetByIdWithTypeAsync(1, default)).ReturnsAsync(model);

		await _handler.Handle(BuildCommand(), default);

		captured!.CreatedBy.Should().Be("system");
	}

	[Fact]
	public async Task Handle_SortOrderZero_ShouldSetSortOrderZero()
	{
		SetupAdminUser();
		AiModel? captured = null;
		var model = BuildAiModel();
		_aiModelsMock.Setup(r => r.NameExistsInTypeAsync(It.IsAny<string>(), It.IsAny<int>(), default)).ReturnsAsync(false);
		_aiModelsMock
			.Setup(r => r.AddAsync(It.IsAny<AiModel>(), default))
			.Callback<AiModel, CancellationToken>((m, _) => { captured = m; m.Id = 1; })
			.ReturnsAsync((AiModel m, CancellationToken _) => m);
		_aiModelsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);
		_aiModelsMock.Setup(r => r.GetByIdWithTypeAsync(1, default)).ReturnsAsync(model);

		await _handler.Handle(BuildCommand(sortOrder: 0), default);

		captured!.SortOrder.Should().Be(0);
	}

	[Fact]
	public async Task Handle_SortOrderLargeValue_ShouldSetSortOrderCorrectly()
	{
		SetupAdminUser();
		AiModel? captured = null;
		var model = BuildAiModel();
		_aiModelsMock.Setup(r => r.NameExistsInTypeAsync(It.IsAny<string>(), It.IsAny<int>(), default)).ReturnsAsync(false);
		_aiModelsMock
			.Setup(r => r.AddAsync(It.IsAny<AiModel>(), default))
			.Callback<AiModel, CancellationToken>((m, _) => { captured = m; m.Id = 1; })
			.ReturnsAsync((AiModel m, CancellationToken _) => m);
		_aiModelsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);
		_aiModelsMock.Setup(r => r.GetByIdWithTypeAsync(1, default)).ReturnsAsync(model);

		await _handler.Handle(BuildCommand(sortOrder: 9999), default);

		captured!.SortOrder.Should().Be(9999);
	}
}
