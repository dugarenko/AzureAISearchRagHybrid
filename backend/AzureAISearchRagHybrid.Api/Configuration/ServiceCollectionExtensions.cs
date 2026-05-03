using AzureAISearchRagHybrid.Api.HealthChecks;
using AzureAISearchRagHybrid.Application;
using AzureAISearchRagHybrid.Infrastructure;
using AzureAISearchRagHybrid.Localization;
using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.Extensions.Localization;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Text;
using System.Text.Json.Serialization;

namespace AzureAISearchRagHybrid.Api.Configuration;

/// <summary>
/// Rozszerzenia <see cref="IServiceCollection"/> grupujące rejestrację wszystkich usług API.
/// Każda metoda prywatna odpowiada za jeden logiczny obszar konfiguracji i jest wywoływana
/// sekwencyjnie przez <see cref="AddServiceConfiguration"/>, co ułatwia nawigację i utrzymanie.
/// </summary>
public static class ServiceCollectionExtensions
{
	/// <summary>
	/// Punkt wejścia – rejestruje wszystkie usługi wymagane przez API w ustalonej kolejności.
	/// Wywołaj tę metodę jako jedyną w <c>Program.cs</c> zamiast rejestrować usługi bezpośrednio.
	/// Konfiguracja Serilog (<c>UseSerilog</c>) rejestrowana jest bezpośrednio w <c>Program.cs</c>
	/// na poziomie <see cref="WebApplicationBuilder"/>, ponieważ wymaga dostępu do <c>builder.Host</c>.
	/// </summary>
	public static IServiceCollection AddServiceConfiguration(
		this IServiceCollection services,
		IConfiguration configuration)
	{
		services.AddApplicationServices(configuration);
		services.AddApiControllers();
		services.AddCorsPolicy(configuration);
		services.AddJwtAuthentication(configuration);
		services.AddAuthorizationPolicies();
		services.AddSwagger();
		services.AddHealthChecksConfiguration(configuration);
		services.AddForwardedHeaders();

		return services;
	}

	/// <summary>
	/// Rejestruje usługi warstw Application i Infrastructure oraz lokalizację.
	/// <list type="bullet">
	///   <item><description><c>AddApplication()</c> – handlery CQRS, walidatory, serwisy domenowe.</description></item>
	///   <item><description><c>AddInfrastructure()</c> – EF Core, Azure AI Search, Azure OpenAI, repozytoria.</description></item>
	///   <item><description><c>AddLocalizationServices()</c> – zasoby tłumaczeń dla komunikatów API.</description></item>
	/// </list>
	/// </summary>
	private static IServiceCollection AddApplicationServices(
		this IServiceCollection services,
		IConfiguration configuration)
	{
		services.AddApplication();
		services.AddInfrastructure(configuration);
		services.AddLocalizationServices();

		return services;
	}

	/// <summary>
	/// Rejestruje kontrolery MVC i konfiguruje serializację JSON.
	/// Enumy są serializowane jako ciągi znaków (np. <c>"Admin"</c> zamiast <c>0</c>),
	/// co poprawia czytelność odpowiedzi API i ułatwia integrację z frontendem.
	/// </summary>
	private static IServiceCollection AddApiControllers(this IServiceCollection services)
	{
		services.AddControllers()
			.AddJsonOptions(options =>
			{
				options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
			});

		return services;
	}

	/// <summary>
	/// Definiuje politykę CORS <c>AllowAngularApps</c> zezwalającą na żądania
	/// z aplikacji Angular (Web.Client i Web.Admin). Dozwolone origins są pobierane
	/// z sekcji <c>Cors:AllowedOrigins</c> w <c>appsettings.json</c>, dzięki czemu
	/// zmiana portów nie wymaga rekompilacji. Wymagane <c>AllowCredentials()</c>
	/// dla obsługi ciasteczek i nagłówków autoryzacyjnych.
	/// </summary>
	private static IServiceCollection AddCorsPolicy(
		this IServiceCollection services,
		IConfiguration configuration)
	{
		var allowedOrigins = configuration
			.GetSection("Cors:AllowedOrigins")
			.Get<string[]>() ?? Array.Empty<string>();

		services.AddCors(options =>
		{
			options.AddPolicy("AllowAngularApps", policy =>
			{
				policy.WithOrigins(allowedOrigins)
					  .AllowAnyHeader()
					  .AllowAnyMethod()
					  .AllowCredentials();
			});
		});

		return services;
	}

	/// <summary>
	/// Konfiguruje uwierzytelnianie JWT Bearer. Sekret, issuer i audience są wymagane –
	/// brak któregokolwiek z nich spowoduje wyjątek przy starcie aplikacji, zanim
	/// przyjmie ona pierwsze żądanie. <c>ClockSkew = TimeSpan.Zero</c> eliminuje
	/// domyślny 5-minutowy margines tolerancji wygaśnięcia tokenu.
	/// Wartości pobierane z sekcji <c>Authentication:Jwt</c> w konfiguracji
	/// (docelowo User Secrets lub Key Vault, nigdy <c>appsettings.json</c>).
	/// </summary>
	private static IServiceCollection AddJwtAuthentication(
		this IServiceCollection services,
		IConfiguration configuration)
	{
		var jwtSecret = configuration["Authentication:Jwt:Secret"]
			?? throw new InvalidOperationException("JWT Secret is not configured.");
		var jwtIssuer = configuration["Authentication:Jwt:Issuer"]
			?? throw new InvalidOperationException("JWT Issuer is not configured.");
		var jwtAudience = configuration["Authentication:Jwt:Audience"]
			?? throw new InvalidOperationException("JWT Audience is not configured.");

		services.AddAuthentication(options =>
		{
			options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
			options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
		})
		.AddJwtBearer(options =>
		{
			options.TokenValidationParameters = new TokenValidationParameters
			{
				ValidateIssuer = true,
				ValidateAudience = true,
				ValidateLifetime = true,
				ValidateIssuerSigningKey = true,
				ValidIssuer = jwtIssuer,
				ValidAudience = jwtAudience,
				IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
				ClockSkew = TimeSpan.Zero
			};
		});

		return services;
	}

