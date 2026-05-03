CREATE TABLE [dbo].[ConversationMessages] (
    [Id]               INT            IDENTITY (1, 1) NOT NULL,
    [CreatedAt]        DATETIME2 (7)  CONSTRAINT [DF_ConversationMessages_CreatedAt] DEFAULT (getutcdate()) NOT NULL,
    [CreatedBy]        NVARCHAR (256) CONSTRAINT [DF_ConversationMessages_CreatedBy] DEFAULT (N'system') NOT NULL,
    [ModifiedAt]       DATETIME2 (7)  NULL,
    [ModifiedBy]       NVARCHAR (256) NULL,
    [ConversationId]   INT            NOT NULL,
    [Role]             INT            NOT NULL,
    [Content]          NVARCHAR (MAX) NOT NULL,
    [TokensUsed]       INT            NULL,
    [ProcessingTimeMs] INT            NULL,
    CONSTRAINT [PK_ConversationMessages] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_ConversationMessages_Conversations_ConversationId] FOREIGN KEY ([ConversationId]) REFERENCES [dbo].[Conversations] ([Id])
);




GO
CREATE NONCLUSTERED INDEX [IX_ConversationMessages_ConversationId_CreatedAt]
    ON [dbo].[ConversationMessages]([ConversationId] ASC, [CreatedAt] ASC)
    INCLUDE([Role], [Content], [TokensUsed], [ProcessingTimeMs]);

