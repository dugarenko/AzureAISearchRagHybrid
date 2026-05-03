namespace AzureAISearchRagHybrid.Core.Enums;

/// <summary>
/// Status pojedynczego elementu zadania importu.
/// </summary>
public enum ImportJobItemStatus
{
	/// <summary>Oczekuje na przetworzenie.</summary>
	Pending = 0,
	/// <summary>W trakcie przetwarzania.</summary>
	Processing = 1,
	/// <summary>Przetworzony pomyślnie.</summary>
	Completed = 2,
	/// <summary>Przetwarzanie zakończyło się błędem.</summary>
	Failed = 3,
	/// <summary>Pominięty (np. duplikat).</summary>
	Skipped = 4
}
