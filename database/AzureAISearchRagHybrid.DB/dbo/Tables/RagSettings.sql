CREATE TABLE [dbo].[RagSettings] (
    [Id]               INT            IDENTITY (1, 1) NOT NULL,
    [CreatedAt]        DATETIME2 (7)  CONSTRAINT [DF_RagSettings_CreatedAt] DEFAULT (getutcdate()) NOT NULL,
    [CreatedBy]        NVARCHAR (256) CONSTRAINT [DF_RagSettings_CreatedBy] DEFAULT (N'system') NOT NULL,
    [ModifiedAt]       DATETIME2 (7)  NULL,
    [ModifiedBy]       NVARCHAR (256) NULL,
    [Name]             NVARCHAR (200) NOT NULL,
    [ChunkSize]        INT            CONSTRAINT [DF_RagSettings_ChunkSize] DEFAULT ((800)) NOT NULL,
    [ChunkOverlap]     INT            CONSTRAINT [DF_RagSettings_ChunkOverlap] DEFAULT ((100)) NOT NULL,
    [TopK]             INT            CONSTRAINT [DF_RagSettings_TopK] DEFAULT ((5)) NOT NULL,
    [Temperature]      DECIMAL (4, 2) CONSTRAINT [DF_RagSettings_Temperature] DEFAULT ((0.70)) NOT NULL,
    [MaxTokens]        INT            CONSTRAINT [DF_RagSettings_MaxTokens] DEFAULT ((2000)) NOT NULL,
    [IsDefault]        BIT            CONSTRAINT [DF_RagSettings_IsDefault] DEFAULT ((0)) NOT NULL,
    [EmbeddingModelId] INT            NOT NULL,
    [ChatModelId]      INT            NOT NULL,
    [SearchIndexId]    INT            NOT NULL,
    CONSTRAINT [PK_RagSettings] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_RagSettings_ChatModel] FOREIGN KEY ([ChatModelId]) REFERENCES [dbo].[AiModels] ([Id]),
    CONSTRAINT [FK_RagSettings_EmbeddingModel] FOREIGN KEY ([EmbeddingModelId]) REFERENCES [dbo].[AiModels] ([Id]),
    CONSTRAINT [FK_RagSettings_SearchIndexes] FOREIGN KEY ([SearchIndexId]) REFERENCES [dbo].[SearchIndexes] ([Id])
);

