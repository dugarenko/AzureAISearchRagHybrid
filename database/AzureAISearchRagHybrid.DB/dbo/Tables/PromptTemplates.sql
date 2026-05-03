CREATE TABLE [dbo].[PromptTemplates] (
    [Id]              INT             IDENTITY (1, 1) NOT NULL,
    [CreatedAt]       DATETIME2 (7)   CONSTRAINT [DF_PromptTemplates_CreatedAt] DEFAULT (getutcdate()) NOT NULL,
    [CreatedBy]       NVARCHAR (256)  CONSTRAINT [DF_PromptTemplates_CreatedBy] DEFAULT (N'system') NOT NULL,
    [ModifiedAt]      DATETIME2 (7)   NULL,
    [ModifiedBy]      NVARCHAR (256)  NULL,
    [Name]            NVARCHAR (200)  NOT NULL,
    [Description]     NVARCHAR (1000) NULL,
    [SystemPrompt]    NVARCHAR (MAX)  NOT NULL,
    [ContextTemplate] NVARCHAR (MAX)  NOT NULL,
    [IsDefault]       BIT             CONSTRAINT [DF_PromptTemplates_IsDefault] DEFAULT ((0)) NOT NULL,
    [IsActive]        BIT             CONSTRAINT [DF_PromptTemplates_IsActive] DEFAULT ((1)) NOT NULL,
    CONSTRAINT [PK_PromptTemplates] PRIMARY KEY CLUSTERED ([Id] ASC)
);

