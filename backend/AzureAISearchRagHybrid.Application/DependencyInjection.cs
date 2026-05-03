using AzureAISearchRagHybrid.Application.Common.Behaviors;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace AzureAISearchRagHybrid.Application;

/// <summary>
/// Metody rozszerzające do rejestracji usług warstwy aplikacji w kontenerze DI.
/// </summary>
public static class DependencyInjection
{
	/// <summary>
	/// Rejestruje MediatR (handlery, pipeline behaviors) oraz walidatory FluentValidation
	/// z bieżącego assembly warstwy aplikacji.
	/// </summary>
	public static IServiceCollection AddApplication(this IServiceCollection services)
	{
		services.AddMediatR(cfg =>
		{
			cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly);
			cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
			cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
			cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(PerformanceBehavior<,>));
		});

		services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

		return services;
	}
}
