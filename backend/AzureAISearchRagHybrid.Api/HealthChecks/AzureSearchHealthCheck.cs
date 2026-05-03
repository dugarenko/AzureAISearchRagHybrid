using AzureAISearchRagHybrid.Core.Interfaces.Services;
using AzureAISearchRagHybrid.Core.Models;
using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Localization;

namespace AzureAISearchRagHybrid.Api.HealthChecks;

/// <summary>
/// Sprawdzenie kondycji usługi Azure AI Search.
/// Weryfikuje dostępność i stan komponentu wyszukiwania poprzez serwis diagnostyczny.
/// </summary>
public class AzureSearchHealthCheck(
	IDiagnosticsService diagnosticsService,
	IStringLocalizer<ApiMessages> localizer) : IHealthCheck
{
	private const string SearchComponentName = "Search";

	/// <summary>
	/// Wykonuje sprawdzenie kondycji usługi Azure Search.
	/// </summary>
	/// <param name="context">Kontekst sprawdzenia kondycji zawierający konfigurację i metadane.</param>
	/// <param name="cancellationToken">Token anulowania operacji.</param>
	/// <returns>Wynik sprawdzenia kondycji: <c>Healthy</c>, <c>Degraded</c> lub <c>Unhealthy</c>.</returns>
	public async Task<HealthCheckResult> CheckHealthAsync(
		HealthCheckContext context,
		CancellationToken cancellationToken = default)
	{
		try
		{
			var result = await diagnosticsService.GetDiagnosticsAsync(cancellationToken);

			if (result.IsFailure)
			{
				return HealthCheckResult.Unhealthy(
					description: result.Error.Message);
			}

			var searchComponent = result.Value.Components
				.FirstOrDefault(c => c.Name.Contains(SearchComponentName, StringComparison.OrdinalIgnoreCase));

			if (searchComponent is null)
			{
				return HealthCheckResult.Degraded(
					description: localizer[nameof(ApiMessages.Health_SearchStatusUnknown)].Value);
			}

			var data = new Dictionary<string, object>
			{
				["component"] = searchComponent.Name,
				["latencyMs"] = searchComponent.LatencyMs ?? 0,
				["checkedAt"] = searchComponent.CheckedAt
			};

			return searchComponent.Status switch
			{
				ComponentStatus.Healthy => HealthCheckResult.Healthy(
					description: localizer[nameof(ApiMessages.Health_SearchHealthy)].Value,
					data: data),

				ComponentStatus.Degraded => HealthCheckResult.Degraded(
					description: searchComponent.Message ?? localizer[nameof(ApiMessages.Health_SearchDegraded)].Value,
					data: data),

				_ => HealthCheckResult.Unhealthy(
					description: searchComponent.Message ?? localizer[nameof(ApiMessages.Health_SearchUnhealthy)].Value,
					data: data)
			};
		}
		catch (Exception ex)
		{
			return HealthCheckResult.Unhealthy(
				description: localizer[nameof(ApiMessages.Health_SearchException)].Value,
				exception: ex);
		}
	}
}
