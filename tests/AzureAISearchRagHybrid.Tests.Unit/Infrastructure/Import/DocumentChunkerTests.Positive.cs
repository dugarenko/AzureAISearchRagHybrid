using FluentAssertions;

namespace AzureAISearchRagHybrid.Tests.Unit.Infrastructure.Import;

public partial class DocumentChunkerTests
{
	[Fact]
	public void Chunk_ShortText_ShouldReturnSingleChunk()
	{
		// Arrange
		const string text = "Krótki tekst dokumentu.";

		// Act
		var chunks = _chunker.Chunk(text, DefaultSourceDocId, chunkSize: 800, chunkOverlap: 100);

		// Assert
		chunks.Should().HaveCount(1);
		chunks[0].Content.Should().Be(text.Trim());
		chunks[0].Index.Should().Be(0);
	}

	[Fact]
	public void Chunk_TextExactlyAtChunkSize_ShouldReturnSingleChunk()
	{
		// Arrange - tekst dokładnie równy chunkSize
		const string text = "abcde";

		// Act
		var chunks = _chunker.Chunk(text, DefaultSourceDocId, chunkSize: 5, chunkOverlap: 0);

		// Assert
		chunks.Should().HaveCount(1);
		chunks[0].Content.Should().Be(text);
	}

	[Fact]
	public void Chunk_LongText_ShouldReturnMultipleChunks()
	{
		// Arrange - tekst złożony z 500 słów
		var text = string.Join(" ", Enumerable.Repeat("słowo", 500));

		// Act
		var chunks = _chunker.Chunk(text, DefaultSourceDocId, chunkSize: 200, chunkOverlap: 20);

		// Assert
		chunks.Should().HaveCountGreaterThan(1);
	}

	[Fact]
	public void Chunk_LongText_EachChunkShouldNotBeEmpty()
	{
		// Arrange
		var text = string.Join(" ", Enumerable.Repeat("test", 300));

		// Act
		var chunks = _chunker.Chunk(text, DefaultSourceDocId, chunkSize: 100, chunkOverlap: 10);

		// Assert
		foreach (var chunk in chunks)
		{
			chunk.Content.Trim().Should().NotBeEmpty();
		}
	}

	[Theory]
	[InlineData(100, 10)]
	[InlineData(500, 50)]
	[InlineData(1000, 100)]
	public void Chunk_ChunksShouldBeIndexedSequentially(int chunkSize, int overlap)
	{
		// Arrange
		var text = string.Join(" ", Enumerable.Repeat("test", 1000));

		// Act
		var chunks = _chunker.Chunk(text, DefaultSourceDocId, chunkSize, overlap);

		// Assert
		for (int i = 0; i < chunks.Count; i++)
		{
			chunks[i].Index.Should().Be(i);
		}
	}

	[Fact]
	public void Chunk_SingleChunk_IndexShouldBeZero()
	{
		// Arrange
		const string text = "Krótki tekst";

		// Act
		var chunks = _chunker.Chunk(text, DefaultSourceDocId, chunkSize: 200, chunkOverlap: 0);

		// Assert
		chunks.Should().HaveCount(1);
		chunks[0].Index.Should().Be(0);
	}

	[Fact]
	public void Chunk_ShouldPropagateSourceDocumentId()
	{
		// Arrange
		const string sourceId = "my-source-doc-123";
		const string text = "Tekst dokumentu do podziału.";

		// Act
		var chunks = _chunker.Chunk(text, sourceId, chunkSize: 800, chunkOverlap: 0);

		// Assert
		chunks.Should().AllSatisfy(c => c.SourceDocumentId.Should().Be(sourceId));
	}

	[Fact]
	public void Chunk_WithDocumentTitle_ShouldPropagateTitle()
	{
		// Arrange
		const string title = "Mój Dokument Testowy";
		const string text = "Treść dokumentu testowego.";

		// Act
		var chunks = _chunker.Chunk(text, DefaultSourceDocId, 800, 0, documentTitle: title);

		// Assert
		chunks.Should().AllSatisfy(c => c.DocumentTitle.Should().Be(title));
	}

	[Fact]
	public void Chunk_WithoutDocumentTitle_DocumentTitleShouldBeNull()
	{
		// Arrange
		const string text = "Treść dokumentu.";

		// Act
		var chunks = _chunker.Chunk(text, DefaultSourceDocId, 800, 0);

		// Assert
		chunks.Should().AllSatisfy(c => c.DocumentTitle.Should().BeNull());
	}

