using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Entities;

namespace AzureAISearchRagHybrid.Infrastructure.Import.Importers;

/// <summary>
/// Importer dla ręcznie prześlanych dokumentów (typ źródła: <c>Manual</c>).
/// Jest to implementacja zastrzepcza — dokumenty manualne są dodawane bezpośrednio
/// do tabeli <c>SourceDocuments</c> przez użytkownika i pobierane przez orkiestrator
/// z repozytorium, a nie przez ten importer.
/// </summary>
public class ManualDocumentImporter : ISourceImporter
{
	/// <inheritdoc />
	public string SupportedTypeName => "Manual";

	/// <summary>
	/// Zawsze zwraca pustą listę — dokumenty manualne są już w bazie danych
	/// i zostaną pobrane przez orkiestrator za pośrednictwem repozytorium.
	/// </summary>
	public Task<Result<IReadOnlyList<SourceDocumentData>>> FetchDocumentsAsync(
		DataSource dataSource,
		CancellationToken cancellationToken = default)
	{
		// Manual importer - documents are added directly to SourceDocuments by the user.
		// This importer is a placeholder. The actual documents are already stored in the database
		// and will be picked up by the ImportOrchestrator via SourceDocumentRepository.
		return Task.FromResult(
			Result.Success<IReadOnlyList<SourceDocumentData>>(
				new List<SourceDocumentData>()));
	}
}
