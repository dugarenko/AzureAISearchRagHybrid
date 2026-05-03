CREATE TABLE [dbo].[Conversations] (
    [Id]                   INT            IDENTITY (1, 1) NOT NULL,
    [CreatedAt]            DATETIME2 (7)  CONSTRAINT [DF_Conversations_CreatedAt] DEFAULT (getutcdate()) NOT NULL,
    [CreatedBy]            NVARCHAR (256) CONSTRAINT [DF_Conversations_CreatedBy] DEFAULT (N'system') NOT NULL,
    [ModifiedAt]           DATETIME2 (7)  NULL,
    [ModifiedBy]           NVARCHAR (256) NULL,
    [UserId]               INT            NOT NULL,
    [Title]                NVARCHAR (200) NOT NULL,
    [ModelName]            NVARCHAR (100) NULL,
    [SystemPromptOverride] NVARCHAR (MAX) NULL,
    [IsDeleted]            BIT            CONSTRAINT [DF_Conversations_IsDeleted] DEFAULT ((0)) NOT NULL,
    CONSTRAINT [PK_Conversations] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_Conversations_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users] ([Id])
);






GO
CREATE NONCLUSTERED INDEX [IX_Conversations_UserId_IsDeleted_CreatedAt]
    ON [dbo].[Conversations]([UserId] ASC, [IsDeleted] ASC, [CreatedAt] DESC)
    INCLUDE([Title], [ModelName], [ModifiedAt]);




GO
