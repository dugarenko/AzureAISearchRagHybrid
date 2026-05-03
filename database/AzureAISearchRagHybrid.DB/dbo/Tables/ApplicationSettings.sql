CREATE TABLE [dbo].[ApplicationSettings] (
    [Id]          INT            IDENTITY (1, 1) NOT NULL,
    [CreatedAt]   DATETIME2 (7)  CONSTRAINT [DF_ApplicationSettings_CreatedAt] DEFAULT (getutcdate()) NOT NULL,
    [CreatedBy]   NVARCHAR (256) CONSTRAINT [DF_ApplicationSettings_CreatedBy] DEFAULT (N'system') NOT NULL,
    [ModifiedAt]  DATETIME2 (7)  NULL,
    [ModifiedBy]  NVARCHAR (256) NULL,
    [Key]         NVARCHAR (100) NOT NULL,
    [Value]       NVARCHAR (500) NOT NULL,
    [ValueType]   NVARCHAR (50)  CONSTRAINT [DF_ApplicationSettings_ValueType] DEFAULT ('String') NOT NULL,
    [Description] NVARCHAR (500) NULL,
    CONSTRAINT [PK_ApplicationSettings] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [UQ_ApplicationSettings_Key] UNIQUE NONCLUSTERED ([Key] ASC)
);

