namespace AzureAISearchRagHybrid.Infrastructure;

using Azure;
using Azure.AI.OpenAI;
using Azure.Search.Documents.Indexes;
using AzureAISearchRagHybrid.Core.Configuration;
using AzureAISearchRagHybrid.Core.Interfaces.Repositories;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using AzureAISearchRagHybrid.Infrastructure.Configuration;
using AzureAISearchRagHybrid.Infrastructure.Diagnostics;
using AzureAISearchRagHybrid.Infrastructure.Email;
using AzureAISearchRagHybrid.Infrastructure.Import;
using AzureAISearchRagHybrid.Infrastructure.Import.Importers;
using AzureAISearchRagHybrid.Infrastructure.Localization;
using AzureAISearchRagHybrid.Infrastructure.OpenAI;
using AzureAISearchRagHybrid.Infrastructure.Rag;
using AzureAISearchRagHybrid.Infrastructure.Repositories;
using AzureAISearchRagHybrid.Infrastructure.Search;
using AzureAISearchRagHybrid.Infrastructure.Security;
using AzureAISearchRagHybrid.Localization;
using AzureAISearchRagHybrid.Localization.Resources;
using AzureAISearchRagHybrid.Localization.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;

/// <summary>
/// Klasa rozszerzeń rejestrująca wszystkie zależności warstwy infrastruktury
/// w kontenerze wstrzykiwania zależności (DI).
/// </summary>
public static class DependencyInjection
{
	/// <summary>
	/// Rejestruje pełną infrastrukturę aplikacji: bazę danych, klientów Azure,
	/// serwisy, potok importu, zabezpieczenia i repozytoria.
	/// </summary>
	/// <param name="services">Kolekcja serwisów DI.</param>
	/// <param name="configuration">Konfiguracja aplikacji.</param>
	/// <returns>Zaktualizowana kolekcja serwisów DI.</returns>
	public static IServiceCollection AddInfrastructure(
		this IServiceCollection services,
		IConfiguration configuration)
	{
		var errLocalizer = StaticLocalizer.For<ErrorMessages>();

		services.AddDatabase(configuration, errLocalizer);
		services.AddStronglyTypedOptions(configuration);
		services.AddAzureClients();
		services.AddApplicationServices();
		services.AddImportPipeline();
		services.AddSecurity();
		services.AddRepositories();
		services.AddMemoryCache();

		return services;
	}

	// === Database ===
	private static IServiceCollection AddDatabase(
		this IServiceCollection services,
		IConfiguration configuration,
		IStringLocalizer<ErrorMessages> errLocalizer)
	{
		var connString = configuration.GetConnectionString("Default")
			?? throw new InvalidOperationException(errLocalizer[nameof(ErrorMessages.Config_ConnectionStringMissing)]);

		var dbOptions = configuration
			.GetSection(DatabaseOptions.SectionName)
			.Get<DatabaseOptions>()
			?? throw new InvalidOperationException(errLocalizer[nameof(ErrorMessages.Config_SectionMissing), DatabaseOptions.SectionName]);

		services.AddDbContext<AppDbContext>((sp, options) =>
		{
			options.UseSqlServer(connString, sqlOptions =>
			{
				sqlOptions.CommandTimeout(dbOptions.CommandTimeout);
				sqlOptions.EnableRetryOnFailure(
					maxRetryCount: dbOptions.MaxRetryCount,
					maxRetryDelay: TimeSpan.FromSeconds(dbOptions.MaxRetryDelaySeconds),
					errorNumbersToAdd: null);
			});

			if (dbOptions.EnableSensitiveDataLogging)
				options.EnableSensitiveDataLogging();

			if (dbOptions.EnableDetailedErrors)
				options.EnableDetailedErrors();
		});

		return services;
	}

