SET ANSI_NULLS, ANSI_PADDING, ANSI_WARNINGS, ARITHABORT, CONCAT_NULL_YIELDS_NULL, QUOTED_IDENTIFIER ON;
GO
SET NUMERIC_ROUNDABORT OFF;
GO
:setvar DatabaseName "AzureAISearchRagHybrid"
GO
:on error exit
GO
/*
Detect SQLCMD mode and disable script execution if SQLCMD mode is not supported.
To re-enable the script after enabling SQLCMD mode, execute the following:
SET NOEXEC OFF; 
*/
:setvar __IsSqlCmdEnabled "True"
GO
IF N'$(__IsSqlCmdEnabled)' NOT LIKE N'True'
    BEGIN
        PRINT N'SQLCMD mode must be enabled to successfully execute this script.';
        SET NOEXEC ON;
    END


GO
USE [master];


GO

IF (DB_ID(N'$(DatabaseName)') IS NOT NULL) 
BEGIN
    ALTER DATABASE [$(DatabaseName)]
    SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE [$(DatabaseName)];
END

GO
PRINT N'Creating database $(DatabaseName)...'
GO
CREATE DATABASE [$(DatabaseName)] COLLATE Polish_CI_AS
GO
USE [$(DatabaseName)];


GO
IF EXISTS (SELECT 1
           FROM   [master].[dbo].[sysdatabases]
           WHERE  [name] = N'$(DatabaseName)')
    BEGIN
        ALTER DATABASE [$(DatabaseName)]
            SET ANSI_NULLS ON,
                ANSI_PADDING ON,
                ANSI_WARNINGS ON,
                ARITHABORT ON,
                CONCAT_NULL_YIELDS_NULL ON,
                NUMERIC_ROUNDABORT OFF,
                QUOTED_IDENTIFIER ON,
                ANSI_NULL_DEFAULT ON,
                CURSOR_DEFAULT LOCAL,
                RECOVERY FULL,
                CURSOR_CLOSE_ON_COMMIT OFF,
                AUTO_CREATE_STATISTICS ON,
                AUTO_SHRINK OFF,
                AUTO_UPDATE_STATISTICS ON,
                RECURSIVE_TRIGGERS OFF 
            WITH ROLLBACK IMMEDIATE;
    END


GO
IF EXISTS (SELECT 1
           FROM   [master].[dbo].[sysdatabases]
           WHERE  [name] = N'$(DatabaseName)')
    BEGIN
        ALTER DATABASE [$(DatabaseName)]
            SET ALLOW_SNAPSHOT_ISOLATION OFF;
    END


GO
IF EXISTS (SELECT 1
           FROM   [master].[dbo].[sysdatabases]
           WHERE  [name] = N'$(DatabaseName)')
    BEGIN
        ALTER DATABASE [$(DatabaseName)]
            SET READ_COMMITTED_SNAPSHOT OFF 
            WITH ROLLBACK IMMEDIATE;
    END


GO
IF EXISTS (SELECT 1
           FROM   [master].[dbo].[sysdatabases]
           WHERE  [name] = N'$(DatabaseName)')
    BEGIN
        ALTER DATABASE [$(DatabaseName)]
            SET AUTO_UPDATE_STATISTICS_ASYNC OFF,
                PAGE_VERIFY NONE,
                DATE_CORRELATION_OPTIMIZATION OFF,
                DISABLE_BROKER,
                PARAMETERIZATION SIMPLE,
                SUPPLEMENTAL_LOGGING OFF 
            WITH ROLLBACK IMMEDIATE;
    END


GO
IF IS_SRVROLEMEMBER(N'sysadmin') = 1
    BEGIN
        IF EXISTS (SELECT 1
                   FROM   [master].[dbo].[sysdatabases]
                   WHERE  [name] = N'$(DatabaseName)')
            BEGIN
                EXECUTE sp_executesql N'ALTER DATABASE [$(DatabaseName)]
    SET TRUSTWORTHY OFF,
        DB_CHAINING OFF 
    WITH ROLLBACK IMMEDIATE';
            END
    END
ELSE
    BEGIN
        PRINT N'The database settings cannot be modified. You must be a SysAdmin to apply these settings.';
    END


GO
IF IS_SRVROLEMEMBER(N'sysadmin') = 1
    BEGIN
        IF EXISTS (SELECT 1
                   FROM   [master].[dbo].[sysdatabases]
                   WHERE  [name] = N'$(DatabaseName)')
            BEGIN
                EXECUTE sp_executesql N'ALTER DATABASE [$(DatabaseName)]
    SET HONOR_BROKER_PRIORITY OFF 
    WITH ROLLBACK IMMEDIATE';
            END
    END
ELSE
    BEGIN
        PRINT N'The database settings cannot be modified. You must be a SysAdmin to apply these settings.';
    END


GO
ALTER DATABASE [$(DatabaseName)]
    SET TARGET_RECOVERY_TIME = 0 SECONDS 
    WITH ROLLBACK IMMEDIATE;


GO
IF EXISTS (SELECT 1
           FROM   [master].[dbo].[sysdatabases]
           WHERE  [name] = N'$(DatabaseName)')
    BEGIN
        ALTER DATABASE [$(DatabaseName)]
            SET FILESTREAM(NON_TRANSACTED_ACCESS = OFF),
                CONTAINMENT = NONE 
            WITH ROLLBACK IMMEDIATE;
    END


GO
IF EXISTS (SELECT 1
           FROM   [master].[dbo].[sysdatabases]
           WHERE  [name] = N'$(DatabaseName)')
    BEGIN
        ALTER DATABASE [$(DatabaseName)]
            SET AUTO_CREATE_STATISTICS ON(INCREMENTAL = OFF),
                MEMORY_OPTIMIZED_ELEVATE_TO_SNAPSHOT = OFF,
                DELAYED_DURABILITY = DISABLED 
            WITH ROLLBACK IMMEDIATE;
    END


GO
IF EXISTS (SELECT 1
           FROM   [master].[dbo].[sysdatabases]
           WHERE  [name] = N'$(DatabaseName)')
    BEGIN
        ALTER DATABASE [$(DatabaseName)]
            SET QUERY_STORE (QUERY_CAPTURE_MODE = ALL, DATA_FLUSH_INTERVAL_SECONDS = 900, INTERVAL_LENGTH_MINUTES = 60, MAX_PLANS_PER_QUERY = 200, CLEANUP_POLICY = (STALE_QUERY_THRESHOLD_DAYS = 367), MAX_STORAGE_SIZE_MB = 100) 
            WITH ROLLBACK IMMEDIATE;
    END


GO
IF EXISTS (SELECT 1
           FROM   [master].[dbo].[sysdatabases]
           WHERE  [name] = N'$(DatabaseName)')
    BEGIN
        ALTER DATABASE [$(DatabaseName)]
            SET QUERY_STORE = OFF 
            WITH ROLLBACK IMMEDIATE;
    END


GO
IF EXISTS (SELECT 1
           FROM   [master].[dbo].[sysdatabases]
           WHERE  [name] = N'$(DatabaseName)')
    BEGIN
        ALTER DATABASE SCOPED CONFIGURATION SET MAXDOP = 0;
        ALTER DATABASE SCOPED CONFIGURATION FOR SECONDARY SET MAXDOP = PRIMARY;
        ALTER DATABASE SCOPED CONFIGURATION SET LEGACY_CARDINALITY_ESTIMATION = OFF;
        ALTER DATABASE SCOPED CONFIGURATION FOR SECONDARY SET LEGACY_CARDINALITY_ESTIMATION = PRIMARY;
        ALTER DATABASE SCOPED CONFIGURATION SET PARAMETER_SNIFFING = ON;
        ALTER DATABASE SCOPED CONFIGURATION FOR SECONDARY SET PARAMETER_SNIFFING = PRIMARY;
        ALTER DATABASE SCOPED CONFIGURATION SET QUERY_OPTIMIZER_HOTFIXES = OFF;
        ALTER DATABASE SCOPED CONFIGURATION FOR SECONDARY SET QUERY_OPTIMIZER_HOTFIXES = PRIMARY;
    END


GO
IF EXISTS (SELECT 1
           FROM   [master].[dbo].[sysdatabases]
           WHERE  [name] = N'$(DatabaseName)')
    BEGIN
        ALTER DATABASE [$(DatabaseName)]
            SET TEMPORAL_HISTORY_RETENTION ON 
            WITH ROLLBACK IMMEDIATE;
    END


GO
IF fulltextserviceproperty(N'IsFulltextInstalled') = 1
    EXECUTE sp_fulltext_database 'enable';


GO
PRINT N'Creating Schema [audit]...';


GO
CREATE SCHEMA [audit]
    AUTHORIZATION [dbo];


GO
PRINT N'Creating Table [dbo].[SearchIndexes]...';


GO
CREATE TABLE [dbo].[SearchIndexes] (
    [Id]          INT            IDENTITY (1, 1) NOT NULL,
    [CreatedAt]   DATETIME2 (7)  NOT NULL,
    [CreatedBy]   NVARCHAR (256) NOT NULL,
    [ModifiedAt]  DATETIME2 (7)  NULL,
    [ModifiedBy]  NVARCHAR (256) NULL,
    [Name]        NVARCHAR (200) NOT NULL,
    [IsActive]    BIT            NOT NULL,
    [SortOrder]   INT            NOT NULL,
    [IndexSchema] NVARCHAR (MAX) NOT NULL,
    CONSTRAINT [PK_SearchIndexes] PRIMARY KEY CLUSTERED ([Id] ASC)
);


GO
PRINT N'Creating Index [dbo].[SearchIndexes].[UQ_SearchIndexes_Name]...';


GO
CREATE UNIQUE NONCLUSTERED INDEX [UQ_SearchIndexes_Name]
    ON [dbo].[SearchIndexes]([Name] ASC);


GO
PRINT N'Creating Table [dbo].[DocumentUploads]...';


