USE WiproLibraryDB;
GO

-- Insert sample books
INSERT INTO dbo.Books
(Title, Author, Category, AvailableCopies)
VALUES
('Clean Code', 'Robert Martin', 'Programming', 10),
('Design Patterns', 'Erich Gamma', 'Programming', 8),
('Database Systems', 'Ramez Elmasri', 'Database', 12),
('Computer Networks', 'Andrew Tanenbaum', 'Networking', 6),
('Artificial Intelligence', 'Stuart Russell', 'AI', 5);
GO

-- Insert sample members
INSERT INTO dbo.Members
(MemberName, Email, Phone)
VALUES
('Arun', 'arun@example.com', '9000000001'),
('Priya', 'priya@example.com', '9000000002'),
('Kavin', 'kavin@example.com', '9000000003');
GO

-- Issue books to members
INSERT INTO dbo.BookIssues
(BookID, MemberID, IssueDate, ReturnDate)
VALUES
(1, 1, '2026-12-15', NULL),
(2, 2, '2026-12-16', NULL),
(3, 3, '2026-12-17', NULL);
GO

-- Test audit trigger
DECLARE @TestBookID INT;

INSERT INTO dbo.Books
(Title, Author, Category, AvailableCopies)
VALUES
('Trigger Test Book', 'Test Author', 'Testing', 5);

SET @TestBookID = SCOPE_IDENTITY();

UPDATE dbo.Books
SET AvailableCopies = 15
WHERE BookID = @TestBookID;

DELETE FROM dbo.Books
WHERE BookID = @TestBookID;

SELECT *
FROM dbo.BooksAudit
WHERE BookID = @TestBookID
ORDER BY AuditID;
GO

-- Generate 10000 records for index testing
;WITH Numbers AS
(
    SELECT TOP (10000)
        ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS N
    FROM sys.all_objects a
    CROSS JOIN sys.all_objects b
)
INSERT INTO dbo.Books
(Title, Author, Category, AvailableCopies)
SELECT
    CONCAT('Performance Book ', N),
    'Sample Author',
    'PerformanceTest',
    10
FROM Numbers;
GO

SELECT * FROM dbo.Books;
SELECT * FROM dbo.Members;
SELECT * FROM dbo.BookIssues;
GO