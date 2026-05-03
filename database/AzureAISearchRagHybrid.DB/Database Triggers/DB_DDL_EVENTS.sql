
CREATE TRIGGER [DB_DDL_EVENTS] ON DATABASE
FOR
   DDL_TABLE_VIEW_EVENTS,
   DDL_TRIGGER_EVENTS,
   DDL_PROCEDURE_EVENTS,
   DDL_FUNCTION_EVENTS,
   DDL_GDR_DATABASE_EVENTS,
   DDL_ROLE_EVENTS,
   DDL_USER_EVENTS
AS
   SET NOCOUNT ON
   
   SET ANSI_NULLS ON
   SET ANSI_PADDING ON
   SET ANSI_WARNINGS ON
   SET ARITHABORT ON
   SET CONCAT_NULL_YIELDS_NULL ON
   SET NUMERIC_ROUNDABORT OFF
   SET QUOTED_IDENTIFIER ON

   DECLARE @EventData XML
   DECLARE @ObjectName SYSNAME
   DECLARE @SnapshotStatus INT
   DECLARE @Distributor SYSNAME
   DECLARE @DistribDB SYSNAME
   DECLARE @IsMergePublished BIT
   DECLARE @cmd NVARCHAR(4000)
   
   SET @SnapshotStatus = 2
   
   -- Odczytanie nazwy dystrybutora i bazy danych.
   EXEC master.sys.sp_MSrepl_getdistributorinfo
      @rpcsrvname = @Distributor OUTPUT,
      @distribdb = @DistribDB OUTPUT
   
   -- Czy baza danych jest publikowana (Merge).
   SELECT
      @IsMergePublished = CAST(DATABASEPROPERTYEX(name, 'IsMergePublished') AS BIT)
   FROM master..sysdatabases
   WHERE name = DB_NAME()
   
   -- Log.
   SET @EventData = EventData()
   SET @ObjectName = (SELECT @EventData.value('(/EVENT_INSTANCE/ObjectName)[1]','SYSNAME'))
   
   IF (@DistribDB IS NOT NULL) AND (@IsMergePublished = 1)
   BEGIN
      -- Log ostatniej migawki.
      SET @cmd = '
      SELECT TOP 1
         @RunStatus = runstatus
      FROM '+@DistribDB+'..MSsnapshot_history
      GROUP BY
         runstatus
      ORDER BY
         MAX([time]) DESC'
      
      -- Odczytanie statusu migawki.
      EXEC sp_executesql @cmd, N'@RunStatus INT OUTPUT',
	      @RunStatus = @SnapshotStatus OUTPUT
      
      -- Czy migawka jest uruchomiona? Czy nazwa obiektu rozpoczyna się 'MSmerge'?
      IF (@SnapshotStatus = 2) AND (LEFT(@ObjectName, LEN('MSmerge')) <> 'MSmerge')
         INSERT INTO [audit].[DDL_EVENTS]([Log]) VALUES(@EventData)
   END
   ELSE
   BEGIN
      -- Czy nazwa obiektu rozpoczyna się 'MSmerge'?
      IF (LEFT(@ObjectName, LEN('MSmerge')) <> 'MSmerge')
         INSERT INTO [audit].[DDL_EVENTS]([Log]) VALUES(@EventData)
   END