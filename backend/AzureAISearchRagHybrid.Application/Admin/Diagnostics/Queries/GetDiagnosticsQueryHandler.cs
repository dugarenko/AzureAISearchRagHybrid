using AzureAISearchRagHybrid.Application.Admin.Diagnostics.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using AzureAISearchRagHybrid.Core.Interfaces.Services;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Admin.Diagnostics.Queries;

/// <summary>
/// Obsługuje zapytanie <see cref="GetDiagnosticsQuery"/>.
/// Deleguje sprawdzenie stanu do <see cref="IDiagnosticsService"/>. Wymaga roli Admin.
/// </summary>
public sealed class GetDiagnosticsQueryHandler
	: IRequestHandler<GetDiagnosticsQuery, Result<DiagnosticsDto>>
{
	private readonly IDiagnosticsService _diagnosticsService;
	private readonly ICurrentUserService _currentUser;

	public GetDiagnosticsQueryHandler(
		IDiagnosticsService diagnosticsService,
		ICurrentUserService currentUser)
	{
		_diagnosticsService = diagnosticsService;
		_currentUser = currentUser;
	}

	public async Task<Result<DiagnosticsDto>> Handle(
		GetDiagnosticsQuery request,
		CancellationToken cancellationToken)
	{
		if (!_currentUser.IsAuthenticated || !_currentUser.IsInRole("Admin"))
			return Result.Failure<DiagnosticsDto>(Error.Forbidden);

		var result = await _diagnosticsService.GetDiagnosticsAsync(cancellationToken);

		if (result.IsFailure)
			return Result.Failure<DiagnosticsDto>(result.Error);

		return Result.Success(DiagnosticsDto.FromResult(result.Value));
	}
}