GO
CREATE TABLE [dbo].[DocumentUploads] (
    [Id]               INT             IDENTITY (1, 1) NOT NULL,
    [CreatedAt]        DATETIME2 (7)   NOT NULL,
    [CreatedBy]        NVARCHAR (256)  NOT NULL,
    [ModifiedAt]       DATETIME2 (7)   NULL,
    [ModifiedBy]       NVARCHAR (256)  NULL,
    [UploadedByUserId] INT             NOT NULL,
    [FileName]         NVARCHAR (500)  NOT NULL,
    [FileSizeBytes]    INT             NOT NULL,
    [ContentType]      NVARCHAR (100)  NOT NULL,
    [RawContent]       NVARCHAR (MAX)  NOT NULL,
    [Status]           INT             NOT NULL,
    [RejectionReason]  NVARCHAR (1000) NULL,
    [ReviewedByUserId] INT             NULL,
    [ReviewedAt]       DATETIME2 (7)   NULL,
    [SourceDocumentId] INT             NULL,
    CONSTRAINT [PK_DocumentUploads] PRIMARY KEY CLUSTERED ([Id] ASC)
);


GO
PRINT N'Creating Index [dbo].[DocumentUploads].[IX_DocumentUploads_Status_CreatedAt]...';


GO
CREATE NONCLUSTERED INDEX [IX_DocumentUploads_Status_CreatedAt]
    ON [dbo].[DocumentUploads]([Status] ASC, [CreatedAt] DESC)
    INCLUDE([UploadedByUserId], [FileName], [FileSizeBytes], [ReviewedByUserId], [ReviewedAt]);


GO
PRINT N'Creating Index [dbo].[DocumentUploads].[IX_DocumentUploads_UploadedByUserId_Status]...';


GO
CREATE NONCLUSTERED INDEX [IX_DocumentUploads_UploadedByUserId_Status]
    ON [dbo].[DocumentUploads]([UploadedByUserId] ASC, [Status] ASC)
    INCLUDE([FileName], [FileSizeBytes], [ContentType], [ReviewedAt], [SourceDocumentId], [CreatedAt]);


GO
PRINT N'Creating Table [dbo].[SourceDocuments]...';


GO
CREATE TABLE [dbo].[SourceDocuments] (
    [Id]               INT            IDENTITY (1, 1) NOT NULL,
    [CreatedAt]        DATETIME2 (7)  NOT NULL,
    [CreatedBy]        NVARCHAR (256) NOT NULL,
    [ModifiedAt]       DATETIME2 (7)  NULL,
    [ModifiedBy]       NVARCHAR (256) NULL,
    [DataSourceId]     INT            NOT NULL,
    [ExternalId]       NVARCHAR (500) NOT NULL,
    [Title]            NVARCHAR (500) NOT NULL,
    [ContentHash]      NVARCHAR (64)  NULL,
    [Status]           INT            NOT NULL,
    [Language]         NVARCHAR (10)  NULL,
    [Category]         NVARCHAR (100) NULL,
    [Tags]             NVARCHAR (500) NULL,
    [ChunkCount]       INT            NOT NULL,
    [LastIndexedAt]    DATETIME2 (7)  NULL,
    [IsActive]         BIT            NOT NULL,
    [IsDeleted]        BIT            NOT NULL,
    [UploadedByUserId] INT            NULL,
    CONSTRAINT [PK_SourceDocuments] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [UQ_SourceDocuments_DataSourceId_ExternalId] UNIQUE NONCLUSTERED ([DataSourceId] ASC, [ExternalId] ASC)
);


GO
PRINT N'Creating Index [dbo].[SourceDocuments].[IX_SourceDocuments_DataSourceId_Status]...';


GO
CREATE NONCLUSTERED INDEX [IX_SourceDocuments_DataSourceId_Status]
    ON [dbo].[SourceDocuments]([DataSourceId] ASC, [Status] ASC)
    INCLUDE([ExternalId], [Title], [IsActive], [IsDeleted], [LastIndexedAt], [ChunkCount]);


GO
PRINT N'Creating Index [dbo].[SourceDocuments].[IX_SourceDocuments_DataSourceId_ExternalId]...';


GO
CREATE NONCLUSTERED INDEX [IX_SourceDocuments_DataSourceId_ExternalId]
    ON [dbo].[SourceDocuments]([DataSourceId] ASC, [ExternalId] ASC)
    INCLUDE([Id], [Title], [Status], [ContentHash], [IsDeleted], [LastIndexedAt]);


GO
PRINT N'Creating Index [dbo].[SourceDocuments].[IX_SourceDocuments_Status_LastIndexedAt]...';


GO
CREATE NONCLUSTERED INDEX [IX_SourceDocuments_Status_LastIndexedAt]
    ON [dbo].[SourceDocuments]([Status] ASC, [LastIndexedAt] ASC)
    INCLUDE([DataSourceId], [ExternalId], [Title], [IsActive], [IsDeleted]) WHERE ([IsDeleted]=(0));


GO
PRINT N'Creating Table [dbo].[DataSources]...';


GO
CREATE TABLE [dbo].[DataSources] (
    [Id]                        INT             IDENTITY (1, 1) NOT NULL,
    [CreatedAt]                 DATETIME2 (7)   NOT NULL,
    [CreatedBy]                 NVARCHAR (256)  NOT NULL,
    [ModifiedAt]                DATETIME2 (7)   NULL,
    [ModifiedBy]                NVARCHAR (256)  NULL,
    [Name]                      NVARCHAR (200)  NOT NULL,
    [Description]               NVARCHAR (1000) NULL,
    [ConnectionStringEncrypted] NVARCHAR (MAX)  NULL,
    [Configuration]             NVARCHAR (MAX)  NULL,
    [IsActive]                  BIT             NOT NULL,
    [IsDeleted]                 BIT             NOT NULL,
    [DataSourceTypeId]          INT             NOT NULL,
    CONSTRAINT [PK_DataSources] PRIMARY KEY CLUSTERED ([Id] ASC)
);


GO
PRINT N'Creating Table [dbo].[UserRoles]...';


GO
CREATE TABLE [dbo].[UserRoles] (
    [UserId]    INT            NOT NULL,
    [RoleId]    INT            NOT NULL,
    [CreatedAt] DATETIME2 (7)  NOT NULL,
    [CreatedBy] NVARCHAR (256) NOT NULL,
    CONSTRAINT [PK_UserRoles] PRIMARY KEY CLUSTERED ([UserId] ASC, [RoleId] ASC)
);


GO
PRINT N'Creating Table [dbo].[Users]...';


GO
CREATE TABLE [dbo].[Users] (
    [Id]                       INT            IDENTITY (1, 1) NOT NULL,
    [CreatedAt]                DATETIME2 (7)  NOT NULL,
    [CreatedBy]                NVARCHAR (256) NOT NULL,
    [ModifiedAt]               DATETIME2 (7)  NULL,
    [ModifiedBy]               NVARCHAR (256) NULL,
    [Email]                    NVARCHAR (256) NOT NULL,
    [PasswordHash]             NVARCHAR (512) NOT NULL,
    [FirstName]                NVARCHAR (100) NOT NULL,
    [LastName]                 NVARCHAR (100) NOT NULL,
    [IsActive]                 BIT            NOT NULL,
    [IsDeleted]                BIT            NOT NULL,
    [IsBlocked]                BIT            NOT NULL,
    [ActivationToken]          NVARCHAR (128) NULL,
    [ActivationTokenExpiresAt] DATETIME2 (7)  NULL,
    CONSTRAINT [PK_Users] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [UQ_Users_Email] UNIQUE NONCLUSTERED ([Email] ASC)
);


GO
PRINT N'Creating Index [dbo].[Users].[IX_Users_ActivationToken]...';


GO
CREATE UNIQUE NONCLUSTERED INDEX [IX_Users_ActivationToken]
    ON [dbo].[Users]([ActivationToken] ASC) WHERE ([ActivationToken] IS NOT NULL);


GO
PRINT N'Creating Table [dbo].[Roles]...';


GO
CREATE TABLE [dbo].[Roles] (
    [Id]          INT            IDENTITY (1, 1) NOT NULL,
    [CreatedAt]   DATETIME2 (7)  NOT NULL,
    [CreatedBy]   NVARCHAR (256) NOT NULL,
    [ModifiedAt]  DATETIME2 (7)  NULL,
    [ModifiedBy]  NVARCHAR (256) NULL,
    [Name]        NVARCHAR (50)  NOT NULL,
    [Description] NVARCHAR (200) NULL,
    CONSTRAINT [PK_Roles] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [UQ_Roles_Name] UNIQUE NONCLUSTERED ([Name] ASC)
);


GO
PRINT N'Creating Table [dbo].[RagSettings]...';


GO
CREATE TABLE [dbo].[RagSettings] (
    [Id]               INT            IDENTITY (1, 1) NOT NULL,
    [CreatedAt]        DATETIME2 (7)  NOT NULL,
    [CreatedBy]        NVARCHAR (256) NOT NULL,
    [ModifiedAt]       DATETIME2 (7)  NULL,
    [ModifiedBy]       NVARCHAR (256) NULL,
    [Name]             NVARCHAR (200) NOT NULL,
    [ChunkSize]        INT            NOT NULL,
    [ChunkOverlap]     INT            NOT NULL,
    [TopK]             INT            NOT NULL,
    [Temperature]      DECIMAL (4, 2) NOT NULL,
    [MaxTokens]        INT            NOT NULL,
    [IsDefault]        BIT            NOT NULL,
    [EmbeddingModelId] INT            NOT NULL,
    [ChatModelId]      INT            NOT NULL,
    [SearchIndexId]    INT            NOT NULL,
    CONSTRAINT [PK_RagSettings] PRIMARY KEY CLUSTERED ([Id] ASC)
);


GO
PRINT N'Creating Table [dbo].[PromptTemplates]...';