	// === Strongly-typed Options with startup validation ===
	private static IServiceCollection AddStronglyTypedOptions(
		this IServiceCollection services,
		IConfiguration configuration)
	{
		services.AddOptions<AzureOpenAIOptions>()
			.Bind(configuration.GetSection(AzureOpenAIOptions.SectionName))
			.ValidateDataAnnotations()
			.ValidateOnStart();

		services.AddOptions<AzureSearchOptions>()
			.Bind(configuration.GetSection(AzureSearchOptions.SectionName))
			.ValidateDataAnnotations()
			.ValidateOnStart();

		services.AddOptions<DatabaseOptions>()
			.Bind(configuration.GetSection(DatabaseOptions.SectionName))
			.ValidateOnStart();

		services.AddOptions<JwtOptions>()
			.Bind(configuration.GetSection(JwtOptions.SectionName))
			.ValidateDataAnnotations()
			.ValidateOnStart();

		services.AddOptions<EmailOptions>()
			.Bind(configuration.GetSection(EmailOptions.SectionName))
			.ValidateDataAnnotations()
			.ValidateOnStart();

		services.AddOptions<ActivationTokenOptions>()
			.Configure<IOptions<EmailOptions>>(
				(opts, emailOpts) => opts.ExpiryHours = emailOpts.Value.ActivationTokenExpiryHours);

		return services;
	}

	// === Azure Clients (Singleton - thread-safe) ===
	private static IServiceCollection AddAzureClients(this IServiceCollection services)
	{
		services.AddSingleton(sp =>
		{
			var opts = sp.GetRequiredService<IOptions<AzureSearchOptions>>().Value;
			return new SearchIndexClient(new Uri(opts.Endpoint), new AzureKeyCredential(opts.ApiKey));
		});

		services.AddSingleton(sp =>
		{
			var opts = sp.GetRequiredService<IOptions<AzureOpenAIOptions>>().Value;
			return new AzureOpenAIClient(new Uri(opts.Endpoint), new AzureKeyCredential(opts.ApiKey));
		});

		return services;
	}

	// === Application Services ===
	private static IServiceCollection AddApplicationServices(this IServiceCollection services)
	{
		services.AddScoped<ISearchService, AzureSearchService>();
		services.AddScoped<IEmbeddingService, AzureOpenAIEmbeddingService>();
		services.AddScoped<IChatCompletionService, AzureOpenAIChatService>();
		services.AddScoped<IPromptBuilder, RagPromptBuilder>();
		services.AddScoped<IRagOrchestrator, RagOrchestrator>();
		services.AddScoped<IDocumentChunker, DocumentChunker>();
		services.AddScoped<IDiagnosticsService, DiagnosticsService>();
		services.AddScoped<ILogLocalizationService, LogLocalizationService>();

		return services;
	}

	// === Import Pipeline ===
	private static IServiceCollection AddImportPipeline(this IServiceCollection services)
	{
		services.AddScoped<IDocumentImporter, ImportOrchestrator>();
		services.AddScoped<ISourceImporter, ManualDocumentImporter>();
		services.AddScoped<ImporterFactory>();
		services.AddHostedService<ImportJobBackgroundService>();

		return services;
	}

	// === Security ===
	private static IServiceCollection AddSecurity(this IServiceCollection services)
	{
		services.AddScoped<IPasswordHasher, PasswordHasher>();
		services.AddScoped<ITokenService, JwtTokenService>();
		services.AddScoped<IEmailService, SmtpEmailService>();
		services.AddHttpContextAccessor();
		services.AddScoped<ICurrentUserService, CurrentUserService>();

		return services;
	}

	// === Repositories ===
	private static IServiceCollection AddRepositories(this IServiceCollection services)
	{
		services.AddScoped<IUserRepository, UserRepository>();
		services.AddScoped<IConversationRepository, ConversationRepository>();
		services.AddScoped<IDataSourceRepository, DataSourceRepository>();
		services.AddScoped<IImportJobRepository, ImportJobRepository>();
		services.AddScoped<ISourceDocumentRepository, SourceDocumentRepository>();
		services.AddScoped<IPromptTemplateRepository, PromptTemplateRepository>();
		services.AddScoped<IRagSettingsRepository, RagSettingsRepository>();
		services.AddScoped<IAiModelsRepository, AiModelsRepository>();
		services.AddScoped<ISearchIndexRepository, SearchIndexRepository>();
		services.AddScoped<IDataSourceTypeRepository, DataSourceTypeRepository>();
		services.AddScoped<IDocumentUploadRepository, DocumentUploadRepository>();
		services.AddScoped<IApplicationSettingRepository, ApplicationSettingRepository>();
		services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
		services.AddScoped<ISecurityIncidentRepository, SecurityIncidentRepository>();

		return services;
	}
}
