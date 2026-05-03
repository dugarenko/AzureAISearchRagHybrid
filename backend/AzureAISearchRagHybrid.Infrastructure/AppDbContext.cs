using AzureAISearchRagHybrid.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace AzureAISearchRagHybrid.Infrastructure;

public partial class AppDbContext : DbContext
{
	public AppDbContext(DbContextOptions<AppDbContext> options)
		: base(options)
	{
	}

	public virtual DbSet<AiModel> AiModels { get; set; }

	public virtual DbSet<AiModelType> AiModelTypes { get; set; }

	public virtual DbSet<ApplicationSetting> ApplicationSettings { get; set; }

	public virtual DbSet<Conversation> Conversations { get; set; }

	public virtual DbSet<ConversationMessage> ConversationMessages { get; set; }

	public virtual DbSet<DataSource> DataSources { get; set; }

	public virtual DbSet<DataSourceType> DataSourceTypes { get; set; }

	public virtual DbSet<DocumentUpload> DocumentUploads { get; set; }

	public virtual DbSet<ImportJob> ImportJobs { get; set; }

	public virtual DbSet<ImportJobItem> ImportJobItems { get; set; }

	public virtual DbSet<MessageSource> MessageSources { get; set; }

	public virtual DbSet<PromptTemplate> PromptTemplates { get; set; }

	public virtual DbSet<RagSetting> RagSettings { get; set; }

	public virtual DbSet<RefreshToken> RefreshTokens { get; set; }

	public virtual DbSet<Role> Roles { get; set; }

	public virtual DbSet<SearchIndex> SearchIndexes { get; set; }

	public virtual DbSet<SecurityIncident> SecurityIncidents { get; set; }

	public virtual DbSet<SourceDocument> SourceDocuments { get; set; }

	public virtual DbSet<User> Users { get; set; }

	public virtual DbSet<UserRole> UserRoles { get; set; }

	public virtual DbSet<UserSetting> UserSettings { get; set; }

	public virtual DbSet<VactiveConversation> VactiveConversations { get; set; }

	public virtual DbSet<VimportJobsSummary> VimportJobsSummaries { get; set; }

	public virtual DbSet<VsourceDocumentsSummary> VsourceDocumentsSummaries { get; set; }

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.Entity<AiModel>(entity =>
		{
			entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
			entity.Property(e => e.CreatedBy).HasDefaultValue("system");
			entity.Property(e => e.IsActive).HasDefaultValue(true);

			entity.HasOne(d => d.Type).WithMany(p => p.AiModels)
				.OnDelete(DeleteBehavior.ClientSetNull)
				.HasConstraintName("FK_AiModels_AiModelTypes");
		});

		modelBuilder.Entity<AiModelType>(entity =>
		{
			entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
			entity.Property(e => e.CreatedBy).HasDefaultValue("system");
		});

		modelBuilder.Entity<ApplicationSetting>(entity =>
		{
			entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
			entity.Property(e => e.CreatedBy).HasDefaultValue("system");
			entity.Property(e => e.ValueType).HasDefaultValue("String");
		});

		modelBuilder.Entity<Conversation>(entity =>
		{
			entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
			entity.Property(e => e.CreatedBy).HasDefaultValue("system");

			entity.HasOne(d => d.User).WithMany(p => p.Conversations).OnDelete(DeleteBehavior.ClientSetNull);
		});

		modelBuilder.Entity<ConversationMessage>(entity =>
		{
			entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
			entity.Property(e => e.CreatedBy).HasDefaultValue("system");

			entity.HasOne(d => d.Conversation).WithMany(p => p.ConversationMessages).OnDelete(DeleteBehavior.ClientSetNull);
		});

		modelBuilder.Entity<DataSource>(entity =>
		{
			entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
			entity.Property(e => e.CreatedBy).HasDefaultValue("system");
			entity.Property(e => e.IsActive).HasDefaultValue(true);

			entity.HasOne(d => d.DataSourceType).WithMany(p => p.DataSources)
				.OnDelete(DeleteBehavior.ClientSetNull)
				.HasConstraintName("FK_DataSources_DataSourceTypes");
		});

		modelBuilder.Entity<DataSourceType>(entity =>
		{
			entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
			entity.Property(e => e.CreatedBy).HasDefaultValue("system");
			entity.Property(e => e.IsActive).HasDefaultValue(true);
		});

		modelBuilder.Entity<DocumentUpload>(entity =>
		{
			entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
			entity.Property(e => e.CreatedBy).HasDefaultValue("system");

			entity.HasOne(d => d.SourceDocument).WithMany(p => p.DocumentUploads).HasConstraintName("FK_DocumentUploads_SourceDocuments");

			entity.HasOne(d => d.UploadedByUser).WithMany(p => p.DocumentUploadUploadedByUsers).OnDelete(DeleteBehavior.ClientSetNull);
		});

		modelBuilder.Entity<ImportJob>(entity =>
		{
			entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
			entity.Property(e => e.CreatedBy).HasDefaultValue("system");

			entity.HasOne(d => d.DataSource).WithMany(p => p.ImportJobs).OnDelete(DeleteBehavior.ClientSetNull);
		});

		modelBuilder.Entity<ImportJobItem>(entity =>
		{
			entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
			entity.Property(e => e.CreatedBy).HasDefaultValue("system");

			entity.HasOne(d => d.ImportJob).WithMany(p => p.ImportJobItems).OnDelete(DeleteBehavior.ClientSetNull);
		});

