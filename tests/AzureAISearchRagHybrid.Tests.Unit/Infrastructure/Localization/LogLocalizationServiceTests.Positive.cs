using FluentAssertions;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Infrastructure.Localization;

public partial class LogLocalizationServiceTests
{
	[Theory]
	[InlineData("pl")]
	[InlineData("en")]
	[InlineData("de")]
	public async Task GetCultureAsync_WhenSettingIsValidCulture_ReturnsThatCulture(string cultureName)
	{
		SetupSetting(cultureName);
		var sut = CreateSut();

		var result = await sut.GetCultureAsync();

		result.Name.Should().Be(cultureName);
	}

	[Fact]
	public async Task GetCultureAsync_WhenCalledTwice_QueriesRepositoryOnlyOnce()
	{
		SetupSetting("pl");
		var sut = CreateSut();

		var first = await sut.GetCultureAsync();
		var second = await sut.GetCultureAsync();

		first.Name.Should().Be("pl");
		second.Name.Should().Be("pl");

		_settingsMock.Verify(
			r => r.GetByKeyAsync("LogLanguage", It.IsAny<CancellationToken>()),
			Times.Once);
	}

	[Fact]
	public async Task GetCultureAsync_WhenCalledTwice_ReturnsSameInstance()
	{
		SetupSetting("de");
		var sut = CreateSut();

		var first = await sut.GetCultureAsync();
		var second = await sut.GetCultureAsync();

		second.Should().BeSameAs(first);
	}
}
