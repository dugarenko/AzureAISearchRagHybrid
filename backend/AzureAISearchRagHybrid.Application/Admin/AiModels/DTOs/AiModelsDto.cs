namespace AzureAISearchRagHybrid.Application.Admin.AiModels.DTOs;

/// <summary>
/// Uproszczone DTO modelu AI do użycia na liśtach rozwijanych.
/// </summary>
public record AiModelItemDto
{
	public int Id { get; init; }
	public string Name { get; init; } = string.Empty;
}

/// <summary>
/// DTO typu modelu AI wraz z listą przypisanych modeli.
/// </summary>
public record AiModelTypeDto
{
	public int Id { get; init; }
	public string TypeName { get; init; } = string.Empty;
	public IReadOnlyList<AiModelItemDto> Models { get; init; } = [];
}

public record AiModelsDto
{
	public IReadOnlyList<AiModelTypeDto> Types { get; init; } = [];
}
