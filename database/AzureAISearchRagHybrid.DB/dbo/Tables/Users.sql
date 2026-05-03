CREATE TABLE [dbo].[Users] (
    [Id]                       INT            IDENTITY (1, 1) NOT NULL,
    [CreatedAt]                DATETIME2 (7)  CONSTRAINT [DF_Users_CreatedAt] DEFAULT (getutcdate()) NOT NULL,
    [CreatedBy]                NVARCHAR (256) CONSTRAINT [DF_Users_CreatedBy] DEFAULT (N'system') NOT NULL,
    [ModifiedAt]               DATETIME2 (7)  NULL,
    [ModifiedBy]               NVARCHAR (256) NULL,
    [Email]                    NVARCHAR (256) NOT NULL,
    [PasswordHash]             NVARCHAR (512) NOT NULL,
    [FirstName]                NVARCHAR (100) NOT NULL,
    [LastName]                 NVARCHAR (100) NOT NULL,
    [IsActive]                 BIT            CONSTRAINT [DF_Users_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]                BIT            CONSTRAINT [DF_Users_IsDeleted] DEFAULT ((0)) NOT NULL,
    [IsBlocked]                BIT            CONSTRAINT [DF_Users_IsBlocked] DEFAULT ((0)) NOT NULL,
    [ActivationToken]          NVARCHAR (128) NULL,
    [ActivationTokenExpiresAt] DATETIME2 (7)  NULL,
    CONSTRAINT [PK_Users] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [UQ_Users_Email] UNIQUE NONCLUSTERED ([Email] ASC)
);




GO
CREATE UNIQUE NONCLUSTERED INDEX [IX_Users_ActivationToken]
    ON [dbo].[Users]([ActivationToken] ASC) WHERE ([ActivationToken] IS NOT NULL);

