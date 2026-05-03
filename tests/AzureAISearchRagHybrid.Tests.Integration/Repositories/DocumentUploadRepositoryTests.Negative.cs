using AzureAISearchRagHybrid.Tests.Integration.Common;
using FluentAssertions;

namespace AzureAISearchRagHybrid.Tests.Integration.Repositories;

public sealed partial class DocumentUploadRepositoryTests : RepositoryTestBase
{
	[Fact]
	public async Task GetByIdAsync_NonExistingId_ReturnsNull()
	{
		var result = await _repo.GetByIdAsync(int.MaxValue);

		result.Should().BeNull();
	}

	[Fact]
	public async Task GetBySourceDocumentIdAsync_NonExistingSourceDocument_ReturnsNull()
	{
		var result = await _repo.GetBySourceDocumentIdAsync(int.MaxValue);

		result.Should().BeNull();
	}
}
