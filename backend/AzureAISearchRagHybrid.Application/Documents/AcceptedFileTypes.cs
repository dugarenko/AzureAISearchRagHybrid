namespace AzureAISearchRagHybrid.Application.Documents;

/// <summary>
/// Rejestr typów plików dopuszczonych do przesłania.
/// Aby dodać obsługę nowego formatu, należy odkomentować wpis
/// i zaimplementować odpowiedni ekstraktor treści w warstwie Infrastructure.
/// </summary>
public static class AcceptedFileTypes
{
	public static readonly IReadOnlyDictionary<string, string> Supported =
		new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
		{
			["text/plain"] = ".txt",
			// ["application/pdf"] = ".pdf",   // TODO: requires PDF parser
			// ["application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"] = ".xlsx", // TODO: requires Excel parser
		};

	public const int MaxFileSizeBytes = 5 * 1024 * 1024; // 5 MB

	public static bool IsSupported(string contentType) =>
		Supported.ContainsKey(contentType);
}
