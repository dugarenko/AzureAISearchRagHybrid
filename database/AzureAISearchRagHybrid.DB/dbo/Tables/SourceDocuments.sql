CREATE TABLE [dbo].[SourceDocuments] (
    [Id]               INT            IDENTITY (1, 1) NOT NULL,
    [CreatedAt]        DATETIME2 (7)  CONSTRAINT [DF_SourceDocuments_CreatedAt] DEFAULT (getutcdate()) NOT NULL,
    [CreatedBy]        NVARCHAR (256) CONSTRAINT [DF_SourceDocuments_CreatedBy] DEFAULT (N'system') NOT NULL,
    [ModifiedAt]       DATETIME2 (7)  NULL,
    [ModifiedBy]       NVARCHAR (256) NULL,
    [DataSourceId]     INT            NOT NULL,
    [ExternalId]       NVARCHAR (500) NOT NULL,
    [Title]            NVARCHAR (500) NOT NULL,
    [ContentHash]      NVARCHAR (64)  NULL,
    [Status]           INT            CONSTRAINT [DF_SourceDocuments_Status] DEFAULT ((0)) NOT NULL,
    [Language]         NVARCHAR (10)  CONSTRAINT [DF_SourceDocuments_Language] DEFAULT (N'pl') NULL,
    [Category]         NVARCHAR (100) NULL,
    [Tags]             NVARCHAR (500) NULL,
    [ChunkCount]       INT            CONSTRAINT [DF_SourceDocuments_ChunkCount] DEFAULT ((0)) NOT NULL,
    [LastIndexedAt]    DATETIME2 (7)  NULL,
    [IsActive]         BIT            CONSTRAINT [DF_SourceDocuments_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]        BIT            CONSTRAINT [DF_SourceDocuments_IsDeleted] DEFAULT ((0)) NOT NULL,
    [UploadedByUserId] INT            NULL,
    CONSTRAINT [PK_SourceDocuments] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_SourceDocuments_DataSources_DataSourceId] FOREIGN KEY ([DataSourceId]) REFERENCES [dbo].[DataSources] ([Id]),
    CONSTRAINT [FK_SourceDocuments_Users_UploadedByUserId] FOREIGN KEY ([UploadedByUserId]) REFERENCES [dbo].[Users] ([Id]),
    CONSTRAINT [UQ_SourceDocuments_DataSourceId_ExternalId] UNIQUE NONCLUSTERED ([DataSourceId] ASC, [ExternalId] ASC)
);




GO
CREATE NONCLUSTERED INDEX [IX_SourceDocuments_DataSourceId_Status]
    ON [dbo].[SourceDocuments]([DataSourceId] ASC, [Status] ASC)
    INCLUDE([ExternalId], [Title], [IsActive], [IsDeleted], [LastIndexedAt], [ChunkCount]);


GO
CREATE NONCLUSTERED INDEX [IX_SourceDocuments_DataSourceId_ExternalId]
    ON [dbo].[SourceDocuments]([DataSourceId] ASC, [ExternalId] ASC)
    INCLUDE([Id], [Title], [Status], [ContentHash], [IsDeleted], [LastIndexedAt]);


GO
CREATE NONCLUSTERED INDEX [IX_SourceDocuments_Status_LastIndexedAt]
    ON [dbo].[SourceDocuments]([Status] ASC, [LastIndexedAt] ASC)
    INCLUDE([DataSourceId], [ExternalId], [Title], [IsActive], [IsDeleted]) WHERE ([IsDeleted]=(0));