GO
CREATE TABLE [dbo].[PromptTemplates] (
    [Id]              INT             IDENTITY (1, 1) NOT NULL,
    [CreatedAt]       DATETIME2 (7)   NOT NULL,
    [CreatedBy]       NVARCHAR (256)  NOT NULL,
    [ModifiedAt]      DATETIME2 (7)   NULL,
    [ModifiedBy]      NVARCHAR (256)  NULL,
    [Name]            NVARCHAR (200)  NOT NULL,
    [Description]     NVARCHAR (1000) NULL,
    [SystemPrompt]    NVARCHAR (MAX)  NOT NULL,
    [ContextTemplate] NVARCHAR (MAX)  NOT NULL,
    [IsDefault]       BIT             NOT NULL,
    [IsActive]        BIT             NOT NULL,
    CONSTRAINT [PK_PromptTemplates] PRIMARY KEY CLUSTERED ([Id] ASC)
);


GO
PRINT N'Creating Table [dbo].[ImportJobItems]...';


GO
CREATE TABLE [dbo].[ImportJobItems] (
    [Id]               INT            IDENTITY (1, 1) NOT NULL,
    [CreatedAt]        DATETIME2 (7)  NOT NULL,
    [CreatedBy]        NVARCHAR (256) NOT NULL,
    [ModifiedAt]       DATETIME2 (7)  NULL,
    [ModifiedBy]       NVARCHAR (256) NULL,
    [ImportJobId]      INT            NOT NULL,
    [SourceDocumentId] INT            NULL,
    [ExternalId]       NVARCHAR (500) NOT NULL,
    [Status]           INT            NOT NULL,
    [ErrorMessage]     NVARCHAR (MAX) NULL,
    [ProcessingTimeMs] INT            NULL,
    CONSTRAINT [PK_ImportJobItems] PRIMARY KEY CLUSTERED ([Id] ASC)
);


GO
PRINT N'Creating Index [dbo].[ImportJobItems].[IX_ImportJobItems_ImportJobId_Status]...';


GO
CREATE NONCLUSTERED INDEX [IX_ImportJobItems_ImportJobId_Status]
    ON [dbo].[ImportJobItems]([ImportJobId] ASC, [Status] ASC)
    INCLUDE([SourceDocumentId], [ExternalId], [ErrorMessage], [ProcessingTimeMs], [ModifiedAt]);


GO
PRINT N'Creating Table [dbo].[ImportJobs]...';


GO
CREATE TABLE [dbo].[ImportJobs] (
    [Id]             INT            IDENTITY (1, 1) NOT NULL,
    [CreatedAt]      DATETIME2 (7)  NOT NULL,
    [CreatedBy]      NVARCHAR (256) NOT NULL,
    [ModifiedAt]     DATETIME2 (7)  NULL,
    [ModifiedBy]     NVARCHAR (256) NULL,
    [DataSourceId]   INT            NOT NULL,
    [Status]         INT            NOT NULL,
    [TotalItems]     INT            NOT NULL,
    [ProcessedItems] INT            NOT NULL,
    [FailedItems]    INT            NOT NULL,
    [StartedAt]      DATETIME2 (7)  NULL,
    [CompletedAt]    DATETIME2 (7)  NULL,
    [ErrorMessage]   NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_ImportJobs] PRIMARY KEY CLUSTERED ([Id] ASC)
);


GO
PRINT N'Creating Index [dbo].[ImportJobs].[IX_ImportJobs_DataSourceId_Status_CreatedAt]...';


GO
CREATE NONCLUSTERED INDEX [IX_ImportJobs_DataSourceId_Status_CreatedAt]
    ON [dbo].[ImportJobs]([DataSourceId] ASC, [Status] ASC, [CreatedAt] DESC)
    INCLUDE([TotalItems], [ProcessedItems], [FailedItems], [StartedAt], [CompletedAt]);


GO
PRINT N'Creating Index [dbo].[ImportJobs].[IX_ImportJobs_Status_CreatedAt]...';


GO
CREATE NONCLUSTERED INDEX [IX_ImportJobs_Status_CreatedAt]
    ON [dbo].[ImportJobs]([Status] ASC, [CreatedAt] ASC)
    INCLUDE([DataSourceId], [TotalItems], [ProcessedItems], [FailedItems]);


GO
PRINT N'Creating Table [dbo].[UserSettings]...';


GO
CREATE TABLE [dbo].[UserSettings] (
    [Id]                       INT            IDENTITY (1, 1) NOT NULL,
    [CreatedAt]                DATETIME2 (7)  NOT NULL,
    [CreatedBy]                NVARCHAR (256) NOT NULL,
    [ModifiedAt]               DATETIME2 (7)  NULL,
    [ModifiedBy]               NVARCHAR (256) NULL,
    [UserId]                   INT            NOT NULL,
    [DefaultConversationTitle] NVARCHAR (200) NULL,
    [MaxMessagesInView]        INT            NOT NULL,
    CONSTRAINT [PK_UserSettings] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [UQ_UserSettings_UserId] UNIQUE NONCLUSTERED ([UserId] ASC)
);


GO
PRINT N'Creating Table [dbo].[ApplicationSettings]...';


GO
CREATE TABLE [dbo].[ApplicationSettings] (
    [Id]          INT            IDENTITY (1, 1) NOT NULL,
    [CreatedAt]   DATETIME2 (7)  NOT NULL,
    [CreatedBy]   NVARCHAR (256) NOT NULL,
    [ModifiedAt]  DATETIME2 (7)  NULL,
    [ModifiedBy]  NVARCHAR (256) NULL,
    [Key]         NVARCHAR (100) NOT NULL,
    [Value]       NVARCHAR (500) NOT NULL,
    [ValueType]   NVARCHAR (50)  NOT NULL,
    [Description] NVARCHAR (500) NULL,
    CONSTRAINT [PK_ApplicationSettings] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [UQ_ApplicationSettings_Key] UNIQUE NONCLUSTERED ([Key] ASC)
);


GO
PRINT N'Creating Table [dbo].[DataSourceTypes]...';


GO
CREATE TABLE [dbo].[DataSourceTypes] (
    [Id]          INT            IDENTITY (1, 1) NOT NULL,
    [CreatedAt]   DATETIME2 (7)  NOT NULL,
    [CreatedBy]   NVARCHAR (256) NOT NULL,
    [ModifiedAt]  DATETIME2 (7)  NULL,
    [ModifiedBy]  NVARCHAR (256) NULL,
    [Name]        NVARCHAR (50)  NOT NULL,
    [DisplayName] NVARCHAR (100) NOT NULL,
    [Description] NVARCHAR (500) NULL,
    [IsActive]    BIT            NOT NULL,
    [SortOrder]   INT            NOT NULL,
    CONSTRAINT [PK_DataSourceTypes] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [UQ_DataSourceTypes_Name] UNIQUE NONCLUSTERED ([Name] ASC)
);


GO
PRINT N'Creating Table [dbo].[AiModelTypes]...';


GO
CREATE TABLE [dbo].[AiModelTypes] (
    [Id]         INT            IDENTITY (1, 1) NOT NULL,
    [CreatedAt]  DATETIME2 (7)  NOT NULL,
    [CreatedBy]  NVARCHAR (256) NOT NULL,
    [ModifiedAt] DATETIME2 (7)  NULL,
    [ModifiedBy] NVARCHAR (256) NULL,
    [Name]       NVARCHAR (50)  NOT NULL,
    CONSTRAINT [PK_AiModelTypes] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [UQ_AiModelTypes_Name] UNIQUE NONCLUSTERED ([Name] ASC)
);


GO
PRINT N'Creating Table [dbo].[AiModels]...';


GO
CREATE TABLE [dbo].[AiModels] (
    [Id]         INT            IDENTITY (1, 1) NOT NULL,
    [CreatedAt]  DATETIME2 (7)  NOT NULL,
    [CreatedBy]  NVARCHAR (256) NOT NULL,
    [ModifiedAt] DATETIME2 (7)  NULL,
    [ModifiedBy] NVARCHAR (256) NULL,
    [Name]       NVARCHAR (100) NOT NULL,
    [IsActive]   BIT            NOT NULL,
    [SortOrder]  INT            NOT NULL,
    [TypeId]     INT            NOT NULL,
    CONSTRAINT [PK_AiModels] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [UQ_AiModels_Name_TypeId] UNIQUE NONCLUSTERED ([Name] ASC, [TypeId] ASC)
);


GO
PRINT N'Creating Index [dbo].[AiModels].[IX_AiModels_TypeId_IsActive]...';


GO
CREATE NONCLUSTERED INDEX [IX_AiModels_TypeId_IsActive]
    ON [dbo].[AiModels]([TypeId] ASC, [IsActive] ASC);


GO
PRINT N'Creating Table [dbo].[MessageSources]...';


GO
CREATE TABLE [dbo].[MessageSources] (
    [Id]                    INT             IDENTITY (1, 1) NOT NULL,
    [CreatedAt]             DATETIME2 (7)   NOT NULL,
    [CreatedBy]             NVARCHAR (256)  NOT NULL,
    [ModifiedAt]            DATETIME2 (7)   NULL,
    [ModifiedBy]            NVARCHAR (256)  NULL,
    [ConversationMessageId] INT             NOT NULL,
    [SourceDocumentId]      INT             NULL,
    [Title]                 NVARCHAR (500)  NOT NULL,
    [Excerpt]               NVARCHAR (2000) NULL,
    [Score]                 DECIMAL (10, 6) NOT NULL,
    [SourceType]            NVARCHAR (50)   NULL,
    CONSTRAINT [PK_MessageSources] PRIMARY KEY CLUSTERED ([Id] ASC)
);


GO
PRINT N'Creating Index [dbo].[MessageSources].[IX_MessageSources_ConversationMessageId]...';


GO
CREATE NONCLUSTERED INDEX [IX_MessageSources_ConversationMessageId]
    ON [dbo].[MessageSources]([ConversationMessageId] ASC)
    INCLUDE([SourceDocumentId], [Title], [Excerpt], [Score], [SourceType]);


