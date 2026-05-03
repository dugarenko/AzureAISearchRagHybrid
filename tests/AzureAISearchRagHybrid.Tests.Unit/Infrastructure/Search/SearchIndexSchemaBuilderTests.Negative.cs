using AzureAISearchRagHybrid.Infrastructure.Search;
using FluentAssertions;

namespace AzureAISearchRagHybrid.Tests.Unit.Infrastructure.Search;

public partial class SearchIndexSchemaBuilderTests
{
	[Fact]
	public void Build_EmptySchema_ShouldThrowInvalidOperationException()
	{
		var act = () => SearchIndexSchemaBuilder.Build("", _localizerMock.Object);

		act.Should().Throw<InvalidOperationException>();
	}

	[Fact]
	public void Build_WhitespaceSchema_ShouldThrowInvalidOperationException()
	{
		var act = () => SearchIndexSchemaBuilder.Build("   ", _localizerMock.Object);

		act.Should().Throw<InvalidOperationException>();
	}

	[Fact]
	public void Build_MissingName_ShouldThrowInvalidOperationException()
	{
		const string json = """
        {
            "vectorSearch": {
                "algorithms": [{ "name": "alg" }],
                "profiles":   [{ "name": "prof" }]
            },
            "fields": [{ "dimensions": 1536 }]
        }
        """;

		var act = () => SearchIndexSchemaBuilder.Build(json, _localizerMock.Object);

		act.Should().Throw<InvalidOperationException>();
	}

	[Fact]
	public void Build_MissingVectorSearch_ShouldThrowInvalidOperationException()
	{
		const string json = """
        {
            "name": "idx",
            "fields": [{ "dimensions": 1536 }]
        }
        """;

		var act = () => SearchIndexSchemaBuilder.Build(json, _localizerMock.Object);

		act.Should().Throw<InvalidOperationException>();
	}

	[Fact]
	public void Build_MissingAlgorithmName_ShouldThrowInvalidOperationException()
	{
		const string json = """
        {
            "name": "idx",
            "vectorSearch": {
                "algorithms": [],
                "profiles":   [{ "name": "prof" }]
            },
            "fields": [{ "dimensions": 1536 }]
        }
        """;

		var act = () => SearchIndexSchemaBuilder.Build(json, _localizerMock.Object);

		act.Should().Throw<InvalidOperationException>();
	}

	[Fact]
	public void Build_MissingProfileName_ShouldThrowInvalidOperationException()
	{
		const string json = """
        {
            "name": "idx",
            "vectorSearch": {
                "algorithms": [{ "name": "alg" }],
                "profiles":   []
            },
            "fields": [{ "dimensions": 1536 }]
        }
        """;

		var act = () => SearchIndexSchemaBuilder.Build(json, _localizerMock.Object);

		act.Should().Throw<InvalidOperationException>();
	}

	[Fact]
	public void Build_MissingDimensions_ShouldThrowInvalidOperationException()
	{
		const string json = """
        {
            "name": "idx",
            "vectorSearch": {
                "algorithms": [{ "name": "alg" }],
                "profiles":   [{ "name": "prof" }]
            },
            "fields": [{ "name": "contentVector", "type": "Collection(Edm.Single)" }]
        }
        """;

		var act = () => SearchIndexSchemaBuilder.Build(json, _localizerMock.Object);

		act.Should().Throw<InvalidOperationException>();
	}

	[Fact]
	public void Build_NoFieldsSection_ShouldThrowInvalidOperationException()
	{
		const string json = """
        {
            "name": "idx",
            "vectorSearch": {
                "algorithms": [{ "name": "alg" }],
                "profiles":   [{ "name": "prof" }]
            }
        }
        """;

		var act = () => SearchIndexSchemaBuilder.Build(json, _localizerMock.Object);

		act.Should().Throw<InvalidOperationException>();
	}
}
