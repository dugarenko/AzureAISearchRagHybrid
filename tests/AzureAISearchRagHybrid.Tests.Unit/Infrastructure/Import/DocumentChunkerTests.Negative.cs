using FluentAssertions;

namespace AzureAISearchRagHybrid.Tests.Unit.Infrastructure.Import;

public partial class DocumentChunkerTests
{
	[Fact]
	public void Chunk_EmptyText_ShouldReturnEmptyList()
	{
		// Arrange
		const string text = "";

		// Act
		var chunks = _chunker.Chunk(text, DefaultSourceDocId, 800, 100);

		// Assert
		chunks.Should().BeEmpty();
	}

	[Fact]
	public void Chunk_WhitespaceOnlyText_ShouldReturnEmptyList()
	{
		// Arrange
		const string text = "   \t\n  ";

		// Act
		var chunks = _chunker.Chunk(text, DefaultSourceDocId, 800, 100);

		// Assert
		chunks.Should().BeEmpty();
	}

	[Fact]
	public void EstimateTokenCount_EmptyText_ShouldReturnZero()
	{
		// Act
		var count = _chunker.EstimateTokenCount("");

		// Assert
		count.Should().Be(0);
	}
}
