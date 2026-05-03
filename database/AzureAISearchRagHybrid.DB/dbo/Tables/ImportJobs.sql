CREATE TABLE [dbo].[ImportJobs] (
    [Id]             INT            IDENTITY (1, 1) NOT NULL,
    [CreatedAt]      DATETIME2 (7)  CONSTRAINT [DF_ImportJobs_CreatedAt] DEFAULT (getutcdate()) NOT NULL,
    [CreatedBy]      NVARCHAR (256) CONSTRAINT [DF_ImportJobs_CreatedBy] DEFAULT (N'system') NOT NULL,
    [ModifiedAt]     DATETIME2 (7)  NULL,
    [ModifiedBy]     NVARCHAR (256) NULL,
    [DataSourceId]   INT            NOT NULL,
    [Status]         INT            CONSTRAINT [DF_ImportJobs_Status] DEFAULT ((0)) NOT NULL,
    [TotalItems]     INT            CONSTRAINT [DF_ImportJobs_TotalItems] DEFAULT ((0)) NOT NULL,
    [ProcessedItems] INT            CONSTRAINT [DF_ImportJobs_ProcessedItems] DEFAULT ((0)) NOT NULL,
    [FailedItems]    INT            CONSTRAINT [DF_ImportJobs_FailedItems] DEFAULT ((0)) NOT NULL,
    [StartedAt]      DATETIME2 (7)  NULL,
    [CompletedAt]    DATETIME2 (7)  NULL,
    [ErrorMessage]   NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_ImportJobs] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_ImportJobs_DataSources_DataSourceId] FOREIGN KEY ([DataSourceId]) REFERENCES [dbo].[DataSources] ([Id])
);


GO
CREATE NONCLUSTERED INDEX [IX_ImportJobs_DataSourceId_Status_CreatedAt]
    ON [dbo].[ImportJobs]([DataSourceId] ASC, [Status] ASC, [CreatedAt] DESC)
    INCLUDE([TotalItems], [ProcessedItems], [FailedItems], [StartedAt], [CompletedAt]);


GO
CREATE NONCLUSTERED INDEX [IX_ImportJobs_Status_CreatedAt]
    ON [dbo].[ImportJobs]([Status] ASC, [CreatedAt] ASC)
    INCLUDE([DataSourceId], [TotalItems], [ProcessedItems], [FailedItems]);

