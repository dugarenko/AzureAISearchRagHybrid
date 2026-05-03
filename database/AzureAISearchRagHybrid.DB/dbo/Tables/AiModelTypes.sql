CREATE TABLE [dbo].[AiModelTypes] (
    [Id]         INT            IDENTITY (1, 1) NOT NULL,
    [CreatedAt]  DATETIME2 (7)  CONSTRAINT [DF_AiModelTypes_CreatedAt] DEFAULT (getutcdate()) NOT NULL,
    [CreatedBy]  NVARCHAR (256) CONSTRAINT [DF_AiModelTypes_CreatedBy] DEFAULT (N'system') NOT NULL,
    [ModifiedAt] DATETIME2 (7)  NULL,
    [ModifiedBy] NVARCHAR (256) NULL,
    [Name]       NVARCHAR (50)  NOT NULL,
    CONSTRAINT [PK_AiModelTypes] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [UQ_AiModelTypes_Name] UNIQUE NONCLUSTERED ([Name] ASC)
);

