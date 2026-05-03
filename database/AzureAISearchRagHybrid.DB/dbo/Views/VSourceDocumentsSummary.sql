CREATE VIEW dbo.[VSourceDocumentsSummary]
AS
    SELECT
        sd.Id                           AS SourceDocumentId,
        sd.CreatedAt,
        sd.ModifiedAt,
        sd.DataSourceId,
        ds.Name                         AS DataSourceName,
        dst.Id                          AS DataSourceType,
        dst.DisplayName                 AS DataSourceTypeLabel,
        ds.IsActive                     AS DataSourceIsActive,

        sd.ExternalId,
        sd.Title,
        sd.ContentHash,

        sd.Status,
        CASE sd.Status
            WHEN 0 THEN N'Pending'
            WHEN 1 THEN N'Indexing'
            WHEN 2 THEN N'Indexed'
            WHEN 3 THEN N'Failed'
            WHEN 4 THEN N'Outdated'
            ELSE        N'Unknown'
        END                             AS StatusLabel,

        sd.Language,
        sd.Category,
        sd.Tags,
        sd.ChunkCount,
        sd.LastIndexedAt,
        sd.IsActive

    FROM dbo.SourceDocuments AS sd

    INNER JOIN dbo.DataSources AS ds
        ON ds.Id = sd.DataSourceId

    INNER JOIN dbo.DataSourceTypes AS dst
        ON dst.Id = ds.DataSourceTypeId

    WHERE
        sd.IsDeleted = 0;