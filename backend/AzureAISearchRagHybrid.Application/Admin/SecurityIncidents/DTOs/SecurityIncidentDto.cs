using AzureAISearchRagHybrid.Core.Entities;

namespace AzureAISearchRagHybrid.Application.Admin.SecurityIncidents.DTOs;

/// <summary>
/// Dane incydentu bezpieczeństwa zwracane do panelu admina.
/// </summary>
public sealed class SecurityIncidentDto
{
	public int Id { get; set; }
	public string Type { get; set; } = string.Empty;
	public string Status { get; set; } = string.Empty;
	public int UserId { get; set; }
	public string UserEmail { get; set; } = string.Empty;
	public DateTime DetectedAt { get; set; }
	public string? IpAddress { get; set; }
	public string? Details { get; set; }
	public DateTime? AcknowledgedAt { get; set; }
	public string? AcknowledgedBy { get; set; }
	public DateTime? ResolvedAt { get; set; }
	public string? ResolvedBy { get; set; }
	public string? ResolutionNote { get; set; }

	public static SecurityIncidentDto FromEntity(SecurityIncident e) => new()
	{
		Id = e.Id,
		Type = ((SecurityIncidentType)e.Type).ToString(),
		Status = ((SecurityIncidentStatus)e.Status).ToString(),
		UserId = e.UserId,
		UserEmail = e.UserEmail,
		DetectedAt = e.DetectedAt,
		IpAddress = e.IpAddress,
		Details = e.Details,
		AcknowledgedAt = e.AcknowledgedAt,
		AcknowledgedBy = e.AcknowledgedBy,
		ResolvedAt = e.ResolvedAt,
		ResolvedBy = e.ResolvedBy,
		ResolutionNote = e.ResolutionNote
	};
}
