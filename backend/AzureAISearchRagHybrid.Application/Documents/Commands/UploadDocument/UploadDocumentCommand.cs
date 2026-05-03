using AzureAISearchRagHybrid.Application.Documents.DTOs;
using AzureAISearchRagHybrid.Core.Common;
using MediatR;

namespace AzureAISearchRagHybrid.Application.Documents.Commands.UploadDocument;

/// <summary>
/// Polecenie przesłania nowego dokumentu do kolejki recenzji.
/// </summary>
public sealed record UploadDocumentCommand(
	string FileName,
	int FileSizeBytes,
	string ContentType,
	string Content
) : IRequest<Result<DocumentUploadDto>>;
