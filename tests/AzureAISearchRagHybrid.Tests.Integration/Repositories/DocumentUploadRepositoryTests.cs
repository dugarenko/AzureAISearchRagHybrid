using AzureAISearchRagHybrid.Core.Entities;
using AzureAISearchRagHybrid.Core.Enums;
using AzureAISearchRagHybrid.Infrastructure.Repositories;
using AzureAISearchRagHybrid.Tests.Integration.Common;

namespace AzureAISearchRagHybrid.Tests.Integration.Repositories;

[Collection(nameof(DatabaseCollection))]
public sealed partial class DocumentUploadRepositoryTests : RepositoryTestBase
{
	private readonly DocumentUploadRepository _repo;

	public DocumentUploadRepositoryTests(DatabaseFixture fixture) : base(fixture)
	{
		_repo = new DocumentUploadRepository(Db, Localizer);
	}

	private async Task<User> SeedUserAsync(string email)
	{
		var user = new User
		{
			Email = email,
			PasswordHash = "hash",
			FirstName = "Test",
			LastName = "User",
			IsActive = true,
			CreatedAt = DateTime.UtcNow,
			CreatedBy = "test",
		};
		Db.Users.Add(user);
		await Db.SaveChangesAsync();
		return user;
	}

	private static DocumentUpload NewUpload(int userId, DocumentUploadStatus status = DocumentUploadStatus.AwaitingReview)
	{
		return new DocumentUpload
		{
			UploadedByUserId = userId,
			FileName = "document.pdf",
			FileSizeBytes = 1024,
			ContentType = "application/pdf",
			RawContent = "raw text content",
			Status = (int)status,
			CreatedAt = DateTime.UtcNow,
			CreatedBy = "test",
		};
	}
}