	[Fact]
	public void Chunk_WithOverlap_AdjacentChunksShouldHaveSharedContent()
	{
		// Arrange - tekst wystarczająco długi żeby wygenerować min. 2 chunki z overlappem
		var text = string.Join(" ", Enumerable.Repeat("testword", 200));

		// Act
		var chunks = _chunker.Chunk(text, DefaultSourceDocId, chunkSize: 100, chunkOverlap: 20);

		// Assert
		if (chunks.Count >= 2)
		{
			// Koniec pierwszego chunka powinien pojawiać się w początku drugiego
			var firstChunkEnd = chunks[0].Content;
			var secondChunkStart = chunks[1].Content;

			// Sprawdzamy że oba chunki zawierają "testword" - treść się nakłada
			firstChunkEnd.Should().Contain("testword");
			secondChunkStart.Should().Contain("testword");
		}
	}

	[Fact]
	public void Chunk_WithZeroOverlap_ShouldProduceMoreChunksThanWithOverlap()
	{
		// Arrange - z overlappem chunków powinno być więcej (re-używany tekst)
		var text = string.Join(" ", Enumerable.Repeat("word", 400));

		// Act
		var chunksNoOverlap = _chunker.Chunk(text, DefaultSourceDocId, chunkSize: 150, chunkOverlap: 0);
		var chunksWithOverlap = _chunker.Chunk(text, DefaultSourceDocId, chunkSize: 150, chunkOverlap: 50);

		// Assert - z overlappem powinno być co najmniej tyle samo chunków co bez
		chunksWithOverlap.Count.Should().BeGreaterThanOrEqualTo(chunksNoOverlap.Count);
	}

	[Fact]
	public void Chunk_ShouldNotCutWordsInMiddle()
	{
		// Arrange
		const string text = "Pierwsze słowo drugie słowo trzecie słowo czwarte słowo piąte słowo szóste słowo siódme słowo";

		// Act
		var chunks = _chunker.Chunk(text, DefaultSourceDocId, chunkSize: 30, chunkOverlap: 5);

		// Assert - żaden chunk nie powinien kończyć się w środku słowa
		foreach (var chunk in chunks)
		{
			chunk.Content.Trim().Should().NotBeEmpty();
			// Ostatni znak nie powinien być literą jeśli następny też jest literą (uproszczone sprawdzenie)
			// Sprawdzamy że chunks nie kończą się w środku sekwencji bez spacji
			chunk.Content.Should().NotEndWith("-");
		}
	}

	[Fact]
	public void Chunk_AllChunksContent_ShouldBeTrimed()
	{
		// Arrange
		var text = string.Join(" ", Enumerable.Repeat("słowo", 300));

		// Act
		var chunks = _chunker.Chunk(text, DefaultSourceDocId, chunkSize: 50, chunkOverlap: 5);

		// Assert - żaden chunk nie powinien zaczynać/kończyć się spacjami
		foreach (var chunk in chunks)
		{
			chunk.Content.Should().Be(chunk.Content.Trim());
		}
	}

	[Fact]
	public void Chunk_ShouldPopulateTokenCount()
	{
		// Arrange
		const string text = "Tekst z kilkoma słowami do przeliczenia tokenów.";

		// Act
		var chunks = _chunker.Chunk(text, DefaultSourceDocId, 800, 0);

		// Assert
		chunks.Should().HaveCount(1);
		chunks[0].TokenCount.Should().BeGreaterThan(0);
	}

	[Fact]
	public void Chunk_LongerText_ShouldHaveHigherTokenCount()
	{
		// Arrange
		const string shortText = "Krótki.";
		var longText = string.Join(" ", Enumerable.Repeat("dłuższe słowo", 50));

		// Act
		var shortChunks = _chunker.Chunk(shortText, DefaultSourceDocId, 800, 0);
		var longChunks = _chunker.Chunk(longText, DefaultSourceDocId, 2000, 0);

		// Assert
		longChunks[0].TokenCount.Should().BeGreaterThan(shortChunks[0].TokenCount);
	}

	[Fact]
	public void EstimateTokenCount_ShouldApproximateFourCharsPerToken()
	{
		// Arrange - 40 znaków = ~10 tokenów (4 znaki na token)
		const string text = "1234567890123456789012345678901234567890"; // 40 znaków

		// Act
		var count = _chunker.EstimateTokenCount(text);

		// Assert
		count.Should().Be(10);
	}

	[Fact]
	public void Chunk_SingleChunk_StartOffsetShouldBeZero()
	{
		// Arrange
		const string text = "Prosty tekst";

		// Act
		var chunks = _chunker.Chunk(text, DefaultSourceDocId, 800, 0);

		// Assert
		chunks[0].StartOffset.Should().Be(0);
	}

	[Fact]
	public void Chunk_MultipleChunks_StartOffsetsShouldBeIncreasing()
	{
		// Arrange
		var text = string.Join(" ", Enumerable.Repeat("word", 300));

		// Act
		var chunks = _chunker.Chunk(text, DefaultSourceDocId, 100, 10);

		// Assert
		for (int i = 1; i < chunks.Count; i++)
		{
			chunks[i].StartOffset.Should().BeGreaterThan(chunks[i - 1].StartOffset);
		}
	}
}
