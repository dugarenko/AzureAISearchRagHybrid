using AzureAISearchRagHybrid.Localization.Resources;
using System.Collections;
using System.Globalization;
using System.Resources;

namespace AzureAISearchRagHybrid.Tests.Unit.Localization;

public partial class ResourceKeyCoverageTests
{
	// -------------------------------------------------------------------------
	// Test data
	// -------------------------------------------------------------------------

	public static TheoryData<ResourceManager, string, string> ResourceCultureCombinations()
	{
		var data = new TheoryData<ResourceManager, string, string>();

		(ResourceManager Rm, string Name)[] resources =
		[
			(ApiMessages.ResourceManager,        nameof(ApiMessages)),
			(ErrorMessages.ResourceManager,      nameof(ErrorMessages)),
			(FileResources.ResourceManager,      nameof(FileResources)),
			(LogMessages.ResourceManager,        nameof(LogMessages)),
			(SharedResources.ResourceManager,    nameof(SharedResources)),
			(ValidationMessages.ResourceManager, nameof(ValidationMessages)),
		];

		foreach (var (rm, name) in resources)
		{
			foreach (var culture in new[] { "en", "pl", "de" })
			{
				data.Add(rm, name, culture);
			}
		}

		return data;
	}

	public static TheoryData<ResourceManager, string> AllResourceManagers()
	{
		return new TheoryData<ResourceManager, string>
		{
			{ ApiMessages.ResourceManager,        nameof(ApiMessages)        },
			{ ErrorMessages.ResourceManager,      nameof(ErrorMessages)      },
			{ FileResources.ResourceManager,      nameof(FileResources)      },
			{ LogMessages.ResourceManager,        nameof(LogMessages)        },
			{ SharedResources.ResourceManager,    nameof(SharedResources)    },
			{ ValidationMessages.ResourceManager, nameof(ValidationMessages) },
		};
	}

	// -------------------------------------------------------------------------
	// Helpers
	// -------------------------------------------------------------------------

	private static HashSet<string> GetKeys(ResourceManager rm, CultureInfo culture)
	{
		var resourceSet = rm.GetResourceSet(culture, createIfNotExists: true, tryParents: false);
		if (resourceSet is null)
		{
			return [];
		}

		return resourceSet
			.Cast<DictionaryEntry>()
			.Select(e => e.Key.ToString()!)
			.ToHashSet();
	}
}
