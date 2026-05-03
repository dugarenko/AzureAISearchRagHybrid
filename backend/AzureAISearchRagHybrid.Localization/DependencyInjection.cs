using AzureAISearchRagHybrid.Localization.Services;
using Microsoft.Extensions.DependencyInjection;

namespace AzureAISearchRagHybrid.Localization;

/// <summary>
/// Rejestruje usługi lokalizacji w kontenerze DI.
/// </summary>
public static class DependencyInjection
{
	/// <summary>
	/// Dodaje obsługę lokalizacji ASP.NET Core oraz rejestruje
	/// <see cref="IEmailTemplateProvider"/> jako singleton.
	/// </summary>
	public static IServiceCollection AddLocalizationServices(this IServiceCollection services)
	{
		services.AddLocalization();
		services.AddSingleton<IEmailTemplateProvider, EmailTemplateProvider>();
		return services;
	}
}
