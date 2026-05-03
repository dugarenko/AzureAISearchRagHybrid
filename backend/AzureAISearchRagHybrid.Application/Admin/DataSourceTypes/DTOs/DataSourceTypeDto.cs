namespace AzureAISearchRagHybrid.Application.Admin.DataSourceTypes.DTOs;

/// <summary>
/// DTO typu źródła danych.
/// </summary>
public record DataSourceTypeDto
{
	public int Id { get; init; }
	public string Name { get; init; } = string.Empty;
	public string DisplayName { get; init; } = string.Empty;
	public string? Description { get; init; }
	public bool IsActive { get; init; }
	public int SortOrder { get; init; }
}
