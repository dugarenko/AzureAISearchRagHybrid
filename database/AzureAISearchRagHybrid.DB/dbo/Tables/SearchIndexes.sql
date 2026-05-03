CREATE TABLE [dbo].[SearchIndexes] (
    [Id]          INT            IDENTITY (1, 1) NOT NULL,
    [CreatedAt]   DATETIME2 (7)  CONSTRAINT [DF_SearchIndexes_CreatedAt] DEFAULT (getutcdate()) NOT NULL,
    [CreatedBy]   NVARCHAR (256) CONSTRAINT [DF_SearchIndexes_CreatedBy] DEFAULT (N'system') NOT NULL,
    [ModifiedAt]  DATETIME2 (7)  NULL,
    [ModifiedBy]  NVARCHAR (256) NULL,
    [Name]        NVARCHAR (200) NOT NULL,
    [IsActive]    BIT            CONSTRAINT [DF_SearchIndexes_IsActive] DEFAULT ((1)) NOT NULL,
    [SortOrder]   INT            CONSTRAINT [DF_SearchIndexes_SortOrder] DEFAULT ((0)) NOT NULL,
    [IndexSchema] NVARCHAR (MAX) NOT NULL,
    CONSTRAINT [PK_SearchIndexes] PRIMARY KEY CLUSTERED ([Id] ASC)
);




GO
CREATE UNIQUE NONCLUSTERED INDEX [UQ_SearchIndexes_Name]
    ON [dbo].[SearchIndexes]([Name] ASC);

