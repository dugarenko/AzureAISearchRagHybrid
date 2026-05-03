CREATE TABLE [dbo].[MessageSources] (
    [Id]                    INT             IDENTITY (1, 1) NOT NULL,
    [CreatedAt]             DATETIME2 (7)   CONSTRAINT [DF_MessageSources_CreatedAt] DEFAULT (getutcdate()) NOT NULL,
    [CreatedBy]             NVARCHAR (256)  CONSTRAINT [DF_MessageSources_CreatedBy] DEFAULT (N'system') NOT NULL,
    [ModifiedAt]            DATETIME2 (7)   NULL,
    [ModifiedBy]            NVARCHAR (256)  NULL,
    [ConversationMessageId] INT             NOT NULL,
    [SourceDocumentId]      INT             NULL,
    [Title]                 NVARCHAR (500)  NOT NULL,
    [Excerpt]               NVARCHAR (2000) NULL,
    [Score]                 DECIMAL (10, 6) CONSTRAINT [DF_MessageSources_Score] DEFAULT ((0)) NOT NULL,
    [SourceType]            NVARCHAR (50)   NULL,
    CONSTRAINT [PK_MessageSources] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_MessageSources_ConversationMessages_ConversationMessageId] FOREIGN KEY ([ConversationMessageId]) REFERENCES [dbo].[ConversationMessages] ([Id]),
    CONSTRAINT [FK_MessageSources_SourceDocuments_SourceDocumentId] FOREIGN KEY ([SourceDocumentId]) REFERENCES [dbo].[SourceDocuments] ([Id])
);




GO
CREATE NONCLUSTERED INDEX [IX_MessageSources_ConversationMessageId]
    ON [dbo].[MessageSources]([ConversationMessageId] ASC)
    INCLUDE([SourceDocumentId], [Title], [Excerpt], [Score], [SourceType]);


GO
CREATE NONCLUSTERED INDEX [IX_MessageSources_SourceDocumentId]
    ON [dbo].[MessageSources]([SourceDocumentId] ASC)
    INCLUDE([ConversationMessageId], [Title], [Score], [CreatedAt]) WHERE ([SourceDocumentId] IS NOT NULL);

