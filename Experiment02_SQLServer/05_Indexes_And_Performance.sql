USE WiproLibraryDB;
GO

-- Verify existing clustered index
SELECT
    name AS IndexName,
    type_desc AS IndexType,
    is_primary_key AS IsPrimaryKey
FROM sys.indexes
WHERE object_id = OBJECT_ID('dbo.Books');
GO

-- Remove test index if it already exists
DROP INDEX IF EXISTS IX_Books_Title ON dbo.Books;
GO

-- Performance BEFORE non-clustered index
SET STATISTICS IO ON;
SET STATISTICS TIME ON;

SELECT BookID, Title, Author, AvailableCopies
FROM dbo.Books
WHERE Title = 'Performance Book 5000';

SET STATISTICS IO OFF;
SET STATISTICS TIME OFF;
GO

-- Create non-clustered covering index
CREATE NONCLUSTERED INDEX IX_Books_Title
ON dbo.Books(Title)
INCLUDE (Author, AvailableCopies);
GO

-- Verify both indexes
SELECT
    name AS IndexName,
    type_desc AS IndexType,
    is_primary_key AS IsPrimaryKey
FROM sys.indexes
WHERE object_id = OBJECT_ID('dbo.Books');
GO

-- Performance AFTER non-clustered index
SET STATISTICS IO ON;
SET STATISTICS TIME ON;

SELECT BookID, Title, Author, AvailableCopies
FROM dbo.Books
WHERE Title = 'Performance Book 5000';

SET STATISTICS IO OFF;
SET STATISTICS TIME OFF;
GO