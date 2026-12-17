USE WiproLibraryDB;
GO

CREATE OR ALTER TRIGGER dbo.trg_BooksAudit
ON dbo.Books
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.BooksAudit
    (
        BookID,
        ActionType,
        OldData,
        NewData,
        ChangedBy,
        ChangedAt
    )
    SELECT
        COALESCE(i.BookID, d.BookID),

        CASE
            WHEN d.BookID IS NULL THEN 'INSERT'
            WHEN i.BookID IS NULL THEN 'DELETE'
            ELSE 'UPDATE'
        END,

        CASE WHEN d.BookID IS NOT NULL THEN
        (
            SELECT
                d.Title,
                d.Author,
                d.Category,
                d.AvailableCopies
            FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
        )
        END,

        CASE WHEN i.BookID IS NOT NULL THEN
        (
            SELECT
                i.Title,
                i.Author,
                i.Category,
                i.AvailableCopies
            FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
        )
        END,

        USER_NAME(),
        SYSDATETIME()

    FROM inserted i
    FULL OUTER JOIN deleted d
        ON i.BookID = d.BookID;
END;
GO