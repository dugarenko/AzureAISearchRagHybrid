using AzureAISearchRagHybrid.Core.Entities;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.RagSettings;

public partial class CreateRagSettingsCommandHandlerTests
{
	[Fact]
	public async Task Handle_AdminCreatesRagSettings_ShouldReturnSuccess()
	{
		SetupAdminUser();
		var setting = BuildRagSetting();
		_ragSettingsMock.Setup(r => r.NameExistsAsync("Default RAG", default)).ReturnsAsync(false);
		_ragSettingsMock
			.Setup(r => r.AddAsync(It.IsAny<RagSetting>(), default))
			.ReturnsAsync((RagSetting s, CancellationToken _) => { s.Id = 1; return s; });
		_ragSettingsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);
		_ragSettingsMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(setting);

		var result = await _handler.Handle(BuildCommand(), default);

		result.IsSuccess.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_AdminCreates_ShouldTrimName()
	{
		SetupAdminUser();
		RagSetting? captured = null;
		var setting = BuildRagSetting();
		_ragSettingsMock.Setup(r => r.NameExistsAsync(It.IsAny<string>(), default)).ReturnsAsync(false);
		_ragSettingsMock
			.Setup(r => r.AddAsync(It.IsAny<RagSetting>(), default))
			.Callback<RagSetting, CancellationToken>((s, _) => { captured = s; s.Id = 1; })
			.ReturnsAsync((RagSetting s, CancellationToken _) => s);
		_ragSettingsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);
		_ragSettingsMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(setting);

		await _handler.Handle(BuildCommand("  My Settings  "), default);

		captured!.Name.Should().Be("My Settings");
	}

	[Fact]
	public async Task Handle_IsDefaultTrue_ShouldCallSetDefault()
	{
		SetupAdminUser();
		var setting = BuildRagSetting(1, "Primary RAG");
		_ragSettingsMock.Setup(r => r.NameExistsAsync(It.IsAny<string>(), default)).ReturnsAsync(false);
		_ragSettingsMock
			.Setup(r => r.AddAsync(It.IsAny<RagSetting>(), default))
			.ReturnsAsync((RagSetting s, CancellationToken _) => { s.Id = 1; return s; });
		_ragSettingsMock.Setup(r => r.SetDefaultAsync(1, default)).Returns(Task.CompletedTask);
		_ragSettingsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);
		_ragSettingsMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(setting);

		await _handler.Handle(BuildCommand(isDefault: true), default);

		_ragSettingsMock.Verify(r => r.SetDefaultAsync(1, default), Times.Once);
	}

	[Fact]
	public async Task Handle_IsDefaultFalse_ShouldNotCallSetDefault()
	{
		SetupAdminUser();
		var setting = BuildRagSetting();
		_ragSettingsMock.Setup(r => r.NameExistsAsync(It.IsAny<string>(), default)).ReturnsAsync(false);
		_ragSettingsMock
			.Setup(r => r.AddAsync(It.IsAny<RagSetting>(), default))
			.ReturnsAsync((RagSetting s, CancellationToken _) => { s.Id = 1; return s; });
		_ragSettingsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);
		_ragSettingsMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(setting);

		await _handler.Handle(BuildCommand(isDefault: false), default);

		_ragSettingsMock.Verify(r => r.SetDefaultAsync(It.IsAny<int>(), default), Times.Never);
	}

	[Fact]
	public async Task Handle_AdminCreates_ShouldSetCreatedByFromEmail()
	{
		SetupAdminUser("creator@test.com");
		RagSetting? captured = null;
		var setting = BuildRagSetting();
		_ragSettingsMock.Setup(r => r.NameExistsAsync(It.IsAny<string>(), default)).ReturnsAsync(false);
		_ragSettingsMock
			.Setup(r => r.AddAsync(It.IsAny<RagSetting>(), default))
			.Callback<RagSetting, CancellationToken>((s, _) => { captured = s; s.Id = 1; })
			.ReturnsAsync((RagSetting s, CancellationToken _) => s);
		_ragSettingsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);
		_ragSettingsMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(setting);

		await _handler.Handle(BuildCommand(), default);

		captured!.CreatedBy.Should().Be("creator@test.com");
	}

	[Fact]
	public async Task Handle_NullEmail_ShouldUseSystemAsCreatedBy()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(true);
		_currentUserMock.Setup(u => u.IsInRole("Admin")).Returns(true);
		_currentUserMock.Setup(u => u.Email).Returns((string?)null);
		RagSetting? captured = null;
		var setting = BuildRagSetting();
		_ragSettingsMock.Setup(r => r.NameExistsAsync(It.IsAny<string>(), default)).ReturnsAsync(false);
		_ragSettingsMock
			.Setup(r => r.AddAsync(It.IsAny<RagSetting>(), default))
			.Callback<RagSetting, CancellationToken>((s, _) => { captured = s; s.Id = 1; })
			.ReturnsAsync((RagSetting s, CancellationToken _) => s);
		_ragSettingsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);
		_ragSettingsMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(setting);

		await _handler.Handle(BuildCommand(), default);

		captured!.CreatedBy.Should().Be("system");
	}

	[Fact]
	public async Task Handle_AdminCreates_ShouldSetCreatedAt()
	{
		var before = DateTime.UtcNow;
		SetupAdminUser();
		RagSetting? captured = null;
		var setting = BuildRagSetting();
		_ragSettingsMock.Setup(r => r.NameExistsAsync(It.IsAny<string>(), default)).ReturnsAsync(false);
		_ragSettingsMock
			.Setup(r => r.AddAsync(It.IsAny<RagSetting>(), default))
			.Callback<RagSetting, CancellationToken>((s, _) => { captured = s; s.Id = 1; })
			.ReturnsAsync((RagSetting s, CancellationToken _) => s);
		_ragSettingsMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);
		_ragSettingsMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(setting);

		await _handler.Handle(BuildCommand(), default);

		captured!.CreatedAt.Should().BeOnOrAfter(before);
	}
}
