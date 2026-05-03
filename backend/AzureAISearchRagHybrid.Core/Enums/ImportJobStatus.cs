namespace AzureAISearchRagHybrid.Core.Enums;

/// <summary>
/// Status zadania importu dokumentów.
/// </summary>
public enum ImportJobStatus
{
	/// <summary>Zadanie oczekuje w kolejce.</summary>
	Pending = 0,
	/// <summary>Zadanie jest aktualnie wykonywane.</summary>
	Running = 1,
	/// <summary>Zadanie zakończyło się pomyślnie.</summary>
	Completed = 2,
	/// <summary>Zadanie zakończyło się błędem.</summary>
	Failed = 3,
	/// <summary>Zadanie zakończyło się częściowym sukcesem (część elementów nie powiodła się).</summary>
	PartiallyCompleted = 4,
	/// <summary>Zadanie zostało anulowane.</summary>
	Cancelled = 5
}
