using AzureAISearchRagHybrid.Core.Models;

namespace AzureAISearchRagHybrid.Application.Admin.Diagnostics.DTOs;

/// <summary>
/// DTO wyników diagnostyki systemu zawierający ogólny status i stan poszczególnych komponentów.
/// </summary>
public record DiagnosticsDto
{
	public bool IsHealthy { get; init; }
	public string Status { get; init; } = string.Empty;
	public IReadOnlyList<ComponentHealthDto> Components { get; init; } = Array.Empty<ComponentHealthDto>();
	public DateTime CheckedAt { get; init; }

	public static DiagnosticsDto FromResult(DiagnosticsResult result) => new()
	{
		IsHealthy = result.OverallStatus == SystemHealthStatus.Healthy,
		Status = result.OverallStatus.ToString(),
		Components = result.Components
			.Select(ComponentHealthDto.FromModel)
			.ToList(),
		CheckedAt = result.CheckedAt
	};
}

public record ComponentHealthDto
{
	public string Name { get; init; } = string.Empty;
	public bool IsHealthy { get; init; }
	public string? ErrorMessage { get; init; }
	public long ResponseTimeMs { get; init; }

	public static ComponentHealthDto FromModel(ComponentHealth model) => new()
	{
		Name = model.Name,
		IsHealthy = model.Status == ComponentStatus.Healthy,
		ErrorMessage = model.Status != ComponentStatus.Healthy ? model.Message : null,
		ResponseTimeMs = model.LatencyMs.HasValue ? (long)model.LatencyMs.Value : 0L
	};
}
