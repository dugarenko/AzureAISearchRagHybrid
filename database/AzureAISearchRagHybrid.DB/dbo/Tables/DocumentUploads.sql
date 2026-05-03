CREATE TABLE [dbo].[DocumentUploads] (
    [Id]               INT             IDENTITY (1, 1) NOT NULL,
    [CreatedAt]        DATETIME2 (7)   CONSTRAINT [DF_DocumentUploads_CreatedAt] DEFAULT (getutcdate()) NOT NULL,
    [CreatedBy]        NVARCHAR (256)  CONSTRAINT [DF_DocumentUploads_CreatedBy] DEFAULT (N'system') NOT NULL,
    [ModifiedAt]       DATETIME2 (7)   NULL,
    [ModifiedBy]       NVARCHAR (256)  NULL,
    [UploadedByUserId] INT             NOT NULL,
    [FileName]         NVARCHAR (500)  NOT NULL,
    [FileSizeBytes]    INT             NOT NULL,
    [ContentType]      NVARCHAR (100)  NOT NULL,
    [RawContent]       NVARCHAR (MAX)  NOT NULL,
    [Status]           INT             CONSTRAINT [DF_DocumentUploads_Status] DEFAULT ((0)) NOT NULL,
    [RejectionReason]  NVARCHAR (1000) NULL,
    [ReviewedByUserId] INT             NULL,
    [ReviewedAt]       DATETIME2 (7)   NULL,
    [SourceDocumentId] INT             NULL,
    CONSTRAINT [PK_DocumentUploads] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_DocumentUploads_SourceDocuments] FOREIGN KEY ([SourceDocumentId]) REFERENCES [dbo].[SourceDocuments] ([Id]),
    CONSTRAINT [FK_DocumentUploads_Users_ReviewedByUserId] FOREIGN KEY ([ReviewedByUserId]) REFERENCES [dbo].[Users] ([Id]),
    CONSTRAINT [FK_DocumentUploads_Users_UploadedByUserId] FOREIGN KEY ([UploadedByUserId]) REFERENCES [dbo].[Users] ([Id])
);


GO
CREATE NONCLUSTERED INDEX [IX_DocumentUploads_Status_CreatedAt]
    ON [dbo].[DocumentUploads]([Status] ASC, [CreatedAt] DESC)
    INCLUDE([UploadedByUserId], [FileName], [FileSizeBytes], [ReviewedByUserId], [ReviewedAt]);


GO
CREATE NONCLUSTERED INDEX [IX_DocumentUploads_UploadedByUserId_Status]
    ON [dbo].[DocumentUploads]([UploadedByUserId] ASC, [Status] ASC)
    INCLUDE([FileName], [FileSizeBytes], [ContentType], [ReviewedAt], [SourceDocumentId], [CreatedAt]);

