using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Infrastructure.Repositories;
using AzureAISearchRagHybrid.Tests.Integration.Common;

namespace AzureAISearchRagHybrid.Tests.Integration.Repositories;

[Collection(nameof(DatabaseCollection))]
public sealed partial class PromptTemplateRepositoryTests : RepositoryTestBase
{
	private readonly PromptTemplateRepository _repo;

	public PromptTemplateRepositoryTests(DatabaseFixture fixture) : base(fixture)
	{
		_repo = new PromptTemplateRepository(Db, Localizer);
	}

	private static PromptTemplate NewTemplate(
		string name,
		bool isActive = true,
		bool isDefault = false)
	{
		return new PromptTemplate
		{
			Name = name,
			SystemPrompt = $"You are {name}.",
			ContextTemplate = "Context: {context}",
			CreatedBy = "test",
			IsActive = isActive,
			IsDefault = isDefault,
		};
	}
}
