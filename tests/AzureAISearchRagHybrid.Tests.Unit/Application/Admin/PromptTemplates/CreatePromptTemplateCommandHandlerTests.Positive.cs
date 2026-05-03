using AzureAISearchRagHybrid.Core.Entities;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.PromptTemplates;

public partial class CreatePromptTemplateCommandHandlerTests
{
	[Fact]
	public async Task Handle_AdminCreatesTemplate_ShouldReturnSuccess()
	{
		SetupAdminUser();
		_templatesMock.Setup(r => r.NameExistsAsync(It.IsAny<string>(), default)).ReturnsAsync(false);
		_templatesMock
			.Setup(r => r.AddAsync(It.IsAny<PromptTemplate>(), default))
			.ReturnsAsync((PromptTemplate t, CancellationToken _) => t);
		_templatesMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		var result = await _handler.Handle(BuildCommand(), default);

		result.IsSuccess.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_AdminCreates_ShouldTrimName()
	{
		SetupAdminUser();
		PromptTemplate? captured = null;
		_templatesMock.Setup(r => r.NameExistsAsync(It.IsAny<string>(), default)).ReturnsAsync(false);
		_templatesMock
			.Setup(r => r.AddAsync(It.IsAny<PromptTemplate>(), default))
			.Callback<PromptTemplate, CancellationToken>((t, _) => captured = t)
			.ReturnsAsync((PromptTemplate t, CancellationToken _) => t);
		_templatesMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		await _handler.Handle(BuildCommand("  My Template  "), default);

		captured!.Name.Should().Be("My Template");
	}

	[Fact]
	public async Task Handle_IsDefaultTrue_ShouldCallSetDefault()
	{
		SetupAdminUser();
		_templatesMock.Setup(r => r.NameExistsAsync(It.IsAny<string>(), default)).ReturnsAsync(false);
		_templatesMock
			.Setup(r => r.AddAsync(It.IsAny<PromptTemplate>(), default))
			.ReturnsAsync((PromptTemplate t, CancellationToken _) => { t.Id = 42; return t; });
		_templatesMock.Setup(r => r.SetDefaultAsync(42, default)).Returns(Task.CompletedTask);
		_templatesMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		await _handler.Handle(BuildCommand(isDefault: true), default);

		_templatesMock.Verify(r => r.SetDefaultAsync(42, default), Times.Once);
	}

	[Fact]
	public async Task Handle_IsDefaultFalse_ShouldNotCallSetDefault()
	{
		SetupAdminUser();
		_templatesMock.Setup(r => r.NameExistsAsync(It.IsAny<string>(), default)).ReturnsAsync(false);
		_templatesMock
			.Setup(r => r.AddAsync(It.IsAny<PromptTemplate>(), default))
			.ReturnsAsync((PromptTemplate t, CancellationToken _) => t);
		_templatesMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		await _handler.Handle(BuildCommand(isDefault: false), default);

		_templatesMock.Verify(r => r.SetDefaultAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
	}

	[Fact]
	public async Task Handle_NullEmail_ShouldUseSystemAsCreatedBy()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(true);
		_currentUserMock.Setup(u => u.IsInRole("Admin")).Returns(true);
		_currentUserMock.Setup(u => u.Email).Returns((string?)null);
		PromptTemplate? captured = null;
		_templatesMock.Setup(r => r.NameExistsAsync(It.IsAny<string>(), default)).ReturnsAsync(false);
		_templatesMock
			.Setup(r => r.AddAsync(It.IsAny<PromptTemplate>(), default))
			.Callback<PromptTemplate, CancellationToken>((t, _) => captured = t)
			.ReturnsAsync((PromptTemplate t, CancellationToken _) => t);
		_templatesMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		await _handler.Handle(BuildCommand(), default);

		captured!.CreatedBy.Should().Be("system");
	}
}
