namespace AzureAISearchRagHybrid.Application.Admin.ApplicationSettings.DTOs;

/// <summary>
/// DTO pojedynczego ustawienia aplikacji w formacie klucz–wartość.
/// </summary>
public record ApplicationSettingDto
{
	public int Id { get; init; }
	public string Key { get; init; } = string.Empty;
	public string Value { get; init; } = string.Empty;

	/// <summary>Typ wartości jako string — decyduje o kontrolce UI i walidacji (String|Boolean|Integer|Select).</summary>
	public string ValueType { get; init; } = "String";

	public string? Description { get; init; }
	public DateTime? ModifiedAt { get; init; }
	public string? ModifiedBy { get; init; }
}
