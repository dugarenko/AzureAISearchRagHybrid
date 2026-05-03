using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Models;

namespace AzureAISearchRagHybrid.Core.Interfaces.Services;

/// <summary>
/// Dostarcza kontroli zdrowia komponentów oraz informacji diagnostycznych systemu.
/// </summary>
public interface IDiagnosticsService
{
	/// <summary>
	/// Wykonuje wszystkie kontrole zdrowia komponentów i zwraca zagregowany raport diagnostyczny.
	/// </summary>
	Task<Result<DiagnosticsResult>> GetDiagnosticsAsync(CancellationToken cancellationToken = default);

	/// <summary>
	/// Sprawdza stan zdrowia usługi Azure AI Search.
	/// </summary>
	Task<Result<ComponentHealth>> CheckSearchServiceAsync(CancellationToken cancellationToken = default);

	/// <summary>
	/// Sprawdza stan zdrowia usługi Azure OpenAI (osadzanie + czat).
	/// </summary>
	Task<Result<ComponentHealth>> CheckOpenAiServiceAsync(CancellationToken cancellationToken = default);

	/// <summary>
	/// Sprawdza stan połączenia z bazą danych.
	/// </summary>
	Task<Result<ComponentHealth>> CheckDatabaseAsync(CancellationToken cancellationToken = default);
}