	/// <summary>
	/// Definiuje named policies autoryzacyjne oparte na rolach:
	/// <list type="bullet">
	///   <item><description><c>AdminOnly</c> – tylko użytkownicy z rolą <c>Admin</c>; endpointy zarządzania.</description></item>
	///   <item><description><c>UserOrAdmin</c> – użytkownicy z rolą <c>User</c> lub <c>Admin</c>; standardowe endpointy API.</description></item>
	/// </list>
	/// Role są zapisywane w JWT jako claim <c>ClaimTypes.Role</c> podczas logowania.
	/// </summary>
	private static IServiceCollection AddAuthorizationPolicies(this IServiceCollection services)
	{
		services.AddAuthorization(options =>
		{
			options.AddPolicy("AdminOnly", policy =>
				policy.RequireRole("Admin"));

			options.AddPolicy("UserOrAdmin", policy =>
				policy.RequireRole("User", "Admin"));
		});

		return services;
	}

	/// <summary>
	/// Rejestruje Swashbuckle i konfiguruje dokumentację OpenAPI v1.
	/// Dodaje definicję schematu bezpieczeństwa JWT Bearer, dzięki czemu
	/// w UI Swaggera dostępny jest przycisk "Authorize" pozwalający wkleić
	/// token i testować chronione endpointy bezpośrednio z przeglądarki.
	/// Swagger jest udostępniany wyłącznie w środowisku developerskim (patrz <c>Program.cs</c>).
	/// </summary>
	private static IServiceCollection AddSwagger(this IServiceCollection services)
	{
		services.AddEndpointsApiExplorer();
		services.AddSwaggerGen();

		services.AddOptions<SwaggerGenOptions>()
			.Configure<IStringLocalizer<ApiMessages>>((options, localizer) =>
			{
				options.SwaggerDoc("v1", new OpenApiInfo
				{
					Title = "AzureAISearchRagHybrid API",
					Version = "v1",
					Description = localizer[nameof(ApiMessages.Swagger_ApiDescription)].Value
				});

				var jwtSecurityScheme = new OpenApiSecurityScheme
				{
					BearerFormat = "JWT",
					Name = "Authorization",
					In = ParameterLocation.Header,
					Type = SecuritySchemeType.Http,
					Scheme = JwtBearerDefaults.AuthenticationScheme,
					Description = localizer[nameof(ApiMessages.Swagger_JwtBearerDescription)].Value,
					Reference = new OpenApiReference
					{
						Type = ReferenceType.SecurityScheme,
						Id = JwtBearerDefaults.AuthenticationScheme
					}
				};

				options.AddSecurityDefinition(JwtBearerDefaults.AuthenticationScheme, jwtSecurityScheme);
				options.AddSecurityRequirement(new OpenApiSecurityRequirement
				{
					{ jwtSecurityScheme, new List<string>() }
				});
			});

		return services;
	}

	/// <summary>
	/// Rejestruje health checki
	/// <list type="bullet">
	///   <item><description><c>database</c> (tag: <c>db</c>) – weryfikuje połączenie z SQL Server.</description></item>
	///   <item><description><c>azure-search</c> (tag: <c>search</c>) – weryfikuje dostępność Azure AI Search.</description></item>
	/// </list>
	/// Endpoint <c>/health/ready</c> odpytuje tylko checki z tagiem <c>db</c> lub <c>search</c>
	/// i jest przeznaczony dla readiness probe w kontenerach (Kubernetes / Azure Container Apps).
	/// </summary>
	private static IServiceCollection AddHealthChecksConfiguration(
		this IServiceCollection services,
		IConfiguration configuration)
	{
		var connectionString = configuration.GetConnectionString("Default");

		services.AddHealthChecks()
			.AddSqlServer(
				connectionString: connectionString!,
				name: "database",
				tags: new[] { "db", "sql" })
			.AddCheck<AzureSearchHealthCheck>(
				name: "azure-search",
				tags: new[] { "search", "azure" });

		return services;
	}

	/// <summary>
	/// Konfiguruje obsługę nagłówków <c>X-Forwarded-For</c> i <c>X-Forwarded-Proto</c>
	/// przekazywanych przez reverse proxy (nginx, YARP, Azure Front Door).
	/// Wyczyszczenie <c>KnownNetworks</c> i <c>KnownProxies</c> pozwala akceptować
	/// nagłówki z każdego proxy – bezpieczne w środowiskach chmurowych, gdzie
	/// adres proxy nie jest z góry znany. Middleware <c>UseForwardedHeaders()</c>
	/// musi być pierwszym w potoku (wywoływane jako pierwsze w <c>Program.cs</c>).
	/// </summary>
	private static IServiceCollection AddForwardedHeaders(this IServiceCollection services)
	{
		services.Configure<ForwardedHeadersOptions>(options =>
		{
			options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
			options.KnownNetworks.Clear();
			options.KnownProxies.Clear();
		});

		return services;
	}
}
