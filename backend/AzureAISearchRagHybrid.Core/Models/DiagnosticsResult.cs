namespace AzureAISearchRagHybrid.Core.Models;

/// <summary>
/// Zagregowane informacje o zdrowiu systemu RAG.
/// </summary>
public class DiagnosticsResult
{
	/// <summary>
	/// Ogólny stan zdrowia systemu.
	/// </summary>
	public SystemHealthStatus OverallStatus { get; set; }

	/// <summary>
	/// Znacznik czasu wykonania diagnostyki.
	/// </summary>
	public DateTime CheckedAt { get; set; } = DateTime.UtcNow;

	/// <summary>
	/// Wyniki kontroli zdrowia poszczególnych komponentów.
	/// </summary>
	public IReadOnlyList<ComponentHealth> Components { get; set; } = Array.Empty<ComponentHealth>();

	/// <summary>
	/// Łączna liczba dokumentów zaindeksowanych we wszystkich indeksach.
	/// </summary>
	public long TotalIndexedDocuments { get; set; }

	/// <summary>
	/// Łączna liczba aktywnych konwersacji w systemie.
	/// </summary>
	public long TotalActiveConversations { get; set; }

	/// <summary>
	/// Średnich opóźnień odpowiedzi (ms) zmierzonych w ostatnich żądaniach.
	/// </summary>
	public double AverageResponseLatencyMs { get; set; }

	/// <summary>
	/// Dodatkowe notatki lub ostrzeżenia diagnostyczne.
	/// </summary>
	public IReadOnlyList<string> Notes { get; set; } = Array.Empty<string>();
}

/// <summary>
/// Stan zdrowia pojedynczego komponentu systemu.
/// </summary>
public class ComponentHealth
{
	/// <summary>
	/// Nazwa komponentu (np. "AzureAISearch", "AzureOpenAI", "Database").
	/// </summary>
	public string Name { get; set; } = string.Empty;

	public ComponentStatus Status { get; set; }

	/// <summary>
	/// Opcjonalny komunikat statusu lub opis błędu.
	/// </summary>
	public string? Message { get; set; }

	/// <summary>
	/// Opóźnienie pingu kontroli zdrowia w milisekundach.
	/// </summary>
	public double? LatencyMs { get; set; }

	public DateTime CheckedAt { get; set; } = DateTime.UtcNow;
}

/// <summary>Ogólny stan zdrowia systemu.</summary>
public enum SystemHealthStatus
{
	/// <summary>System działa prawidłowo.</summary>
	Healthy = 0,
	/// <summary>System działa z obniżoną sprawnością.</summary>
	Degraded = 1,
	/// <summary>System jest nieczynny.</summary>
	Unhealthy = 2
}

/// <summary>Stan zdrowia pojedynczego komponentu.</summary>
public enum ComponentStatus
{
	/// <summary>Komponent działa prawidłowo.</summary>
	Healthy = 0,
	/// <summary>Komponent działa z obniżoną sprawnością.</summary>
	Degraded = 1,
	/// <summary>Komponent jest nieczynny.</summary>
	Unhealthy = 2,
	/// <summary>Stan komponentu jest nieznany.</summary>
	Unknown = 3
}
