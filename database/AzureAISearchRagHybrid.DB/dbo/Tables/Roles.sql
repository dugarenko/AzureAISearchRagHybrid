CREATE TABLE [dbo].[Roles] (
    [Id]          INT            IDENTITY (1, 1) NOT NULL,
    [CreatedAt]   DATETIME2 (7)  CONSTRAINT [DF_Roles_CreatedAt] DEFAULT (getutcdate()) NOT NULL,
    [CreatedBy]   NVARCHAR (256) CONSTRAINT [DF_Roles_CreatedBy] DEFAULT (N'system') NOT NULL,
    [ModifiedAt]  DATETIME2 (7)  NULL,
    [ModifiedBy]  NVARCHAR (256) NULL,
    [Name]        NVARCHAR (50)  NOT NULL,
    [Description] NVARCHAR (200) NULL,
    CONSTRAINT [PK_Roles] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [UQ_Roles_Name] UNIQUE NONCLUSTERED ([Name] ASC)
);

