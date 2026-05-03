
CREATE VIEW [audit].[VDDL_EVENTS]
AS
   SELECT
      IdLog
      ,[Log].value('(//EventType)[1]', 'sysname') EventType
      ,[Log].value('(//PostTime)[1]', 'datetime') PostTime
      ,[Log].value('(//SPID)[1]', 'int') SPID
      ,[Log].value('(//ServerName)[1]', 'sysname') ServerName
      ,[Log].value('(//LoginName)[1]', 'sysname') LoginName
      ,[Log].value('(//UserName)[1]', 'sysname') UserName
      ,[Log].value('(//DatabaseName)[1]', 'sysname') DatabaseName
      ,[Log].value('(//SchemaName)[1]', 'sysname') SchemaName
      ,[Log].value('(//ObjectName)[1]', 'sysname') ObjectName
      ,[Log].value('(//ObjectType)[1]', 'sysname') ObjectType
      ,[Log].value('(//AlterTableActionList)[1]', 'sysname') AlterTableActionList
      ,[Log].value('(//TSQLCommand/CommandText)[1]', 'nvarchar(max)') CommandText
   FROM [audit].[DDL_EVENTS]