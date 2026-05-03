namespace AzureAISearchRagHybrid.Application.Admin.PromptTemplates.DTOs;

/// <summary>
/// DTO szablonu promptu systemowego używanego w cyklu RAG.
/// </summary>
public record PromptTemplateDto
{
	public int Id { get; init; }
	public string Name { get; init; } = string.Empty;
	public string? Description { get; init; }
	public string SystemPrompt { get; init; } = string.Empty;
	public string ContextTemplate { get; init; } = string.Empty;
	public bool IsDefault { get; init; }
	public bool IsActive { get; init; }
	public DateTime CreatedAt { get; init; }
	public DateTime? ModifiedAt { get; init; }
}
