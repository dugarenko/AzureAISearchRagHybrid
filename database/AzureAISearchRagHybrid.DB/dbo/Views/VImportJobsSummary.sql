CREATE VIEW dbo.[VImportJobsSummary]
AS
    SELECT
        j.Id                            AS ImportJobId,
        j.CreatedAt,
        j.CreatedBy,
        j.DataSourceId,
        ds.Name                         AS DataSourceName,
        dst.Id                          AS DataSourceType,
        dst.DisplayName                 AS DataSourceTypeLabel,

        j.Status,
        CASE j.Status
            WHEN 0 THEN N'Pending'
            WHEN 1 THEN N'Running'
            WHEN 2 THEN N'Completed'
            WHEN 3 THEN N'Failed'
            WHEN 4 THEN N'PartiallyCompleted'
            WHEN 5 THEN N'Cancelled'
            ELSE        N'Unknown'
        END                             AS StatusLabel,

        j.TotalItems,
        j.ProcessedItems,
        j.FailedItems,
        CASE
            WHEN j.TotalItems > (j.ProcessedItems + j.FailedItems)
                THEN j.TotalItems - j.ProcessedItems - j.FailedItems
            ELSE 0
        END                             AS PendingItems,

        CASE
            WHEN j.TotalItems > 0
                THEN CAST(
                    ROUND(
                        CAST(j.ProcessedItems AS decimal(18,4))
                        / CAST(j.TotalItems   AS decimal(18,4))
                        * 100.0,
                        2
                    ) AS decimal(5,2)
                )
            ELSE NULL
        END                             AS ProgressPct,

        j.StartedAt,
        j.CompletedAt,

        CASE
            WHEN j.StartedAt IS NULL    THEN NULL
            WHEN j.CompletedAt IS NULL  THEN DATEDIFF(SECOND, j.StartedAt, GETUTCDATE())
            ELSE                             DATEDIFF(SECOND, j.StartedAt, j.CompletedAt)
        END                             AS DurationSeconds,

        j.ErrorMessage

    FROM dbo.ImportJobs AS j

    INNER JOIN dbo.DataSources AS ds
        ON ds.Id = j.DataSourceId

    INNER JOIN dbo.DataSourceTypes AS dst
        ON dst.Id = ds.DataSourceTypeId;