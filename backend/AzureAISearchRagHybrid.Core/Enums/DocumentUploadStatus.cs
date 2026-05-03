namespace AzureAISearchRagHybrid.Core.Enums;

/// <summary>
/// Status przesłanego przez użytkownika dokumentu oczekującego na recenzję i indeksowanie.
/// </summary>
public enum DocumentUploadStatus
{
	/// <summary>Dokument oczekuje na recenzję administratora.</summary>
	AwaitingReview = 0,
	/// <summary>Dokument zaakceptowany i przekazany do indeksowania.</summary>
	Approved = 1,
	/// <summary>Dokument odrzucony przez administratora.</summary>
	Rejected = 2,
	/// <summary>Trwa indeksowanie dokumentu.</summary>
	Indexing = 3,
	/// <summary>Dokument został pomyślnie zaindeksowany.</summary>
	Indexed = 4,
	/// <summary>Indeksowanie dokumentu zakończyło się błędem.</summary>
	IndexFailed = 5
}
