using AzureAISearchRagHybrid.Infrastructure.Search;
using FluentAssertions;

namespace AzureAISearchRagHybrid.Tests.Unit.Infrastructure.Search;

public partial class SearchIndexSchemaBuilderTests
{
	[Fact]
	public void Build_ValidSchema_ShouldReturnSearchIndexWithCorrectName()
	{
		var index = SearchIndexSchemaBuilder.Build(ValidSchema(indexName: "rag-index"), _localizerMock.Object);

		index.Name.Should().Be("rag-index");
	}

	[Fact]
	public void Build_ValidSchema_ShouldContainAllStandardFields()
	{
		var index = SearchIndexSchemaBuilder.Build(ValidSchema(), _localizerMock.Object);

		var fieldNames = index.Fields.Select(f => f.Name).ToList();
		fieldNames.Should().Contain(new[]
		{
			"id", "sourceDocumentId", "title", "content",
			"contentVector", "category", "sourceType",
			"language", "tags", "chunkIndex", "updatedAt", "isActive"
		});
	}

	[Fact]
	public void Build_ValidSchema_ShouldConfigureVectorSearch()
	{
		var index = SearchIndexSchemaBuilder.Build(
			ValidSchema(algorithmName: "my-hnsw", profileName: "my-profile"),
			_localizerMock.Object);

		index.VectorSearch.Should().NotBeNull();
		index.VectorSearch.Algorithms.Should().ContainSingle(a => a.Name == "my-hnsw");
		index.VectorSearch.Profiles.Should().ContainSingle(p => p.Name == "my-profile");
	}

	[Fact]
	public void Build_ValidSchema_ShouldUseCorrectVectorDimensions()
	{
		var index = SearchIndexSchemaBuilder.Build(ValidSchema(dimensions: 3072), _localizerMock.Object);

		var vectorField = index.Fields.Single(f => f.Name == "contentVector");

		vectorField.VectorSearchDimensions.Should().Be(3072);
	}
}
