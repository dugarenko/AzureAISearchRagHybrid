CREATE TABLE [audit].[DDL_EVENTS] (
    [IdLog] INT IDENTITY (1, 1) NOT NULL,
    [Log]   XML NOT NULL,
    CONSTRAINT [PK_tabLogEvents] PRIMARY KEY CLUSTERED ([IdLog] ASC)
);


GO

CREATE TRIGGER [audit].[trgDDL_EVENTS_DEL_UPD]
   ON [audit].[DDL_EVENTS]
   AFTER DELETE, UPDATE
AS 
BEGIN
   RAISERROR('Nie można modyfikować ani usuwać danych z tabeli [audit].[DDL_EVENTS].', 16 , 1)
   ROLLBACK
END