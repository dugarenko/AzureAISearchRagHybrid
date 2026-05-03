CREATE TABLE [dbo].[SecurityIncidents] (
    [Id]             INT             IDENTITY (1, 1) NOT NULL,
    [CreatedAt]      DATETIME2 (7)   CONSTRAINT [DF_SecurityIncidents_CreatedAt] DEFAULT (getutcdate()) NOT NULL,
    [CreatedBy]      NVARCHAR (256)  CONSTRAINT [DF_SecurityIncidents_CreatedBy] DEFAULT (N'system') NOT NULL,
    [ModifiedAt]     DATETIME2 (7)   NULL,
    [ModifiedBy]     NVARCHAR (256)  NULL,
    [Type]           INT             NOT NULL,
    [Status]         INT             CONSTRAINT [DF_SecurityIncidents_Status] DEFAULT ((1)) NOT NULL,
    [UserId]         INT             NOT NULL,
    [UserEmail]      NVARCHAR (256)  NOT NULL,
    [DetectedAt]     DATETIME2 (7)   CONSTRAINT [DF_SecurityIncidents_DetectedAt] DEFAULT (getutcdate()) NOT NULL,
    [IpAddress]      NVARCHAR (45)   NULL,
    [Details]        NVARCHAR (MAX)  NULL,
    [AcknowledgedAt] DATETIME2 (7)   NULL,
    [AcknowledgedBy] NVARCHAR (256)  NULL,
    [ResolvedAt]     DATETIME2 (7)   NULL,
    [ResolvedBy]     NVARCHAR (256)  NULL,
    [ResolutionNote] NVARCHAR (1000) NULL,
    CONSTRAINT [PK_SecurityIncidents] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_SecurityIncidents_Users] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users] ([Id])
);




GO
CREATE NONCLUSTERED INDEX [IX_SecurityIncidents_UserId]
    ON [dbo].[SecurityIncidents]([UserId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_SecurityIncidents_Status_DetectedAt]
    ON [dbo].[SecurityIncidents]([Status] ASC, [DetectedAt] DESC);

