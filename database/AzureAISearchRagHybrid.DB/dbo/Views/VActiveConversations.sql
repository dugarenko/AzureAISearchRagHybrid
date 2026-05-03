
CREATE VIEW dbo.[VActiveConversations]
WITH SCHEMABINDING
AS
    SELECT
        c.Id                                                        AS ConversationId,
        c.UserId,
        u.Email                                                     AS UserEmail,
        u.FirstName + N' ' + u.LastName                             AS UserFullName,
        c.Title,
        c.ModelName,

        -- Message count (subquery to avoid fan-out with lastMsg join)
        ISNULL(mc.MessageCount, 0)                                  AS MessageCount,

        -- Last message details
        lastMsg.Role                                                AS LastMessageRole,
        CASE lastMsg.Role
            WHEN 0 THEN N'User'
            WHEN 1 THEN N'Assistant'
            WHEN 2 THEN N'System'
            ELSE        N'Unknown'
        END                                                         AS LastMessageRoleLabel,
        LEFT(lastMsg.Content, 500)                                  AS LastMessageContent,
        lastMsg.CreatedAt                                           AS LastMessageAt,

        c.CreatedAt                                                 AS ConversationCreatedAt,
        c.ModifiedAt                                                AS ConversationModifiedAt

    FROM dbo.Conversations AS c

    INNER JOIN dbo.Users AS u
        ON u.Id = c.UserId
        AND u.IsDeleted = 0

    -- Message count per conversation
    LEFT JOIN (
        SELECT
            ConversationId,
            COUNT(*) AS MessageCount
        FROM dbo.ConversationMessages
        GROUP BY ConversationId
    ) AS mc
        ON mc.ConversationId = c.Id

    -- Most recent message per conversation
    LEFT JOIN dbo.ConversationMessages AS lastMsg
        ON lastMsg.Id = (
            SELECT TOP 1 Id
            FROM dbo.ConversationMessages AS cm
            WHERE cm.ConversationId = c.Id
            ORDER BY cm.CreatedAt DESC
        )

    WHERE
        c.IsDeleted = 0;