GO
PRINT N'Creating Index [dbo].[MessageSources].[IX_MessageSources_SourceDocumentId]...';


GO
CREATE NONCLUSTERED INDEX [IX_MessageSources_SourceDocumentId]
    ON [dbo].[MessageSources]([SourceDocumentId] ASC)
    INCLUDE([ConversationMessageId], [Title], [Score], [CreatedAt]) WHERE ([SourceDocumentId] IS NOT NULL);


GO
PRINT N'Creating Table [dbo].[ConversationMessages]...';


GO
CREATE TABLE [dbo].[ConversationMessages] (
    [Id]               INT            IDENTITY (1, 1) NOT NULL,
    [CreatedAt]        DATETIME2 (7)  NOT NULL,
    [CreatedBy]        NVARCHAR (256) NOT NULL,
    [ModifiedAt]       DATETIME2 (7)  NULL,
    [ModifiedBy]       NVARCHAR (256) NULL,
    [ConversationId]   INT            NOT NULL,
    [Role]             INT            NOT NULL,
    [Content]          NVARCHAR (MAX) NOT NULL,
    [TokensUsed]       INT            NULL,
    [ProcessingTimeMs] INT            NULL,
    CONSTRAINT [PK_ConversationMessages] PRIMARY KEY CLUSTERED ([Id] ASC)
);


GO
PRINT N'Creating Index [dbo].[ConversationMessages].[IX_ConversationMessages_ConversationId_CreatedAt]...';


GO
CREATE NONCLUSTERED INDEX [IX_ConversationMessages_ConversationId_CreatedAt]
    ON [dbo].[ConversationMessages]([ConversationId] ASC, [CreatedAt] ASC)
    INCLUDE([Role], [Content], [TokensUsed], [ProcessingTimeMs]);


GO
PRINT N'Creating Table [dbo].[Conversations]...';


GO
CREATE TABLE [dbo].[Conversations] (
    [Id]                   INT            IDENTITY (1, 1) NOT NULL,
    [CreatedAt]            DATETIME2 (7)  NOT NULL,
    [CreatedBy]            NVARCHAR (256) NOT NULL,
    [ModifiedAt]           DATETIME2 (7)  NULL,
    [ModifiedBy]           NVARCHAR (256) NULL,
    [UserId]               INT            NOT NULL,
    [Title]                NVARCHAR (200) NOT NULL,
    [ModelName]            NVARCHAR (100) NULL,
    [SystemPromptOverride] NVARCHAR (MAX) NULL,
    [IsDeleted]            BIT            NOT NULL,
    CONSTRAINT [PK_Conversations] PRIMARY KEY CLUSTERED ([Id] ASC)
);


GO
PRINT N'Creating Index [dbo].[Conversations].[IX_Conversations_UserId_IsDeleted_CreatedAt]...';


GO
CREATE NONCLUSTERED INDEX [IX_Conversations_UserId_IsDeleted_CreatedAt]
    ON [dbo].[Conversations]([UserId] ASC, [IsDeleted] ASC, [CreatedAt] DESC)
    INCLUDE([Title], [ModelName], [ModifiedAt]);


GO
PRINT N'Creating Table [dbo].[RefreshTokens]...';


GO
CREATE TABLE [dbo].[RefreshTokens] (
    [Id]              BIGINT           IDENTITY (1, 1) NOT NULL,
    [CreatedAt]       DATETIME2 (7)    NOT NULL,
    [CreatedBy]       NVARCHAR (256)   NOT NULL,
    [ModifiedAt]      DATETIME2 (7)    NULL,
    [ModifiedBy]      NVARCHAR (256)   NULL,
    [Token]           NVARCHAR (256)   NOT NULL,
    [FamilyId]        UNIQUEIDENTIFIER NOT NULL,
    [UserId]          INT              NOT NULL,
    [ExpiresAt]       DATETIME2 (7)    NOT NULL,
    [IpAddress]       NVARCHAR (45)    NULL,
    [IsRevoked]       BIT              NOT NULL,
    [RevokedAt]       DATETIME2 (7)    NULL,
    [ReplacedByToken] NVARCHAR (256)   NULL,
    CONSTRAINT [PK_RefreshTokens] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [UQ_RefreshTokens_Token] UNIQUE NONCLUSTERED ([Token] ASC)
);


GO
PRINT N'Creating Index [dbo].[RefreshTokens].[IX_RefreshTokens_FamilyId]...';


GO
CREATE NONCLUSTERED INDEX [IX_RefreshTokens_FamilyId]
    ON [dbo].[RefreshTokens]([FamilyId] ASC);


GO
PRINT N'Creating Index [dbo].[RefreshTokens].[IX_RefreshTokens_UserId_ExpiresAt]...';


GO
CREATE NONCLUSTERED INDEX [IX_RefreshTokens_UserId_ExpiresAt]
    ON [dbo].[RefreshTokens]([UserId] ASC, [ExpiresAt] ASC);


GO
PRINT N'Creating Table [dbo].[SecurityIncidents]...';


GO
CREATE TABLE [dbo].[SecurityIncidents] (
    [Id]             INT             IDENTITY (1, 1) NOT NULL,
    [CreatedAt]      DATETIME2 (7)   NOT NULL,
    [CreatedBy]      NVARCHAR (256)  NOT NULL,
    [ModifiedAt]     DATETIME2 (7)   NULL,
    [ModifiedBy]     NVARCHAR (256)  NULL,
    [Type]           INT             NOT NULL,
    [Status]         INT             NOT NULL,
    [UserId]         INT             NOT NULL,
    [UserEmail]      NVARCHAR (256)  NOT NULL,
    [DetectedAt]     DATETIME2 (7)   NOT NULL,
    [IpAddress]      NVARCHAR (45)   NULL,
    [Details]        NVARCHAR (MAX)  NULL,
    [AcknowledgedAt] DATETIME2 (7)   NULL,
    [AcknowledgedBy] NVARCHAR (256)  NULL,
    [ResolvedAt]     DATETIME2 (7)   NULL,
    [ResolvedBy]     NVARCHAR (256)  NULL,
    [ResolutionNote] NVARCHAR (1000) NULL,
    CONSTRAINT [PK_SecurityIncidents] PRIMARY KEY CLUSTERED ([Id] ASC)
);


GO
PRINT N'Creating Index [dbo].[SecurityIncidents].[IX_SecurityIncidents_UserId]...';


GO
CREATE NONCLUSTERED INDEX [IX_SecurityIncidents_UserId]
    ON [dbo].[SecurityIncidents]([UserId] ASC);


GO
PRINT N'Creating Index [dbo].[SecurityIncidents].[IX_SecurityIncidents_Status_DetectedAt]...';


GO
CREATE NONCLUSTERED INDEX [IX_SecurityIncidents_Status_DetectedAt]
    ON [dbo].[SecurityIncidents]([Status] ASC, [DetectedAt] DESC);


GO
PRINT N'Creating Table [audit].[DDL_EVENTS]...';


GO
CREATE TABLE [audit].[DDL_EVENTS] (
    [IdLog] INT IDENTITY (1, 1) NOT NULL,
    [Log]   XML NOT NULL,
    CONSTRAINT [PK_tabLogEvents] PRIMARY KEY CLUSTERED ([IdLog] ASC)
);


GO
PRINT N'Creating Default Constraint [dbo].[DF_SearchIndexes_CreatedAt]...';


GO
ALTER TABLE [dbo].[SearchIndexes]
    ADD CONSTRAINT [DF_SearchIndexes_CreatedAt] DEFAULT (getutcdate()) FOR [CreatedAt];


GO
PRINT N'Creating Default Constraint [dbo].[DF_SearchIndexes_CreatedBy]...';


GO
ALTER TABLE [dbo].[SearchIndexes]
    ADD CONSTRAINT [DF_SearchIndexes_CreatedBy] DEFAULT (N'system') FOR [CreatedBy];


GO
PRINT N'Creating Default Constraint [dbo].[DF_SearchIndexes_IsActive]...';


GO
ALTER TABLE [dbo].[SearchIndexes]
    ADD CONSTRAINT [DF_SearchIndexes_IsActive] DEFAULT ((1)) FOR [IsActive];


GO
PRINT N'Creating Default Constraint [dbo].[DF_SearchIndexes_SortOrder]...';


GO
ALTER TABLE [dbo].[SearchIndexes]
    ADD CONSTRAINT [DF_SearchIndexes_SortOrder] DEFAULT ((0)) FOR [SortOrder];


GO
PRINT N'Creating Default Constraint [dbo].[DF_DocumentUploads_CreatedAt]...';


GO
ALTER TABLE [dbo].[DocumentUploads]
    ADD CONSTRAINT [DF_DocumentUploads_CreatedAt] DEFAULT (getutcdate()) FOR [CreatedAt];


GO
PRINT N'Creating Default Constraint [dbo].[DF_DocumentUploads_CreatedBy]...';


GO
ALTER TABLE [dbo].[DocumentUploads]
    ADD CONSTRAINT [DF_DocumentUploads_CreatedBy] DEFAULT (N'system') FOR [CreatedBy];


GO
PRINT N'Creating Default Constraint [dbo].[DF_DocumentUploads_Status]...';


GO
ALTER TABLE [dbo].[DocumentUploads]
    ADD CONSTRAINT [DF_DocumentUploads_Status] DEFAULT ((0)) FOR [Status];


GO
PRINT N'Creating Default Constraint [dbo].[DF_SourceDocuments_CreatedAt]...';


GO
ALTER TABLE [dbo].[SourceDocuments]
    ADD CONSTRAINT [DF_SourceDocuments_CreatedAt] DEFAULT (getutcdate()) FOR [CreatedAt];


GO
PRINT N'Creating Default Constraint [dbo].[DF_SourceDocuments_CreatedBy]...';


