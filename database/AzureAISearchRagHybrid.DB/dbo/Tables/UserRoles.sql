CREATE TABLE [dbo].[UserRoles] (
    [UserId]    INT            NOT NULL,
    [RoleId]    INT            NOT NULL,
    [CreatedAt] DATETIME2 (7)  CONSTRAINT [DF_UserRoles_CreatedAt] DEFAULT (getutcdate()) NOT NULL,
    [CreatedBy] NVARCHAR (256) CONSTRAINT [DF_UserRoles_CreatedBy] DEFAULT (N'system') NOT NULL,
    CONSTRAINT [PK_UserRoles] PRIMARY KEY CLUSTERED ([UserId] ASC, [RoleId] ASC),
    CONSTRAINT [FK_UserRoles_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [dbo].[Roles] ([Id]),
    CONSTRAINT [FK_UserRoles_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users] ([Id])
);

