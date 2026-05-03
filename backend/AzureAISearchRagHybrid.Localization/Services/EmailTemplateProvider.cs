using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.Extensions.Localization;

namespace AzureAISearchRagHybrid.Localization.Services;

/// <summary>
/// Implementacja <see cref="IEmailTemplateProvider"/> ładująca zlokalizowane szablony HTML
/// e-maili z zasobów projektu.
/// </summary>
public sealed class EmailTemplateProvider : IEmailTemplateProvider
{
	private readonly IStringLocalizer<FileResources> _localizer;

	/// <summary>
	/// Inicjalizuje nową instancję klasy <see cref="EmailTemplateProvider"/>.
	/// </summary>
	/// <param name="localizer">Lokalizator zasobów plików HTML.</param>
	public EmailTemplateProvider(IStringLocalizer<FileResources> localizer)
	{
		_localizer = localizer;
	}

	/// <inheritdoc/>
	public async Task<string> GetActivationEmailBodyAsync(
		string fullName,
		string activationUrl,
		int expiryHours,
		CancellationToken cancellationToken = default)
	{
		string template = _localizer[nameof(FileResources.ActivationEmail)];

		return template
			.Replace("{{FullName}}", fullName)
			.Replace("{{ActivationUrl}}", activationUrl)
			.Replace("{{ExpiryHours}}", expiryHours.ToString());
	}
}
