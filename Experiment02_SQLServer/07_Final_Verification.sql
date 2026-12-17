USE WiproLibraryDB;
GO

-- Verify tables
SELECT name AS TableName
FROM sys.tables
ORDER BY name;

-- Verify database users
SELECT name, type_desc
FROM sys.database_principals
WHERE name IN ('LibrarianUser', 'MemberUser');

-- Verify permissions
SELECT
    USER_NAME(grantee_principal_id) AS UserName,
    OBJECT_NAME(major_id) AS TableName,
    permission_name AS Permission,
    state_desc AS PermissionStatus
FROM sys.database_permissions
WHERE USER_NAME(grantee_principal_id)
    IN ('LibrarianUser', 'MemberUser');

-- Verify trigger
SELECT name, is_disabled
FROM sys.triggers
WHERE parent_id = OBJECT_ID('dbo.Books');

-- Verify audit operations
SELECT ActionType, COUNT(*) AS TotalOperations
FROM dbo.BooksAudit
GROUP BY ActionType;

-- Verify indexes
SELECT
    name AS IndexName,
    type_desc AS IndexType
FROM sys.indexes
WHERE object_id = OBJECT_ID('dbo.Books');

-- Verify view
SELECT *
FROM dbo.vw_MemberIssuedBooks;

-- Verify record counts
SELECT COUNT(*) AS TotalBooks FROM dbo.Books;
SELECT COUNT(*) AS TotalMembers FROM dbo.Members;
SELECT COUNT(*) AS TotalIssues FROM dbo.BookIssues;
SELECT COUNT(*) AS TotalAuditRecords FROM dbo.BooksAudit;
GO