GO
ALTER TABLE [dbo].[SourceDocuments]
    ADD CONSTRAINT [DF_SourceDocuments_CreatedBy] DEFAULT (N'system') FOR [CreatedBy];


GO
PRINT N'Creating Default Constraint [dbo].[DF_SourceDocuments_Status]...';


GO
ALTER TABLE [dbo].[SourceDocuments]
    ADD CONSTRAINT [DF_SourceDocuments_Status] DEFAULT ((0)) FOR [Status];


GO
PRINT N'Creating Default Constraint [dbo].[DF_SourceDocuments_Language]...';


GO
ALTER TABLE [dbo].[SourceDocuments]
    ADD CONSTRAINT [DF_SourceDocuments_Language] DEFAULT (N'pl') FOR [Language];


GO
PRINT N'Creating Default Constraint [dbo].[DF_SourceDocuments_ChunkCount]...';


GO
ALTER TABLE [dbo].[SourceDocuments]
    ADD CONSTRAINT [DF_SourceDocuments_ChunkCount] DEFAULT ((0)) FOR [ChunkCount];


GO
PRINT N'Creating Default Constraint [dbo].[DF_SourceDocuments_IsActive]...';


GO
ALTER TABLE [dbo].[SourceDocuments]
    ADD CONSTRAINT [DF_SourceDocuments_IsActive] DEFAULT ((1)) FOR [IsActive];


GO
PRINT N'Creating Default Constraint [dbo].[DF_SourceDocuments_IsDeleted]...';


GO
ALTER TABLE [dbo].[SourceDocuments]
    ADD CONSTRAINT [DF_SourceDocuments_IsDeleted] DEFAULT ((0)) FOR [IsDeleted];


GO
PRINT N'Creating Default Constraint [dbo].[DF_DataSources_CreatedAt]...';


GO
ALTER TABLE [dbo].[DataSources]
    ADD CONSTRAINT [DF_DataSources_CreatedAt] DEFAULT (getutcdate()) FOR [CreatedAt];


GO
PRINT N'Creating Default Constraint [dbo].[DF_DataSources_CreatedBy]...';


GO
ALTER TABLE [dbo].[DataSources]
    ADD CONSTRAINT [DF_DataSources_CreatedBy] DEFAULT (N'system') FOR [CreatedBy];


GO
PRINT N'Creating Default Constraint [dbo].[DF_DataSources_IsActive]...';


GO
ALTER TABLE [dbo].[DataSources]
    ADD CONSTRAINT [DF_DataSources_IsActive] DEFAULT ((1)) FOR [IsActive];


GO
PRINT N'Creating Default Constraint [dbo].[DF_DataSources_IsDeleted]...';


GO
ALTER TABLE [dbo].[DataSources]
    ADD CONSTRAINT [DF_DataSources_IsDeleted] DEFAULT ((0)) FOR [IsDeleted];


GO
PRINT N'Creating Default Constraint [dbo].[DF_UserRoles_CreatedAt]...';


GO
ALTER TABLE [dbo].[UserRoles]
    ADD CONSTRAINT [DF_UserRoles_CreatedAt] DEFAULT (getutcdate()) FOR [CreatedAt];


GO
PRINT N'Creating Default Constraint [dbo].[DF_UserRoles_CreatedBy]...';


GO
ALTER TABLE [dbo].[UserRoles]
    ADD CONSTRAINT [DF_UserRoles_CreatedBy] DEFAULT (N'system') FOR [CreatedBy];


GO
PRINT N'Creating Default Constraint [dbo].[DF_Users_CreatedAt]...';


GO
ALTER TABLE [dbo].[Users]
    ADD CONSTRAINT [DF_Users_CreatedAt] DEFAULT (getutcdate()) FOR [CreatedAt];


GO
PRINT N'Creating Default Constraint [dbo].[DF_Users_CreatedBy]...';


GO
ALTER TABLE [dbo].[Users]
    ADD CONSTRAINT [DF_Users_CreatedBy] DEFAULT (N'system') FOR [CreatedBy];


GO
PRINT N'Creating Default Constraint [dbo].[DF_Users_IsActive]...';


GO
ALTER TABLE [dbo].[Users]
    ADD CONSTRAINT [DF_Users_IsActive] DEFAULT ((1)) FOR [IsActive];


GO
PRINT N'Creating Default Constraint [dbo].[DF_Users_IsDeleted]...';


GO
ALTER TABLE [dbo].[Users]
    ADD CONSTRAINT [DF_Users_IsDeleted] DEFAULT ((0)) FOR [IsDeleted];


GO
PRINT N'Creating Default Constraint [dbo].[DF_Users_IsBlocked]...';


GO
ALTER TABLE [dbo].[Users]
    ADD CONSTRAINT [DF_Users_IsBlocked] DEFAULT ((0)) FOR [IsBlocked];


GO
PRINT N'Creating Default Constraint [dbo].[DF_Roles_CreatedAt]...';


GO
ALTER TABLE [dbo].[Roles]
    ADD CONSTRAINT [DF_Roles_CreatedAt] DEFAULT (getutcdate()) FOR [CreatedAt];


GO
PRINT N'Creating Default Constraint [dbo].[DF_Roles_CreatedBy]...';


GO
ALTER TABLE [dbo].[Roles]
    ADD CONSTRAINT [DF_Roles_CreatedBy] DEFAULT (N'system') FOR [CreatedBy];


GO
PRINT N'Creating Default Constraint [dbo].[DF_RagSettings_CreatedAt]...';


GO
ALTER TABLE [dbo].[RagSettings]
    ADD CONSTRAINT [DF_RagSettings_CreatedAt] DEFAULT (getutcdate()) FOR [CreatedAt];


GO
PRINT N'Creating Default Constraint [dbo].[DF_RagSettings_CreatedBy]...';


GO
ALTER TABLE [dbo].[RagSettings]
    ADD CONSTRAINT [DF_RagSettings_CreatedBy] DEFAULT (N'system') FOR [CreatedBy];


GO
PRINT N'Creating Default Constraint [dbo].[DF_RagSettings_ChunkSize]...';


GO
ALTER TABLE [dbo].[RagSettings]
    ADD CONSTRAINT [DF_RagSettings_ChunkSize] DEFAULT ((800)) FOR [ChunkSize];


GO
PRINT N'Creating Default Constraint [dbo].[DF_RagSettings_ChunkOverlap]...';


GO
ALTER TABLE [dbo].[RagSettings]
    ADD CONSTRAINT [DF_RagSettings_ChunkOverlap] DEFAULT ((100)) FOR [ChunkOverlap];


GO
PRINT N'Creating Default Constraint [dbo].[DF_RagSettings_TopK]...';


GO
ALTER TABLE [dbo].[RagSettings]
    ADD CONSTRAINT [DF_RagSettings_TopK] DEFAULT ((5)) FOR [TopK];


GO
PRINT N'Creating Default Constraint [dbo].[DF_RagSettings_Temperature]...';


GO
ALTER TABLE [dbo].[RagSettings]
    ADD CONSTRAINT [DF_RagSettings_Temperature] DEFAULT ((0.70)) FOR [Temperature];


GO
PRINT N'Creating Default Constraint [dbo].[DF_RagSettings_MaxTokens]...';


GO
ALTER TABLE [dbo].[RagSettings]
    ADD CONSTRAINT [DF_RagSettings_MaxTokens] DEFAULT ((2000)) FOR [MaxTokens];


GO
PRINT N'Creating Default Constraint [dbo].[DF_RagSettings_IsDefault]...';


GO
ALTER TABLE [dbo].[RagSettings]
    ADD CONSTRAINT [DF_RagSettings_IsDefault] DEFAULT ((0)) FOR [IsDefault];


GO
PRINT N'Creating Default Constraint [dbo].[DF_PromptTemplates_CreatedAt]...';


GO
ALTER TABLE [dbo].[PromptTemplates]
    ADD CONSTRAINT [DF_PromptTemplates_CreatedAt] DEFAULT (getutcdate()) FOR [CreatedAt];


GO
PRINT N'Creating Default Constraint [dbo].[DF_PromptTemplates_CreatedBy]...';


GO
ALTER TABLE [dbo].[PromptTemplates]
    ADD CONSTRAINT [DF_PromptTemplates_CreatedBy] DEFAULT (N'system') FOR [CreatedBy];


GO
PRINT N'Creating Default Constraint [dbo].[DF_PromptTemplates_IsDefault]...';


GO
ALTER TABLE [dbo].[PromptTemplates]
    ADD CONSTRAINT [DF_PromptTemplates_IsDefault] DEFAULT ((0)) FOR [IsDefault];


GO
PRINT N'Creating Default Constraint [dbo].[DF_PromptTemplates_IsActive]...';


GO
ALTER TABLE [dbo].[PromptTemplates]
    ADD CONSTRAINT [DF_PromptTemplates_IsActive] DEFAULT ((1)) FOR [IsActive];


GO
PRINT N'Creating Default Constraint [dbo].[DF_ImportJobItems_CreatedAt]...';


GO
ALTER TABLE [dbo].[ImportJobItems]
    ADD CONSTRAINT [DF_ImportJobItems_CreatedAt] DEFAULT (getutcdate()) FOR [CreatedAt];


GO
PRINT N'Creating Default Constraint [dbo].[DF_ImportJobItems_CreatedBy]...';


GO
ALTER TABLE [dbo].[ImportJobItems]
    ADD CONSTRAINT [DF_ImportJobItems_CreatedBy] DEFAULT (N'system') FOR [CreatedBy];


GO
PRINT N'Creating Default Constraint [dbo].[DF_ImportJobItems_Status]...';


GO
ALTER TABLE [dbo].[ImportJobItems]
    ADD CONSTRAINT [DF_ImportJobItems_Status] DEFAULT ((0)) FOR [Status];


GO
PRINT N'Creating Default Constraint [dbo].[DF_ImportJobs_CreatedAt]...';


GO
ALTER TABLE [dbo].[ImportJobs]
    ADD CONSTRAINT [DF_ImportJobs_CreatedAt] DEFAULT (getutcdate()) FOR [CreatedAt];


