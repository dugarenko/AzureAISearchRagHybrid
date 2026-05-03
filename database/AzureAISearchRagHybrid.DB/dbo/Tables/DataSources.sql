CREATE TABLE [dbo].[DataSources] (
    [Id]                        INT             IDENTITY (1, 1) NOT NULL,
    [CreatedAt]                 DATETIME2 (7)   CONSTRAINT [DF_DataSources_CreatedAt] DEFAULT (getutcdate()) NOT NULL,
    [CreatedBy]                 NVARCHAR (256)  CONSTRAINT [DF_DataSources_CreatedBy] DEFAULT (N'system') NOT NULL,
    [ModifiedAt]                DATETIME2 (7)   NULL,
    [ModifiedBy]                NVARCHAR (256)  NULL,
    [Name]                      NVARCHAR (200)  NOT NULL,
    [Description]               NVARCHAR (1000) NULL,
    [ConnectionStringEncrypted] NVARCHAR (MAX)  NULL,
    [Configuration]             NVARCHAR (MAX)  NULL,
    [IsActive]                  BIT             CONSTRAINT [DF_DataSources_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]                 BIT             CONSTRAINT [DF_DataSources_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DataSourceTypeId]          INT             NOT NULL,
    CONSTRAINT [PK_DataSources] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_DataSources_DataSourceTypes] FOREIGN KEY ([DataSourceTypeId]) REFERENCES [dbo].[DataSourceTypes] ([Id])
);




GO
