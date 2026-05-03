using AzureAISearchRagHybrid.Core.Common;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.PromptTemplates.Commands;

/// <summary>
/// Polecenie usunięcia szablonu promptu. Nie można usunąć szablonu domyślnego.
/// </summary>
public sealed record DeletePromptTemplateCommand(int Id) : IRequest<Result>;