		modelBuilder.Entity<MessageSource>(entity =>
		{
			entity.HasIndex(e => e.SourceDocumentId, "IX_MessageSources_SourceDocumentId").HasFilter("([SourceDocumentId] IS NOT NULL)");

			entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
			entity.Property(e => e.CreatedBy).HasDefaultValue("system");

			entity.HasOne(d => d.ConversationMessage).WithMany(p => p.MessageSources).OnDelete(DeleteBehavior.ClientSetNull);
		});

		modelBuilder.Entity<PromptTemplate>(entity =>
		{
			entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
			entity.Property(e => e.CreatedBy).HasDefaultValue("system");
			entity.Property(e => e.IsActive).HasDefaultValue(true);
		});

		modelBuilder.Entity<RagSetting>(entity =>
		{
			entity.Property(e => e.ChunkOverlap).HasDefaultValue(100);
			entity.Property(e => e.ChunkSize).HasDefaultValue(800);
			entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
			entity.Property(e => e.CreatedBy).HasDefaultValue("system");
			entity.Property(e => e.MaxTokens).HasDefaultValue(2000);
			entity.Property(e => e.Temperature).HasDefaultValueSql("((0.70))");
			entity.Property(e => e.TopK).HasDefaultValue(5);

			entity.HasOne(d => d.ChatModel).WithMany(p => p.RagSettingChatModels)
				.OnDelete(DeleteBehavior.ClientSetNull)
				.HasConstraintName("FK_RagSettings_ChatModel");

			entity.HasOne(d => d.EmbeddingModel).WithMany(p => p.RagSettingEmbeddingModels)
				.OnDelete(DeleteBehavior.ClientSetNull)
				.HasConstraintName("FK_RagSettings_EmbeddingModel");

			entity.HasOne(d => d.SearchIndex).WithMany(p => p.RagSettings)
				.OnDelete(DeleteBehavior.ClientSetNull)
				.HasConstraintName("FK_RagSettings_SearchIndexes");
		});

		modelBuilder.Entity<RefreshToken>(entity =>
		{
			entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
			entity.Property(e => e.CreatedBy).HasDefaultValue("system");

			entity.HasOne(d => d.User).WithMany(p => p.RefreshTokens).HasConstraintName("FK_RefreshTokens_Users");
		});

		modelBuilder.Entity<Role>(entity =>
		{
			entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
			entity.Property(e => e.CreatedBy).HasDefaultValue("system");
		});

		modelBuilder.Entity<SearchIndex>(entity =>
		{
			entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
			entity.Property(e => e.CreatedBy).HasDefaultValue("system");
			entity.Property(e => e.IsActive).HasDefaultValue(true);
		});

		modelBuilder.Entity<SecurityIncident>(entity =>
		{
			entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
			entity.Property(e => e.CreatedBy).HasDefaultValue("system");
			entity.Property(e => e.DetectedAt).HasDefaultValueSql("(getutcdate())");
			entity.Property(e => e.Status).HasDefaultValue(1);

			entity.HasOne(d => d.User).WithMany(p => p.SecurityIncidents)
				.OnDelete(DeleteBehavior.ClientSetNull)
				.HasConstraintName("FK_SecurityIncidents_Users");
		});

		modelBuilder.Entity<SourceDocument>(entity =>
		{
			entity.HasIndex(e => new { e.Status, e.LastIndexedAt }, "IX_SourceDocuments_Status_LastIndexedAt").HasFilter("([IsDeleted]=(0))");

			entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
			entity.Property(e => e.CreatedBy).HasDefaultValue("system");
			entity.Property(e => e.IsActive).HasDefaultValue(true);
			entity.Property(e => e.Language).HasDefaultValue("pl");

			entity.HasOne(d => d.DataSource).WithMany(p => p.SourceDocuments).OnDelete(DeleteBehavior.ClientSetNull);
		});

		modelBuilder.Entity<User>(entity =>
		{
			entity.HasIndex(e => e.ActivationToken, "IX_Users_ActivationToken")
				.IsUnique()
				.HasFilter("([ActivationToken] IS NOT NULL)");

			entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
			entity.Property(e => e.CreatedBy).HasDefaultValue("system");
			entity.Property(e => e.IsActive).HasDefaultValue(true);
		});

		modelBuilder.Entity<UserRole>(entity =>
		{
			entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
			entity.Property(e => e.CreatedBy).HasDefaultValue("system");

			entity.HasOne(d => d.Role).WithMany(p => p.UserRoles).OnDelete(DeleteBehavior.ClientSetNull);

			entity.HasOne(d => d.User).WithMany(p => p.UserRoles).OnDelete(DeleteBehavior.ClientSetNull);
		});

		modelBuilder.Entity<UserSetting>(entity =>
		{
			entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
			entity.Property(e => e.CreatedBy).HasDefaultValue("system");
			entity.Property(e => e.MaxMessagesInView).HasDefaultValue(50);

			entity.HasOne(d => d.User).WithOne(p => p.UserSetting).OnDelete(DeleteBehavior.ClientSetNull);
		});

		modelBuilder.Entity<VactiveConversation>(entity =>
		{
			entity.ToView("VActiveConversations");
		});

		modelBuilder.Entity<VimportJobsSummary>(entity =>
		{
			entity.ToView("VImportJobsSummary");
		});

		modelBuilder.Entity<VsourceDocumentsSummary>(entity =>
		{
			entity.ToView("VSourceDocumentsSummary");
		});

		OnModelCreatingPartial(modelBuilder);
	}

	partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
