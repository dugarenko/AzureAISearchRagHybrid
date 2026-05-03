using FluentAssertions;
using System.Collections;
using System.Globalization;
using System.Resources;

namespace AzureAISearchRagHybrid.Tests.Unit.Localization;

public partial class ResourceKeyCoverageTests
{
	[Theory]
	[MemberData(nameof(AllResourceManagers))]
	public void NeutralResource_IsNotEmpty(ResourceManager resourceManager, string resourceName)
	{
		var keys = GetKeys(resourceManager, CultureInfo.InvariantCulture);

		keys.Should().NotBeEmpty(
			because: $"{resourceName}.resx (neutral) powinien zawierać co najmniej jeden klucz");
	}

	[Theory]
	[MemberData(nameof(ResourceCultureCombinations))]
	public void CultureResource_IsNotEmpty(ResourceManager resourceManager, string resourceName, string culture)
	{
		var keys = GetKeys(resourceManager, new CultureInfo(culture));

		keys.Should().NotBeEmpty(
			because: $"{resourceName}.{culture}.resx powinien zawierać co najmniej jeden klucz zasobu");
	}

	[Theory]
	[MemberData(nameof(ResourceCultureCombinations))]
	public void CultureResource_HasNoMissingKeysRelativeToNeutral(
		ResourceManager resourceManager, string resourceName, string culture)
	{
		var neutralKeys = GetKeys(resourceManager, CultureInfo.InvariantCulture);
		var cultureKeys = GetKeys(resourceManager, new CultureInfo(culture));

		var missingKeys = neutralKeys
			.Except(cultureKeys)
			.OrderBy(k => k)
			.ToList();

		missingKeys.Should().BeEmpty(
			because: $"{resourceName}.{culture}.resx brakuje kluczy obecnych w neutralnym: [{string.Join(", ", missingKeys)}]");
	}

	[Theory]
	[MemberData(nameof(ResourceCultureCombinations))]
	public void CultureResource_HasNoExtraKeysRelativeToNeutral(
		ResourceManager resourceManager, string resourceName, string culture)
	{
		var neutralKeys = GetKeys(resourceManager, CultureInfo.InvariantCulture);
		var cultureKeys = GetKeys(resourceManager, new CultureInfo(culture));

		var extraKeys = cultureKeys
			.Except(neutralKeys)
			.OrderBy(k => k)
			.ToList();

		extraKeys.Should().BeEmpty(
			because: $"{resourceName}.{culture}.resx zawiera nadmiarowe klucze nieobecne w neutralnym: [{string.Join(", ", extraKeys)}]");
	}

	[Theory]
	[MemberData(nameof(ResourceCultureCombinations))]
	public void CultureResource_StringValuesAreNotEmpty(
		ResourceManager resourceManager, string resourceName, string culture)
	{
		var cultureInfo = new CultureInfo(culture);
		var resourceSet = resourceManager.GetResourceSet(cultureInfo, createIfNotExists: true, tryParents: false);

		resourceSet.Should().NotBeNull(
			because: $"{resourceName}.{culture}.resx powinien istnieć jako plik zasobu");

		var emptyValueKeys = resourceSet!
			.Cast<DictionaryEntry>()
			.Where(e => e.Value is string s && string.IsNullOrWhiteSpace(s))
			.Select(e => e.Key.ToString()!)
			.OrderBy(k => k)
			.ToList();

		emptyValueKeys.Should().BeEmpty(
			because: $"{resourceName}.{culture}.resx ma klucze z pustą wartością: [{string.Join(", ", emptyValueKeys)}]");
	}

	[Theory]
	[MemberData(nameof(AllResourceManagers))]
	public void NeutralResource_StringValuesAreNotEmpty(ResourceManager resourceManager, string resourceName)
	{
		var resourceSet = resourceManager.GetResourceSet(CultureInfo.InvariantCulture, createIfNotExists: true, tryParents: false);

		resourceSet.Should().NotBeNull(
			because: $"{resourceName}.resx (neutral) powinien istnieć");

		var emptyValueKeys = resourceSet!
			.Cast<DictionaryEntry>()
			.Where(e => e.Value is string s && string.IsNullOrWhiteSpace(s))
			.Select(e => e.Key.ToString()!)
			.OrderBy(k => k)
			.ToList();

		emptyValueKeys.Should().BeEmpty(
			because: $"{resourceName}.resx (neutral) ma klucze z pustą wartością: [{string.Join(", ", emptyValueKeys)}]");
	}
}
