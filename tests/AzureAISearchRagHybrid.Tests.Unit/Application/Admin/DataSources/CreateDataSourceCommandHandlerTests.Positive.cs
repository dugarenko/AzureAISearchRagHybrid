using AzureAISearchRagHybrid.Core.Entities;
using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Admin.DataSources;

public partial class CreateDataSourceCommandHandlerTests
{
	[Fact]
	public async Task Handle_AdminCreatesDataSource_ShouldReturnSuccess()
	{
		SetupAdminUser();
		var type = BuildType();
		_dataSourceTypesMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(type);
		_dataSourcesMock.Setup(r => r.NameExistsAsync("My DS", default)).ReturnsAsync(false);
		_dataSourcesMock
			.Setup(r => r.AddAsync(It.IsAny<DataSource>(), default))
			.ReturnsAsync((DataSource ds, CancellationToken _) => ds);
		_dataSourcesMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		var result = await _handler.Handle(BuildCommand(), default);

		result.IsSuccess.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_AdminCreates_ShouldTrimName()
	{
		SetupAdminUser();
		var type = BuildType();
		DataSource? captured = null;
		_dataSourceTypesMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(type);
		_dataSourcesMock.Setup(r => r.NameExistsAsync(It.IsAny<string>(), default)).ReturnsAsync(false);
		_dataSourcesMock
			.Setup(r => r.AddAsync(It.IsAny<DataSource>(), default))
			.Callback<DataSource, CancellationToken>((ds, _) => captured = ds)
			.ReturnsAsync((DataSource ds, CancellationToken _) => ds);
		_dataSourcesMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		await _handler.Handle(BuildCommand("  Trimmed Name  "), default);

		captured!.Name.Should().Be("Trimmed Name");
	}

	[Fact]
	public async Task Handle_AdminCreates_ShouldSetIsActiveTrue()
	{
		SetupAdminUser();
		var type = BuildType();
		DataSource? captured = null;
		_dataSourceTypesMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(type);
		_dataSourcesMock.Setup(r => r.NameExistsAsync(It.IsAny<string>(), default)).ReturnsAsync(false);
		_dataSourcesMock
			.Setup(r => r.AddAsync(It.IsAny<DataSource>(), default))
			.Callback<DataSource, CancellationToken>((ds, _) => captured = ds)
			.ReturnsAsync((DataSource ds, CancellationToken _) => ds);
		_dataSourcesMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		await _handler.Handle(BuildCommand(), default);

		captured!.IsActive.Should().BeTrue();
	}

	[Fact]
	public async Task Handle_NullEmail_ShouldUseSystemAsCreatedBy()
	{
		_currentUserMock.Setup(u => u.IsAuthenticated).Returns(true);
		_currentUserMock.Setup(u => u.IsInRole("Admin")).Returns(true);
		_currentUserMock.Setup(u => u.Email).Returns((string?)null);
		var type = BuildType();
		DataSource? captured = null;
		_dataSourceTypesMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(type);
		_dataSourcesMock.Setup(r => r.NameExistsAsync(It.IsAny<string>(), default)).ReturnsAsync(false);
		_dataSourcesMock
			.Setup(r => r.AddAsync(It.IsAny<DataSource>(), default))
			.Callback<DataSource, CancellationToken>((ds, _) => captured = ds)
			.ReturnsAsync((DataSource ds, CancellationToken _) => ds);
		_dataSourcesMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		await _handler.Handle(BuildCommand(), default);

		captured!.CreatedBy.Should().Be("system");
	}

	[Fact]
	public async Task Handle_AdminCreates_ShouldSetCreatedAtAndCreatedBy()
	{
		SetupAdminUser("ds-creator@test.com");
		var type = BuildType();
		DataSource? captured = null;
		_dataSourceTypesMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(type);
		_dataSourcesMock.Setup(r => r.NameExistsAsync(It.IsAny<string>(), default)).ReturnsAsync(false);
		_dataSourcesMock
			.Setup(r => r.AddAsync(It.IsAny<DataSource>(), default))
			.Callback<DataSource, CancellationToken>((ds, _) => captured = ds)
			.ReturnsAsync((DataSource ds, CancellationToken _) => ds);
		_dataSourcesMock.Setup(r => r.SaveChangesAsync(default)).ReturnsAsync(1);

		var before = DateTime.UtcNow;
		await _handler.Handle(BuildCommand(), default);
		var after = DateTime.UtcNow;

		captured!.CreatedAt.Should().BeOnOrAfter(before).And.BeOnOrBefore(after);
		captured.CreatedBy.Should().Be("ds-creator@test.com");
	}
}
