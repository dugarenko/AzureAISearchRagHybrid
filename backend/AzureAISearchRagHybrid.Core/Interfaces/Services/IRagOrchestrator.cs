using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Models;

namespace AzureAISearchRagHybrid.Core.Interfaces.Services;

/// <summary>
/// Orkiestruje pełny potok RAG: osadzanie pytania → pobieranie kontekstu → budowanie promptu → generowanie odpowiedzi.
/// </summary>
public interface IRagOrchestrator
{
	/// <summary>
	/// Przetwarza pytanie użytkownika przez pełny potok RAG i zwraca wygenerową odpowiedź
	/// wraz z dokumentami źródłowymi użytymi jako kontekst ugruntowania.
	/// </summary>
	/// <param name="request">Żądanie RAG zawierające pytanie i parametry potoku.</param>
	/// <param name="cancellationToken">Token anulowania.</param>
	Task<Result<RagResponse>> ProcessQuestionAsync(
		RagRequest request,
		CancellationToken cancellationToken = default);
}
