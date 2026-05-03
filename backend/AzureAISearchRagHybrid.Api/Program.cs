using AzureAISearchRagHybrid.Api.Configuration;
using AzureAISearchRagHybrid.Api.Middleware;
using AzureAISearchRagHybrid.Localization.Extensions;
using Serilog;
using Serilog.Events;

// Bootstrap logger – aktywny zanim DI i konfiguracja zostaną załadowane.
// Wyłapuje błędy startu aplikacji (np. brakujące sekrety, błędna konfiguracja).
Log.Logger = new LoggerConfiguration()
	.MinimumLevel.Override("Microsoft", LogEventLevel.Information)
	.Enrich.FromLogContext()
	.WriteTo.Console()
	.CreateBootstrapLogger();

try
{
	Log.Information("Starting AzureAISearchRagHybrid API");

	var builder = WebApplication.CreateBuilder(args);

	// Wczytuje zmienne środowiskowe z prefiksem RAGAPP_ (np. RAGAPP_ConnectionStrings__Default).
	// Prefiks jest obcinany przy mapowaniu na klucze konfiguracji — dzięki temu zmienne
	// różnych projektów na tej samej maszynie nie kolidują ze sobą.
	builder.Configuration.AddEnvironmentVariables("RAGAPP_");

	builder.Host.UseSerilog((context, services, configuration) => configuration
		.ReadFrom.Configuration(context.Configuration)
		.ReadFrom.Services(services));

	// Rejestracja wszystkich usług – szczegóły w ServiceCollectionExtensions.cs
	builder.Services.AddServiceConfiguration(builder.Configuration);

	// =========================================================
	var app = builder.Build();
	// =========================================================

	// === Middleware Pipeline ===
	// WAŻNE: kolejność middleware ma znaczenie – nie zmieniaj bez uzasadnienia.

	// Musi być pierwszy – przepisuje scheme/IP z nagłówków proxy zanim trafią do kolejnych middleware.
	app.UseForwardedHeaders();

	// Swagger dostępny tylko lokalnie – nigdy nie wystawiamy go na produkcji.
	if (app.Environment.IsDevelopment())
	{
		app.UseSwagger();
		app.UseSwaggerUI(c =>
		{
			c.SwaggerEndpoint("/swagger/v1/swagger.json", "AzureAISearchRagHybrid API v1");
			c.RoutePrefix = "swagger";
		});
	}

	if (!app.Environment.IsDevelopment())
	{
		app.UseHttpsRedirection();
	}

	// Nadaje każdemu żądaniu unikalny CorrelationId – propagowany w logach i odpowiedzi.
	app.UseMiddleware<CorrelationIdMiddleware>();
	// Przechwytuje nieobsłużone wyjątki i zwraca ustrukturyzowany ProblemDetails zamiast stosu.
	app.UseMiddleware<ExceptionMiddleware>();

	// Ustawia kulturę żądania na podstawie nagłówka Accept-Language.
	app.UseAppLocalization();

	// Loguje każde żądanie HTTP ze statusem i czasem odpowiedzi.
	app.UseSerilogRequestLogging(options =>
	{
		options.MessageTemplate = "HTTP {RequestMethod} {RequestPath} responded {StatusCode} in {Elapsed:0.0000} ms";
	});

	app.UseCors("AllowAngularApps");

	// UseAuthentication musi być przed UseAuthorization.
	app.UseAuthentication();
	app.UseAuthorization();

	app.MapControllers();

	// /health       – ogólny status procesu (liveness probe)
	// /health/ready – status zależności: baza + Azure AI Search (readiness probe)
	app.MapHealthChecks("/health");
	app.MapHealthChecks("/health/ready", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
	{
		Predicate = check => check.Tags.Contains("db") || check.Tags.Contains("search")
	});

	app.Run();
}
catch (Exception ex) when (ex is not HostAbortedException)
{
	Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
	// Zapewnia że bufor logów zostanie opróżniony przed zakończeniem procesu.
	Log.CloseAndFlush();
}
