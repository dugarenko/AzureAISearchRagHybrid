CREATE TABLE [dbo].[ImportJobItems] (
    [Id]               INT            IDENTITY (1, 1) NOT NULL,
    [CreatedAt]        DATETIME2 (7)  CONSTRAINT [DF_ImportJobItems_CreatedAt] DEFAULT (getutcdate()) NOT NULL,
    [CreatedBy]        NVARCHAR (256) CONSTRAINT [DF_ImportJobItems_CreatedBy] DEFAULT (N'system') NOT NULL,
    [ModifiedAt]       DATETIME2 (7)  NULL,
    [ModifiedBy]       NVARCHAR (256) NULL,
    [ImportJobId]      INT            NOT NULL,
    [SourceDocumentId] INT            NULL,
    [ExternalId]       NVARCHAR (500) NOT NULL,
    [Status]           INT            CONSTRAINT [DF_ImportJobItems_Status] DEFAULT ((0)) NOT NULL,
    [ErrorMessage]     NVARCHAR (MAX) NULL,
    [ProcessingTimeMs] INT            NULL,
    CONSTRAINT [PK_ImportJobItems] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_ImportJobItems_ImportJobs_ImportJobId] FOREIGN KEY ([ImportJobId]) REFERENCES [dbo].[ImportJobs] ([Id]),
    CONSTRAINT [FK_ImportJobItems_SourceDocuments_SourceDocumentId] FOREIGN KEY ([SourceDocumentId]) REFERENCES [dbo].[SourceDocuments] ([Id])
);


GO
CREATE NONCLUSTERED INDEX [IX_ImportJobItems_ImportJobId_Status]
    ON [dbo].[ImportJobItems]([ImportJobId] ASC, [Status] ASC)
    INCLUDE([SourceDocumentId], [ExternalId], [ErrorMessage], [ProcessingTimeMs], [ModifiedAt]);

