using AzureAISearchRagHybrid.Core.Models;

namespace AzureAISearchRagHybrid.Application.Chat.DTOs;

/// <summary>
/// DTO reprezentujące pojedyncze źródło (dokument) użyte do wygenerowania odpowiedzi RAG.
/// </summary>
public sealed class MessageSourceDto
{
	public int Id { get; set; }
	public string Title { get; set; } = string.Empty;
	public string Excerpt { get; set; } = string.Empty;
	public double Score { get; set; }
	public string SourceType { get; set; } = string.Empty;
	public string? Category { get; set; }
	public string? Language { get; set; }

	/// <summary>
	/// Manual mapping from search result — kept because of excerpt truncation logic.
	/// </summary>
	public static MessageSourceDto FromSearchDocument(SearchDocument doc) => new()
	{
		Title = doc.Title,
		Excerpt = doc.Content.Length > 500 ? doc.Content[..500] + "..." : doc.Content,
		Score = doc.Score ?? 0,
		SourceType = doc.SourceType ?? string.Empty,
		Category = doc.Category,
		Language = doc.Language
	};
}
