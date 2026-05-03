using AzureAISearchRagHybrid.Localization;
using AzureAISearchRagHybrid.Localization.Resources;
using AzureAISearchRagHybrid.Localization.Services;
using FluentAssertions;
using Moq;
using System.Globalization;

namespace AzureAISearchRagHybrid.Tests.Unit.Localization;

public partial class StaticLocalizerTests
{
	[Fact]
	public void For_ReturnsNonNullLocalizer()
	{
		var localizer = StaticLocalizer.For<LogMessages>();

		localizer.Should().NotBeNull();
	}

	[Theory]
	[InlineData("en")]
	[InlineData("pl")]
	[InlineData("de")]
	public void ForCulture_WithCultureName_ReturnsNonNullLocalizer(string cultureName)
	{
		var localizer = StaticLocalizer.ForCulture(LogMessages.ResourceManager, cultureName);

		localizer.Should().NotBeNull();
	}

	[Fact]
	public void ForCulture_WithCultureInfo_ReturnsNonNullLocalizer()
	{
		var localizer = StaticLocalizer.ForCulture(LogMessages.ResourceManager, new CultureInfo("en"));

		localizer.Should().NotBeNull();
	}

	[Fact]
	public void ForCulture_ExistingKey_ReturnsTranslatedValue()
	{
		var localizer = StaticLocalizer.ForCulture(LogMessages.ResourceManager, "en");

		var result = localizer[nameof(LogMessages.Email_Sent)];

		result.ResourceNotFound.Should().BeFalse();
		result.Value.Should().NotBeNullOrWhiteSpace();
	}

	[Fact]
	public void ForCulture_EnAndPl_ReturnDifferentValues()
	{
		var en = StaticLocalizer.ForCulture(LogMessages.ResourceManager, "en");
		var pl = StaticLocalizer.ForCulture(LogMessages.ResourceManager, "pl");

		var enValue = en[nameof(LogMessages.Email_Sent)].Value;
		var plValue = pl[nameof(LogMessages.Email_Sent)].Value;

		enValue.Should().NotBe(plValue);
	}

	[Fact]
	public void ForCulture_MissingKey_ReturnsKeyNameAsValue()
	{
		var localizer = StaticLocalizer.ForCulture(LogMessages.ResourceManager, "en");
		const string missingKey = "NonExistentKey_XYZ";

		var result = localizer[missingKey];

		result.ResourceNotFound.Should().BeTrue();
		result.Value.Should().Be(missingKey);
	}

	[Fact]
	public void ForCulture_ExistingKeyWithPositionalPlaceholder_FormatsValueCorrectly()
	{
		var localizer = StaticLocalizer.ForCulture(LogMessages.ResourceManager, "en");

		var raw = localizer[nameof(LogMessages.ImportBgs_Started)].Value;
		var result = localizer[nameof(LogMessages.ImportBgs_Started), "unused-arg"];

		result.ResourceNotFound.Should().BeFalse();
		result.Value.Should().Be(raw);
	}

	[Fact]
	public void ForCulture_ExistingKeyWithNamedPlaceholder_ReturnsRawTemplateInsteadOfThrowing()
	{
		var localizer = StaticLocalizer.ForCulture(LogMessages.ResourceManager, "en");

		var act = () => localizer[nameof(LogMessages.Email_Sent), "test@example.com"];
		var result = act.Should().NotThrow().Subject;

		result.ResourceNotFound.Should().BeFalse();
		result.Value.Should().Contain("{Email}");
	}

	[Fact]
	public void ForCulture_MissingKeyWithArguments_ReturnsKeyNameAsValue()
	{
		var localizer = StaticLocalizer.ForCulture(LogMessages.ResourceManager, "en");
		const string missingKey = "NonExistentKey_XYZ";

		var result = localizer[missingKey, "arg1"];

		result.ResourceNotFound.Should().BeTrue();
		result.Value.Should().Be(missingKey);
	}

	[Fact]
	public void GetAllStrings_ReturnsNonEmptyCollection()
	{
		var localizer = StaticLocalizer.ForCulture(LogMessages.ResourceManager, "en");

		var strings = localizer.GetAllStrings(includeParentCultures: false).ToList();

		strings.Should().NotBeEmpty();
	}
}

public partial class ResourceManagerExtensionsTests
{
	[Fact]
	public void ForCulture_StringOverload_ReturnsNonNullLocalizer()
	{
		var localizer = LogMessages.ResourceManager.ForCulture("en");

		localizer.Should().NotBeNull();
	}

	[Fact]
	public void ForCulture_StringOverload_ExistingKey_ReturnsNonEmptyValue()
	{
		var localizer = LogMessages.ResourceManager.ForCulture("en");

		var result = localizer[nameof(LogMessages.Email_Sent)];

		result.ResourceNotFound.Should().BeFalse();
		result.Value.Should().NotBeNullOrWhiteSpace();
	}

	[Fact]
	public void ForCulture_CultureInfoOverload_ReturnsNonNullLocalizer()
	{
		var localizer = LogMessages.ResourceManager.ForCulture(new CultureInfo("pl"));

		localizer.Should().NotBeNull();
	}

	[Fact]
	public async Task ForCulture_LogLocalizationService_UsesServiceCulture()
	{
		var serviceMock = new Mock<ILogLocalizationService>();
		serviceMock
			.Setup(s => s.GetCultureAsync(It.IsAny<CancellationToken>()))
			.ReturnsAsync(new CultureInfo("en"));

		var localizer = await LogMessages.ResourceManager.ForCulture(serviceMock.Object, CancellationToken.None);

		localizer.Should().NotBeNull();
		serviceMock.Verify(s => s.GetCultureAsync(It.IsAny<CancellationToken>()), Times.Once);
	}

	[Fact]
	public async Task ForCulture_LogLocalizationService_ReturnsLocalizerForServiceCulture()
	{
		var serviceMock = new Mock<ILogLocalizationService>();
		serviceMock
			.Setup(s => s.GetCultureAsync(It.IsAny<CancellationToken>()))
			.ReturnsAsync(new CultureInfo("en"));

		var localizer = await LogMessages.ResourceManager.ForCulture(serviceMock.Object, CancellationToken.None);
		var result = localizer[nameof(LogMessages.Email_Sent)];

		result.ResourceNotFound.Should().BeFalse();
		result.Value.Should().NotBeNullOrWhiteSpace();
	}
}
