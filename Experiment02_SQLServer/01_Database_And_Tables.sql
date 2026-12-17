-- Experiment 02: Library Management System
-- Database and Table Creation

CREATE DATABASE WiproLibraryDB;
GO

USE WiproLibraryDB;
GO

CREATE TABLE dbo.Books
(
    BookID INT IDENTITY(1,1) PRIMARY KEY CLUSTERED,
    Title NVARCHAR(200) NOT NULL,
    Author NVARCHAR(150) NOT NULL,
    Category NVARCHAR(100),
    AvailableCopies INT NOT NULL CHECK (AvailableCopies >= 0)
);
GO

CREATE TABLE dbo.Members
(
    MemberID INT IDENTITY(1,1) PRIMARY KEY,
    MemberName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(150) UNIQUE,
    Phone VARCHAR(15)
);
GO

CREATE TABLE dbo.BookIssues
(
    IssueID INT IDENTITY(1,1) PRIMARY KEY,
    BookID INT NOT NULL,
    MemberID INT NOT NULL,
    IssueDate DATE NOT NULL,
    ReturnDate DATE NULL,

    FOREIGN KEY (BookID)
        REFERENCES dbo.Books(BookID),

    FOREIGN KEY (MemberID)
        REFERENCES dbo.Members(MemberID),

    CHECK (ReturnDate IS NULL OR ReturnDate >= IssueDate)
);
GO

CREATE TABLE dbo.BooksAudit
(
    AuditID INT IDENTITY(1,1) PRIMARY KEY,
    BookID INT NOT NULL,
    ActionType VARCHAR(10) NOT NULL,
    OldData NVARCHAR(MAX),
    NewData NVARCHAR(MAX),
    ChangedBy NVARCHAR(128),
    ChangedAt DATETIME2 DEFAULT SYSDATETIME()
);
GO

-- Verify tables
SELECT name AS TableName
FROM sys.tables
ORDER BY name;