GO
PRINT N'Creating Default Constraint [dbo].[DF_ImportJobs_CreatedBy]...';


GO
ALTER TABLE [dbo].[ImportJobs]
    ADD CONSTRAINT [DF_ImportJobs_CreatedBy] DEFAULT (N'system') FOR [CreatedBy];


GO
PRINT N'Creating Default Constraint [dbo].[DF_ImportJobs_Status]...';


GO
ALTER TABLE [dbo].[ImportJobs]
    ADD CONSTRAINT [DF_ImportJobs_Status] DEFAULT ((0)) FOR [Status];


GO
PRINT N'Creating Default Constraint [dbo].[DF_ImportJobs_TotalItems]...';


GO
ALTER TABLE [dbo].[ImportJobs]
    ADD CONSTRAINT [DF_ImportJobs_TotalItems] DEFAULT ((0)) FOR [TotalItems];


GO
PRINT N'Creating Default Constraint [dbo].[DF_ImportJobs_ProcessedItems]...';


GO
ALTER TABLE [dbo].[ImportJobs]
    ADD CONSTRAINT [DF_ImportJobs_ProcessedItems] DEFAULT ((0)) FOR [ProcessedItems];


GO
PRINT N'Creating Default Constraint [dbo].[DF_ImportJobs_FailedItems]...';


GO
ALTER TABLE [dbo].[ImportJobs]
    ADD CONSTRAINT [DF_ImportJobs_FailedItems] DEFAULT ((0)) FOR [FailedItems];


GO
PRINT N'Creating Default Constraint [dbo].[DF_UserSettings_CreatedAt]...';


GO
ALTER TABLE [dbo].[UserSettings]
    ADD CONSTRAINT [DF_UserSettings_CreatedAt] DEFAULT (getutcdate()) FOR [CreatedAt];


GO
PRINT N'Creating Default Constraint [dbo].[DF_UserSettings_CreatedBy]...';


GO
ALTER TABLE [dbo].[UserSettings]
    ADD CONSTRAINT [DF_UserSettings_CreatedBy] DEFAULT (N'system') FOR [CreatedBy];


GO
PRINT N'Creating Default Constraint [dbo].[DF_UserSettings_MaxMessagesInView]...';


GO
ALTER TABLE [dbo].[UserSettings]
    ADD CONSTRAINT [DF_UserSettings_MaxMessagesInView] DEFAULT ((50)) FOR [MaxMessagesInView];


GO
PRINT N'Creating Default Constraint [dbo].[DF_ApplicationSettings_CreatedAt]...';


GO
ALTER TABLE [dbo].[ApplicationSettings]
    ADD CONSTRAINT [DF_ApplicationSettings_CreatedAt] DEFAULT (getutcdate()) FOR [CreatedAt];


GO
PRINT N'Creating Default Constraint [dbo].[DF_ApplicationSettings_CreatedBy]...';


GO
ALTER TABLE [dbo].[ApplicationSettings]
    ADD CONSTRAINT [DF_ApplicationSettings_CreatedBy] DEFAULT (N'system') FOR [CreatedBy];


GO
PRINT N'Creating Default Constraint [dbo].[DF_ApplicationSettings_ValueType]...';


GO
ALTER TABLE [dbo].[ApplicationSettings]
    ADD CONSTRAINT [DF_ApplicationSettings_ValueType] DEFAULT ('String') FOR [ValueType];


GO
PRINT N'Creating Default Constraint [dbo].[DF_DataSourceTypes_CreatedAt]...';


GO
ALTER TABLE [dbo].[DataSourceTypes]
    ADD CONSTRAINT [DF_DataSourceTypes_CreatedAt] DEFAULT (getutcdate()) FOR [CreatedAt];


GO
PRINT N'Creating Default Constraint [dbo].[DF_DataSourceTypes_CreatedBy]...';


GO
ALTER TABLE [dbo].[DataSourceTypes]
    ADD CONSTRAINT [DF_DataSourceTypes_CreatedBy] DEFAULT (N'system') FOR [CreatedBy];


GO
PRINT N'Creating Default Constraint [dbo].[DF_DataSourceTypes_IsActive]...';


GO
ALTER TABLE [dbo].[DataSourceTypes]
    ADD CONSTRAINT [DF_DataSourceTypes_IsActive] DEFAULT ((1)) FOR [IsActive];


GO
PRINT N'Creating Default Constraint [dbo].[DF_DataSourceTypes_SortOrder]...';


GO
ALTER TABLE [dbo].[DataSourceTypes]
    ADD CONSTRAINT [DF_DataSourceTypes_SortOrder] DEFAULT ((0)) FOR [SortOrder];


GO
PRINT N'Creating Default Constraint [dbo].[DF_AiModelTypes_CreatedAt]...';


GO
ALTER TABLE [dbo].[AiModelTypes]
    ADD CONSTRAINT [DF_AiModelTypes_CreatedAt] DEFAULT (getutcdate()) FOR [CreatedAt];


GO
PRINT N'Creating Default Constraint [dbo].[DF_AiModelTypes_CreatedBy]...';


GO
ALTER TABLE [dbo].[AiModelTypes]
    ADD CONSTRAINT [DF_AiModelTypes_CreatedBy] DEFAULT (N'system') FOR [CreatedBy];


GO
PRINT N'Creating Default Constraint [dbo].[DF_AiModels_CreatedAt]...';


GO
ALTER TABLE [dbo].[AiModels]
    ADD CONSTRAINT [DF_AiModels_CreatedAt] DEFAULT (getutcdate()) FOR [CreatedAt];


GO
PRINT N'Creating Default Constraint [dbo].[DF_AiModels_CreatedBy]...';


GO
ALTER TABLE [dbo].[AiModels]
    ADD CONSTRAINT [DF_AiModels_CreatedBy] DEFAULT (N'system') FOR [CreatedBy];


GO
PRINT N'Creating Default Constraint [dbo].[DF_AiModels_IsActive]...';


GO
ALTER TABLE [dbo].[AiModels]
    ADD CONSTRAINT [DF_AiModels_IsActive] DEFAULT ((1)) FOR [IsActive];


GO
PRINT N'Creating Default Constraint [dbo].[DF_AiModels_SortOrder]...';


GO
ALTER TABLE [dbo].[AiModels]
    ADD CONSTRAINT [DF_AiModels_SortOrder] DEFAULT ((0)) FOR [SortOrder];


GO
PRINT N'Creating Default Constraint [dbo].[DF_MessageSources_CreatedAt]...';


GO
ALTER TABLE [dbo].[MessageSources]
    ADD CONSTRAINT [DF_MessageSources_CreatedAt] DEFAULT (getutcdate()) FOR [CreatedAt];


GO
PRINT N'Creating Default Constraint [dbo].[DF_MessageSources_CreatedBy]...';


GO
ALTER TABLE [dbo].[MessageSources]
    ADD CONSTRAINT [DF_MessageSources_CreatedBy] DEFAULT (N'system') FOR [CreatedBy];


GO
PRINT N'Creating Default Constraint [dbo].[DF_MessageSources_Score]...';


GO
ALTER TABLE [dbo].[MessageSources]
    ADD CONSTRAINT [DF_MessageSources_Score] DEFAULT ((0)) FOR [Score];


GO
PRINT N'Creating Default Constraint [dbo].[DF_ConversationMessages_CreatedAt]...';


GO
ALTER TABLE [dbo].[ConversationMessages]
    ADD CONSTRAINT [DF_ConversationMessages_CreatedAt] DEFAULT (getutcdate()) FOR [CreatedAt];


GO
PRINT N'Creating Default Constraint [dbo].[DF_ConversationMessages_CreatedBy]...';


GO
ALTER TABLE [dbo].[ConversationMessages]
    ADD CONSTRAINT [DF_ConversationMessages_CreatedBy] DEFAULT (N'system') FOR [CreatedBy];


GO
PRINT N'Creating Default Constraint [dbo].[DF_Conversations_CreatedAt]...';


GO
ALTER TABLE [dbo].[Conversations]
    ADD CONSTRAINT [DF_Conversations_CreatedAt] DEFAULT (getutcdate()) FOR [CreatedAt];


GO
PRINT N'Creating Default Constraint [dbo].[DF_Conversations_CreatedBy]...';


GO
ALTER TABLE [dbo].[Conversations]
    ADD CONSTRAINT [DF_Conversations_CreatedBy] DEFAULT (N'system') FOR [CreatedBy];


GO
PRINT N'Creating Default Constraint [dbo].[DF_Conversations_IsDeleted]...';


GO
ALTER TABLE [dbo].[Conversations]
    ADD CONSTRAINT [DF_Conversations_IsDeleted] DEFAULT ((0)) FOR [IsDeleted];


GO
PRINT N'Creating Default Constraint [dbo].[DF_RefreshTokens_CreatedAt]...';


GO
ALTER TABLE [dbo].[RefreshTokens]
    ADD CONSTRAINT [DF_RefreshTokens_CreatedAt] DEFAULT (getutcdate()) FOR [CreatedAt];


GO
PRINT N'Creating Default Constraint [dbo].[DF_RefreshTokens_CreatedBy]...';


GO
ALTER TABLE [dbo].[RefreshTokens]
    ADD CONSTRAINT [DF_RefreshTokens_CreatedBy] DEFAULT (N'system') FOR [CreatedBy];


GO
PRINT N'Creating Default Constraint [dbo].[DF_RefreshTokens_IsRevoked]...';


GO
ALTER TABLE [dbo].[RefreshTokens]
    ADD CONSTRAINT [DF_RefreshTokens_IsRevoked] DEFAULT ((0)) FOR [IsRevoked];


GO
PRINT N'Creating Default Constraint [dbo].[DF_SecurityIncidents_CreatedAt]...';


GO
ALTER TABLE [dbo].[SecurityIncidents]
    ADD CONSTRAINT [DF_SecurityIncidents_CreatedAt] DEFAULT (getutcdate()) FOR [CreatedAt];


