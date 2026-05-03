-- =============================================================================
-- Skrypt: Dodanie loginu puli aplikacji IIS do SQL Server
-- =============================================================================
-- Uruchom ten skrypt gdy API jest hostowane na IIS z Windows Authentication
-- w connection stringu (Trusted_Connection=True).
--
-- Zastąp [IIS APPPOOL\www.rag-space.app-api] nazwą swojej puli aplikacji z IIS Managera.
-- Nazwa jest czuła na wielkość liter i musi dokładnie odpowiadać nazwie puli.
-- =============================================================================

USE [master]
GO

IF NOT EXISTS (SELECT 1 FROM sys.server_principals WHERE name = N'IIS APPPOOL\www.rag-space.app-api')
BEGIN
    CREATE LOGIN [IIS APPPOOL\www.rag-space.app-api]
        FROM WINDOWS
        WITH DEFAULT_DATABASE = [AzureAISearchRagHybrid],
             DEFAULT_LANGUAGE = [polski]
    PRINT 'Login [IIS APPPOOL\www.rag-space.app-api] został utworzony.'
END
ELSE
    PRINT 'Login [IIS APPPOOL\www.rag-space.app-api] już istnieje — pominięto.'
GO

USE [AzureAISearchRagHybrid]
GO

IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE name = N'IIS APPPOOL\www.rag-space.app-api')
BEGIN
    CREATE USER [IIS APPPOOL\www.rag-space.app-api]
        FOR LOGIN [IIS APPPOOL\www.rag-space.app-api]
    PRINT 'User [IIS APPPOOL\www.rag-space.app-api] został utworzony.'
END
ELSE
    PRINT 'User [IIS APPPOOL\www.rag-space.app-api] już istnieje — pominięto.'
GO

IF IS_ROLEMEMBER('db_datareader', N'IIS APPPOOL\www.rag-space.app-api') = 0
BEGIN
    ALTER ROLE [db_datareader] ADD MEMBER [IIS APPPOOL\www.rag-space.app-api]
    PRINT 'Rola db_datareader przypisana.'
END
GO

IF IS_ROLEMEMBER('db_datawriter', N'IIS APPPOOL\www.rag-space.app-api') = 0
BEGIN
    ALTER ROLE [db_datawriter] ADD MEMBER [IIS APPPOOL\www.rag-space.app-api]
    PRINT 'Rola db_datawriter przypisana.'
END
GO
