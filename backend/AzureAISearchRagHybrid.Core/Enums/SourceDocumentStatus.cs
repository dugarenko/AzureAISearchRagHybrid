namespace AzureAISearchRagHybrid.Core.Enums;

/// <summary>
/// Status dokumentu źródłowego w procesie indeksowania.
/// </summary>
public enum SourceDocumentStatus
{
	/// <summary>Oczekuje na zaindeksowanie.</summary>
	Pending = 0,
	/// <summary>Trwa indeksowanie.</summary>
	Indexing = 1,
	/// <summary>Dokument został pomyślnie zaindeksowany.</summary>
	Indexed = 2,
	/// <summary>Indeksowanie zakończyło się błędem.</summary>
	Failed = 3,
	/// <summary>Treść dokumentu zmieniła się — wymagane ponowne indeksowanie.</summary>
	Outdated = 4
}
