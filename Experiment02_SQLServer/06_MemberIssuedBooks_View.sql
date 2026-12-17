USE WiproLibraryDB;
GO

CREATE OR ALTER VIEW dbo.vw_MemberIssuedBooks
AS
SELECT
    m.MemberID,
    m.MemberName,
    m.Email,
    b.BookID,
    b.Title AS BookTitle,
    b.Author,
    bi.IssueDate,
    bi.ReturnDate,
    CASE
        WHEN bi.ReturnDate IS NULL THEN 'Issued'
        ELSE 'Returned'
    END AS IssueStatus
FROM dbo.BookIssues bi
INNER JOIN dbo.Members m
    ON bi.MemberID = m.MemberID
INNER JOIN dbo.Books b
    ON bi.BookID = b.BookID;
GO

-- Display issued books
SELECT *
FROM dbo.vw_MemberIssuedBooks;
GO