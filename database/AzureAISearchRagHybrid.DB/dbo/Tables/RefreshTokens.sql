CREATE TABLE [dbo].[RefreshTokens] (
    [Id]              BIGINT           IDENTITY (1, 1) NOT NULL,
    [CreatedAt]       DATETIME2 (7)    CONSTRAINT [DF_RefreshTokens_CreatedAt] DEFAULT (getutcdate()) NOT NULL,
    [CreatedBy]       NVARCHAR (256)   CONSTRAINT [DF_RefreshTokens_CreatedBy] DEFAULT (N'system') NOT NULL,
    [ModifiedAt]      DATETIME2 (7)    NULL,
    [ModifiedBy]      NVARCHAR (256)   NULL,
    [Token]           NVARCHAR (256)   NOT NULL,
    [FamilyId]        UNIQUEIDENTIFIER NOT NULL,
    [UserId]          INT              NOT NULL,
    [ExpiresAt]       DATETIME2 (7)    NOT NULL,
    [IpAddress]       NVARCHAR (45)    NULL,
    [IsRevoked]       BIT              CONSTRAINT [DF_RefreshTokens_IsRevoked] DEFAULT ((0)) NOT NULL,
    [RevokedAt]       DATETIME2 (7)    NULL,
    [ReplacedByToken] NVARCHAR (256)   NULL,
    CONSTRAINT [PK_RefreshTokens] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_RefreshTokens_Users] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [UQ_RefreshTokens_Token] UNIQUE NONCLUSTERED ([Token] ASC)
);




GO
CREATE NONCLUSTERED INDEX [IX_RefreshTokens_FamilyId]
    ON [dbo].[RefreshTokens]([FamilyId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_RefreshTokens_UserId_ExpiresAt]
    ON [dbo].[RefreshTokens]([UserId] ASC, [ExpiresAt] ASC);