GO
PRINT N'Creating Default Constraint [dbo].[DF_SecurityIncidents_CreatedBy]...';


GO
ALTER TABLE [dbo].[SecurityIncidents]
    ADD CONSTRAINT [DF_SecurityIncidents_CreatedBy] DEFAULT (N'system') FOR [CreatedBy];


GO
PRINT N'Creating Default Constraint [dbo].[DF_SecurityIncidents_Status]...';


GO
ALTER TABLE [dbo].[SecurityIncidents]
    ADD CONSTRAINT [DF_SecurityIncidents_Status] DEFAULT ((1)) FOR [Status];


GO
PRINT N'Creating Default Constraint [dbo].[DF_SecurityIncidents_DetectedAt]...';


GO
ALTER TABLE [dbo].[SecurityIncidents]
    ADD CONSTRAINT [DF_SecurityIncidents_DetectedAt] DEFAULT (getutcdate()) FOR [DetectedAt];


GO
PRINT N'Creating Foreign Key [dbo].[FK_DocumentUploads_SourceDocuments]...';


GO
ALTER TABLE [dbo].[DocumentUploads]
    ADD CONSTRAINT [FK_DocumentUploads_SourceDocuments] FOREIGN KEY ([SourceDocumentId]) REFERENCES [dbo].[SourceDocuments] ([Id]);


GO
PRINT N'Creating Foreign Key [dbo].[FK_DocumentUploads_Users_ReviewedByUserId]...';


GO
ALTER TABLE [dbo].[DocumentUploads]
    ADD CONSTRAINT [FK_DocumentUploads_Users_ReviewedByUserId] FOREIGN KEY ([ReviewedByUserId]) REFERENCES [dbo].[Users] ([Id]);


GO
PRINT N'Creating Foreign Key [dbo].[FK_DocumentUploads_Users_UploadedByUserId]...';


GO
ALTER TABLE [dbo].[DocumentUploads]
    ADD CONSTRAINT [FK_DocumentUploads_Users_UploadedByUserId] FOREIGN KEY ([UploadedByUserId]) REFERENCES [dbo].[Users] ([Id]);


GO
PRINT N'Creating Foreign Key [dbo].[FK_SourceDocuments_DataSources_DataSourceId]...';


GO
ALTER TABLE [dbo].[SourceDocuments]
    ADD CONSTRAINT [FK_SourceDocuments_DataSources_DataSourceId] FOREIGN KEY ([DataSourceId]) REFERENCES [dbo].[DataSources] ([Id]);


GO
PRINT N'Creating Foreign Key [dbo].[FK_SourceDocuments_Users_UploadedByUserId]...';


GO
ALTER TABLE [dbo].[SourceDocuments]
    ADD CONSTRAINT [FK_SourceDocuments_Users_UploadedByUserId] FOREIGN KEY ([UploadedByUserId]) REFERENCES [dbo].[Users] ([Id]);


GO
PRINT N'Creating Foreign Key [dbo].[FK_DataSources_DataSourceTypes]...';


GO
ALTER TABLE [dbo].[DataSources]
    ADD CONSTRAINT [FK_DataSources_DataSourceTypes] FOREIGN KEY ([DataSourceTypeId]) REFERENCES [dbo].[DataSourceTypes] ([Id]);


GO
PRINT N'Creating Foreign Key [dbo].[FK_UserRoles_Roles_RoleId]...';


GO
ALTER TABLE [dbo].[UserRoles]
    ADD CONSTRAINT [FK_UserRoles_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [dbo].[Roles] ([Id]);


GO
PRINT N'Creating Foreign Key [dbo].[FK_UserRoles_Users_UserId]...';


GO
ALTER TABLE [dbo].[UserRoles]
    ADD CONSTRAINT [FK_UserRoles_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users] ([Id]);


GO
PRINT N'Creating Foreign Key [dbo].[FK_RagSettings_ChatModel]...';


GO
ALTER TABLE [dbo].[RagSettings]
    ADD CONSTRAINT [FK_RagSettings_ChatModel] FOREIGN KEY ([ChatModelId]) REFERENCES [dbo].[AiModels] ([Id]);


GO
PRINT N'Creating Foreign Key [dbo].[FK_RagSettings_EmbeddingModel]...';


GO
ALTER TABLE [dbo].[RagSettings]
    ADD CONSTRAINT [FK_RagSettings_EmbeddingModel] FOREIGN KEY ([EmbeddingModelId]) REFERENCES [dbo].[AiModels] ([Id]);


GO
PRINT N'Creating Foreign Key [dbo].[FK_RagSettings_SearchIndexes]...';


GO
ALTER TABLE [dbo].[RagSettings]
    ADD CONSTRAINT [FK_RagSettings_SearchIndexes] FOREIGN KEY ([SearchIndexId]) REFERENCES [dbo].[SearchIndexes] ([Id]);


GO
PRINT N'Creating Foreign Key [dbo].[FK_ImportJobItems_ImportJobs_ImportJobId]...';


GO
ALTER TABLE [dbo].[ImportJobItems]
    ADD CONSTRAINT [FK_ImportJobItems_ImportJobs_ImportJobId] FOREIGN KEY ([ImportJobId]) REFERENCES [dbo].[ImportJobs] ([Id]);


GO
PRINT N'Creating Foreign Key [dbo].[FK_ImportJobItems_SourceDocuments_SourceDocumentId]...';


GO
ALTER TABLE [dbo].[ImportJobItems]
    ADD CONSTRAINT [FK_ImportJobItems_SourceDocuments_SourceDocumentId] FOREIGN KEY ([SourceDocumentId]) REFERENCES [dbo].[SourceDocuments] ([Id]);


GO
PRINT N'Creating Foreign Key [dbo].[FK_ImportJobs_DataSources_DataSourceId]...';


GO
ALTER TABLE [dbo].[ImportJobs]
    ADD CONSTRAINT [FK_ImportJobs_DataSources_DataSourceId] FOREIGN KEY ([DataSourceId]) REFERENCES [dbo].[DataSources] ([Id]);


GO
PRINT N'Creating Foreign Key [dbo].[FK_UserSettings_Users_UserId]...';


GO
ALTER TABLE [dbo].[UserSettings]
    ADD CONSTRAINT [FK_UserSettings_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users] ([Id]);


GO
PRINT N'Creating Foreign Key [dbo].[FK_AiModels_AiModelTypes]...';


GO
ALTER TABLE [dbo].[AiModels]
    ADD CONSTRAINT [FK_AiModels_AiModelTypes] FOREIGN KEY ([TypeId]) REFERENCES [dbo].[AiModelTypes] ([Id]);


GO
PRINT N'Creating Foreign Key [dbo].[FK_MessageSources_ConversationMessages_ConversationMessageId]...';


GO
ALTER TABLE [dbo].[MessageSources]
    ADD CONSTRAINT [FK_MessageSources_ConversationMessages_ConversationMessageId] FOREIGN KEY ([ConversationMessageId]) REFERENCES [dbo].[ConversationMessages] ([Id]);


GO
PRINT N'Creating Foreign Key [dbo].[FK_MessageSources_SourceDocuments_SourceDocumentId]...';


GO
ALTER TABLE [dbo].[MessageSources]
    ADD CONSTRAINT [FK_MessageSources_SourceDocuments_SourceDocumentId] FOREIGN KEY ([SourceDocumentId]) REFERENCES [dbo].[SourceDocuments] ([Id]);


GO
PRINT N'Creating Foreign Key [dbo].[FK_ConversationMessages_Conversations_ConversationId]...';


GO
ALTER TABLE [dbo].[ConversationMessages]
    ADD CONSTRAINT [FK_ConversationMessages_Conversations_ConversationId] FOREIGN KEY ([ConversationId]) REFERENCES [dbo].[Conversations] ([Id]);


GO
PRINT N'Creating Foreign Key [dbo].[FK_Conversations_Users_UserId]...';


GO
ALTER TABLE [dbo].[Conversations]
    ADD CONSTRAINT [FK_Conversations_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users] ([Id]);


GO
PRINT N'Creating Foreign Key [dbo].[FK_RefreshTokens_Users]...';


GO
ALTER TABLE [dbo].[RefreshTokens]
    ADD CONSTRAINT [FK_RefreshTokens_Users] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users] ([Id]) ON DELETE CASCADE;


GO
PRINT N'Creating Foreign Key [dbo].[FK_SecurityIncidents_Users]...';


GO
ALTER TABLE [dbo].[SecurityIncidents]
    ADD CONSTRAINT [FK_SecurityIncidents_Users] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users] ([Id]);


GO
PRINT N'Creating Trigger [audit].[trgDDL_EVENTS_DEL_UPD]...';


GO

CREATE TRIGGER [audit].[trgDDL_EVENTS_DEL_UPD]
   ON [audit].[DDL_EVENTS]
   AFTER DELETE, UPDATE
AS 
BEGIN
   RAISERROR('Nie można modyfikować ani usuwać danych z tabeli [audit].[DDL_EVENTS].', 16 , 1)
   ROLLBACK
END
GO
PRINT N'Creating View [dbo].[VSourceDocumentsSummary]...';


GO
CREATE VIEW dbo.[VSourceDocumentsSummary]
AS
    SELECT
        sd.Id                           AS SourceDocumentId,
        sd.CreatedAt,
        sd.ModifiedAt,
        sd.DataSourceId,
        ds.Name                         AS DataSourceName,
        dst.Id                          AS DataSourceType,
        dst.DisplayName                 AS DataSourceTypeLabel,
        ds.IsActive                     AS DataSourceIsActive,

        sd.ExternalId,
        sd.Title,
        sd.ContentHash,

        sd.Status,
        CASE sd.Status
            WHEN 0 THEN N'Pending'
            WHEN 1 THEN N'Indexing'
            WHEN 2 THEN N'Indexed'
            WHEN 3 THEN N'Failed'
            WHEN 4 THEN N'Outdated'
            ELSE        N'Unknown'
        END                             AS StatusLabel,

        sd.Language,
        sd.Category,
        sd.Tags,
        sd.ChunkCount,
        sd.LastIndexedAt,
        sd.IsActive

    FROM dbo.SourceDocuments AS sd

    INNER JOIN dbo.DataSources AS ds
        ON ds.Id = sd.DataSourceId

    INNER JOIN dbo.DataSourceTypes AS dst
        ON dst.Id = ds.DataSourceTypeId

    WHERE
        sd.IsDeleted = 0;
