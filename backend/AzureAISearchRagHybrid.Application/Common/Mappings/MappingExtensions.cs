using AzureAISearchRagHybrid.Application.Admin.Diagnostics.DTOs;
using AzureAISearchRagHybrid.Application.Chat.DTOs;
using AzureAISearchRagHybrid.Core.Models;

namespace AzureAISearchRagHybrid.Application.Common.Mappings;

/// <summary>
/// Metody rozszerzające do przypadków mapowania nieobsługiwanych przez Mapperly
/// (ródła niebędące encjami lub zawierające złożoną logikę obliczeniową).
/// Mapowania encja→DTO korzystają bezpośrednio z wygenerowanych klas mapperów.
/// </summary>
public static class MappingExtensions
{
	/// <summary>
	/// Mapuje wynik wyszukiwania na <see cref="MessageSourceDto"/>.
	/// Ręczne mapowanie zachowane ze względu na obcięcie fragmentu treści do 500 znaków.
	/// </summary>
	public static MessageSourceDto ToDto(this SearchDocument doc)
		=> MessageSourceDto.FromSearchDocument(doc);

	/// <summary>
	/// Maps a DiagnosticsResult to DiagnosticsDto.
	/// Kept manual because it contains computed status/health logic.
	/// </summary>
	public static DiagnosticsDto ToDto(this DiagnosticsResult result)
		=> DiagnosticsDto.FromResult(result);
}
