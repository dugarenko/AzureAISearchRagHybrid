using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.Extensions.Localization;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Infrastructure.Search;

public partial class SearchIndexSchemaBuilderTests
{
	private readonly Mock<IStringLocalizer<ErrorMessages>> _localizerMock = new();

	public SearchIndexSchemaBuilderTests()
	{
		_localizerMock
			.Setup(l => l[It.IsAny<string>()])
			.Returns((string name) => new LocalizedString(name, name));
		_localizerMock
			.Setup(l => l[It.IsAny<string>(), It.IsAny<object[]>()])
			.Returns((string name, object[] _) => new LocalizedString(name, name));
	}

	private static string ValidSchema(
		string indexName = "my-index",
		string algorithmName = "hnsw-alg",
		string profileName = "hnsw-profile",
		int dimensions = 1536) => $$"""
    {
        "name": "{{indexName}}",
        "vectorSearch": {
            "algorithms": [{ "name": "{{algorithmName}}" }],
            "profiles":   [{ "name": "{{profileName}}",  "algorithmConfigurationName": "{{algorithmName}}" }]
        },
        "fields": [
            { "name": "contentVector", "type": "Collection(Edm.Single)", "dimensions": {{dimensions}} }
        ]
    }
    """;
}
