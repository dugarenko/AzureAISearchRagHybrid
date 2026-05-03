CREATE TABLE [dbo].[DataSourceTypes] (
    [Id]          INT            IDENTITY (1, 1) NOT NULL,
    [CreatedAt]   DATETIME2 (7)  CONSTRAINT [DF_DataSourceTypes_CreatedAt] DEFAULT (getutcdate()) NOT NULL,
    [CreatedBy]   NVARCHAR (256) CONSTRAINT [DF_DataSourceTypes_CreatedBy] DEFAULT (N'system') NOT NULL,
    [ModifiedAt]  DATETIME2 (7)  NULL,
    [ModifiedBy]  NVARCHAR (256) NULL,
    [Name]        NVARCHAR (50)  NOT NULL,
    [DisplayName] NVARCHAR (100) NOT NULL,
    [Description] NVARCHAR (500) NULL,
    [IsActive]    BIT            CONSTRAINT [DF_DataSourceTypes_IsActive] DEFAULT ((1)) NOT NULL,
    [SortOrder]   INT            CONSTRAINT [DF_DataSourceTypes_SortOrder] DEFAULT ((0)) NOT NULL,
    CONSTRAINT [PK_DataSourceTypes] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [UQ_DataSourceTypes_Name] UNIQUE NONCLUSTERED ([Name] ASC)
);

