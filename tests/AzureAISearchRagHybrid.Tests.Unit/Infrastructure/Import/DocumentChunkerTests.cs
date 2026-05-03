using AzureAISearchRagHybrid.Infrastructure.Import;

namespace AzureAISearchRagHybrid.Tests.Unit.Infrastructure.Import;

public partial class DocumentChunkerTests
{
	private readonly DocumentChunker _chunker = new();
	private const string DefaultSourceDocId = "source-doc-1";
}
