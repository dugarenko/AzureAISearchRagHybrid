using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.Extensions.Localization;

namespace AzureAISearchRagHybrid.Tests.Integration.Common;

internal sealed class TestLocalizer : IStringLocalizer<ErrorMessages>
{
	public static readonly TestLocalizer Instance = new();

	public LocalizedString this[string name]
		=> new(name, name);

	public LocalizedString this[string name, params object[] arguments]
		=> new(name, name);

	public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures)
		=> [];
}
