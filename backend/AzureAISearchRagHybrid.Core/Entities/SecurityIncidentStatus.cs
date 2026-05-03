namespace AzureAISearchRagHybrid.Core.Entities;

/// <summary>
/// Status incydentu bezpieczeństwa.
/// </summary>
public enum SecurityIncidentStatus
{
	/// <summary>Incydent wykryty — oczekuje na reakcję administratora.</summary>
	Active = 1,

	/// <summary>Administrator potwierdził zapoznanie się z incydentem.</summary>
	Acknowledged = 2,

	/// <summary>Incydent został rozwiązany.</summary>
	Resolved = 3
}
