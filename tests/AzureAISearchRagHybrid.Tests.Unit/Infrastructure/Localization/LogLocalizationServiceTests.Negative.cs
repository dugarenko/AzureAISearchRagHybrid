using FluentAssertions;

namespace AzureAISearchRagHybrid.Tests.Unit.Infrastructure.Localization;

public partial class LogLocalizationServiceTests
{
	// -------------------------------------------------------------------------
	// Fallback
	// -------------------------------------------------------------------------

	[Fact]
	public async Task GetCultureAsync_WhenSettingIsNull_ReturnsFallbackDefault()
	{
		SetupSetting(null);
		var sut = CreateSut();

		var result = await sut.GetCultureAsync();

		result.Name.Should().Be("pl");
	}

	[Theory]
	[InlineData("")]
	[InlineData("   ")]
	public async Task GetCultureAsync_WhenSettingIsEmptyOrWhitespace_ReturnsFallbackDefault(string value)
	{
		SetupSetting(value);
		var sut = CreateSut();

		var result = await sut.GetCultureAsync();

		result.Name.Should().Be("pl");
	}

	[Fact]
	public async Task GetCultureAsync_WhenSettingIsInvalidCultureName_ReturnsFallbackDefault()
	{
		SetupSetting("xx-INVALID-999");
		var sut = CreateSut();

		var result = await sut.GetCultureAsync();

		result.Name.Should().Be("pl");
	}
}
