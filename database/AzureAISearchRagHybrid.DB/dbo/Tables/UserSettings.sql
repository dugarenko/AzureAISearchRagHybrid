CREATE TABLE [dbo].[UserSettings] (
    [Id]                       INT            IDENTITY (1, 1) NOT NULL,
    [CreatedAt]                DATETIME2 (7)  CONSTRAINT [DF_UserSettings_CreatedAt] DEFAULT (getutcdate()) NOT NULL,
    [CreatedBy]                NVARCHAR (256) CONSTRAINT [DF_UserSettings_CreatedBy] DEFAULT (N'system') NOT NULL,
    [ModifiedAt]               DATETIME2 (7)  NULL,
    [ModifiedBy]               NVARCHAR (256) NULL,
    [UserId]                   INT            NOT NULL,
    [DefaultConversationTitle] NVARCHAR (200) NULL,
    [MaxMessagesInView]        INT            CONSTRAINT [DF_UserSettings_MaxMessagesInView] DEFAULT ((50)) NOT NULL,
    CONSTRAINT [PK_UserSettings] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_UserSettings_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users] ([Id]),
    CONSTRAINT [UQ_UserSettings_UserId] UNIQUE NONCLUSTERED ([UserId] ASC)
);