GO
PRINT N'Creating View [dbo].[VImportJobsSummary]...';


GO
CREATE VIEW dbo.[VImportJobsSummary]
AS
    SELECT
        j.Id                            AS ImportJobId,
        j.CreatedAt,
        j.CreatedBy,
        j.DataSourceId,
        ds.Name                         AS DataSourceName,
        dst.Id                          AS DataSourceType,
        dst.DisplayName                 AS DataSourceTypeLabel,

        j.Status,
        CASE j.Status
            WHEN 0 THEN N'Pending'
            WHEN 1 THEN N'Running'
            WHEN 2 THEN N'Completed'
            WHEN 3 THEN N'Failed'
            WHEN 4 THEN N'PartiallyCompleted'
            WHEN 5 THEN N'Cancelled'
            ELSE        N'Unknown'
        END                             AS StatusLabel,

        j.TotalItems,
        j.ProcessedItems,
        j.FailedItems,
        CASE
            WHEN j.TotalItems > (j.ProcessedItems + j.FailedItems)
                THEN j.TotalItems - j.ProcessedItems - j.FailedItems
            ELSE 0
        END                             AS PendingItems,

        CASE
            WHEN j.TotalItems > 0
                THEN CAST(
                    ROUND(
                        CAST(j.ProcessedItems AS decimal(18,4))
                        / CAST(j.TotalItems   AS decimal(18,4))
                        * 100.0,
                        2
                    ) AS decimal(5,2)
                )
            ELSE NULL
        END                             AS ProgressPct,

        j.StartedAt,
        j.CompletedAt,

        CASE
            WHEN j.StartedAt IS NULL    THEN NULL
            WHEN j.CompletedAt IS NULL  THEN DATEDIFF(SECOND, j.StartedAt, GETUTCDATE())
            ELSE                             DATEDIFF(SECOND, j.StartedAt, j.CompletedAt)
        END                             AS DurationSeconds,

        j.ErrorMessage

    FROM dbo.ImportJobs AS j

    INNER JOIN dbo.DataSources AS ds
        ON ds.Id = j.DataSourceId

    INNER JOIN dbo.DataSourceTypes AS dst
        ON dst.Id = ds.DataSourceTypeId;
GO
PRINT N'Creating View [dbo].[VActiveConversations]...';


GO

CREATE VIEW dbo.[VActiveConversations]
WITH SCHEMABINDING
AS
    SELECT
        c.Id                                                        AS ConversationId,
        c.UserId,
        u.Email                                                     AS UserEmail,
        u.FirstName + N' ' + u.LastName                             AS UserFullName,
        c.Title,
        c.ModelName,

        -- Message count (subquery to avoid fan-out with lastMsg join)
        ISNULL(mc.MessageCount, 0)                                  AS MessageCount,

        -- Last message details
        lastMsg.Role                                                AS LastMessageRole,
        CASE lastMsg.Role
            WHEN 0 THEN N'User'
            WHEN 1 THEN N'Assistant'
            WHEN 2 THEN N'System'
            ELSE        N'Unknown'
        END                                                         AS LastMessageRoleLabel,
        LEFT(lastMsg.Content, 500)                                  AS LastMessageContent,
        lastMsg.CreatedAt                                           AS LastMessageAt,

        c.CreatedAt                                                 AS ConversationCreatedAt,
        c.ModifiedAt                                                AS ConversationModifiedAt

    FROM dbo.Conversations AS c

    INNER JOIN dbo.Users AS u
        ON u.Id = c.UserId
        AND u.IsDeleted = 0

    -- Message count per conversation
    LEFT JOIN (
        SELECT
            ConversationId,
            COUNT(*) AS MessageCount
        FROM dbo.ConversationMessages
        GROUP BY ConversationId
    ) AS mc
        ON mc.ConversationId = c.Id

    -- Most recent message per conversation
    LEFT JOIN dbo.ConversationMessages AS lastMsg
        ON lastMsg.Id = (
            SELECT TOP 1 Id
            FROM dbo.ConversationMessages AS cm
            WHERE cm.ConversationId = c.Id
            ORDER BY cm.CreatedAt DESC
        )

    WHERE
        c.IsDeleted = 0;
GO
PRINT N'Creating View [audit].[VDDL_EVENTS]...';


GO

CREATE VIEW [audit].[VDDL_EVENTS]
AS
   SELECT
      IdLog
      ,[Log].value('(//EventType)[1]', 'sysname') EventType
      ,[Log].value('(//PostTime)[1]', 'datetime') PostTime
      ,[Log].value('(//SPID)[1]', 'int') SPID
      ,[Log].value('(//ServerName)[1]', 'sysname') ServerName
      ,[Log].value('(//LoginName)[1]', 'sysname') LoginName
      ,[Log].value('(//UserName)[1]', 'sysname') UserName
      ,[Log].value('(//DatabaseName)[1]', 'sysname') DatabaseName
      ,[Log].value('(//SchemaName)[1]', 'sysname') SchemaName
      ,[Log].value('(//ObjectName)[1]', 'sysname') ObjectName
      ,[Log].value('(//ObjectType)[1]', 'sysname') ObjectType
      ,[Log].value('(//AlterTableActionList)[1]', 'sysname') AlterTableActionList
      ,[Log].value('(//TSQLCommand/CommandText)[1]', 'nvarchar(max)') CommandText
   FROM [audit].[DDL_EVENTS]
GO
PRINT N'Creating Trigger [DB_DDL_EVENTS]...';


GO

CREATE TRIGGER [DB_DDL_EVENTS] ON DATABASE
FOR
   DDL_TABLE_VIEW_EVENTS,
   DDL_TRIGGER_EVENTS,
   DDL_PROCEDURE_EVENTS,
   DDL_FUNCTION_EVENTS,
   DDL_GDR_DATABASE_EVENTS,
   DDL_ROLE_EVENTS,
   DDL_USER_EVENTS
AS
   SET NOCOUNT ON
   
   SET ANSI_NULLS ON
   SET ANSI_PADDING ON
   SET ANSI_WARNINGS ON
   SET ARITHABORT ON
   SET CONCAT_NULL_YIELDS_NULL ON
   SET NUMERIC_ROUNDABORT OFF
   SET QUOTED_IDENTIFIER ON

   DECLARE @EventData XML
   DECLARE @ObjectName SYSNAME
   DECLARE @SnapshotStatus INT
   DECLARE @Distributor SYSNAME
   DECLARE @DistribDB SYSNAME
   DECLARE @IsMergePublished BIT
   DECLARE @cmd NVARCHAR(4000)
   
   SET @SnapshotStatus = 2
   
   -- Odczytanie nazwy dystrybutora i bazy danych.
   EXEC master.sys.sp_MSrepl_getdistributorinfo
      @rpcsrvname = @Distributor OUTPUT,
      @distribdb = @DistribDB OUTPUT
   
   -- Czy baza danych jest publikowana (Merge).
   SELECT
      @IsMergePublished = CAST(DATABASEPROPERTYEX(name, 'IsMergePublished') AS BIT)
   FROM master..sysdatabases
   WHERE name = DB_NAME()
   
   -- Log.
   SET @EventData = EventData()
   SET @ObjectName = (SELECT @EventData.value('(/EVENT_INSTANCE/ObjectName)[1]','SYSNAME'))
   
   IF (@DistribDB IS NOT NULL) AND (@IsMergePublished = 1)
   BEGIN
      -- Log ostatniej migawki.
      SET @cmd = '
      SELECT TOP 1
         @RunStatus = runstatus
      FROM '+@DistribDB+'..MSsnapshot_history
      GROUP BY
         runstatus
      ORDER BY
         MAX([time]) DESC'
      
      -- Odczytanie statusu migawki.
      EXEC sp_executesql @cmd, N'@RunStatus INT OUTPUT',
	      @RunStatus = @SnapshotStatus OUTPUT
      
      -- Czy migawka jest uruchomiona? Czy nazwa obiektu rozpoczyna się 'MSmerge'?
      IF (@SnapshotStatus = 2) AND (LEFT(@ObjectName, LEN('MSmerge')) <> 'MSmerge')
         INSERT INTO [audit].[DDL_EVENTS]([Log]) VALUES(@EventData)
   END
   ELSE
   BEGIN
      -- Czy nazwa obiektu rozpoczyna się 'MSmerge'?
      IF (LEFT(@ObjectName, LEN('MSmerge')) <> 'MSmerge')
         INSERT INTO [audit].[DDL_EVENTS]([Log]) VALUES(@EventData)
   END
GO
DECLARE @VarDecimalSupported AS BIT;

SELECT @VarDecimalSupported = 0;

IF ((ServerProperty(N'EngineEdition') = 3)
    AND (((@@microsoftversion / power(2, 24) = 9)
          AND (@@microsoftversion & 0xffff >= 3024))
         OR ((@@microsoftversion / power(2, 24) = 10)
             AND (@@microsoftversion & 0xffff >= 1600))))
    SELECT @VarDecimalSupported = 1;

IF (@VarDecimalSupported > 0)
    BEGIN
        EXECUTE sp_db_vardecimal_storage_format N'$(DatabaseName)', 'ON';
    END


GO
ALTER DATABASE [$(DatabaseName)]
    SET MULTI_USER 
    WITH ROLLBACK IMMEDIATE;


GO
PRINT N'Update complete.';


GO
