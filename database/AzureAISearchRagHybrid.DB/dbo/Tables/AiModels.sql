CREATE TABLE [dbo].[AiModels] (
    [Id]         INT            IDENTITY (1, 1) NOT NULL,
    [CreatedAt]  DATETIME2 (7)  CONSTRAINT [DF_AiModels_CreatedAt] DEFAULT (getutcdate()) NOT NULL,
    [CreatedBy]  NVARCHAR (256) CONSTRAINT [DF_AiModels_CreatedBy] DEFAULT (N'system') NOT NULL,
    [ModifiedAt] DATETIME2 (7)  NULL,
    [ModifiedBy] NVARCHAR (256) NULL,
    [Name]       NVARCHAR (100) NOT NULL,
    [IsActive]   BIT            CONSTRAINT [DF_AiModels_IsActive] DEFAULT ((1)) NOT NULL,
    [SortOrder]  INT            CONSTRAINT [DF_AiModels_SortOrder] DEFAULT ((0)) NOT NULL,
    [TypeId]     INT            NOT NULL,
    CONSTRAINT [PK_AiModels] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_AiModels_AiModelTypes] FOREIGN KEY ([TypeId]) REFERENCES [dbo].[AiModelTypes] ([Id]),
    CONSTRAINT [UQ_AiModels_Name_TypeId] UNIQUE NONCLUSTERED ([Name] ASC, [TypeId] ASC)
);






GO
CREATE NONCLUSTERED INDEX [IX_AiModels_TypeId_IsActive]
    ON [dbo].[AiModels]([TypeId] ASC, [IsActive] ASC);

