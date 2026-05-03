using AzureAISearchRagHybrid.Tests.Integration.Common;
using FluentAssertions;

namespace AzureAISearchRagHybrid.Tests.Integration.Repositories;

public sealed partial class ImportJobRepositoryTests : RepositoryTestBase
{
	[Fact]
	public async Task GetByIdAsync_NonExistingId_ReturnsNull()
	{
		var result = await _repo.GetByIdAsync(int.MaxValue);

		result.Should().BeNull();
	}
}
