USE WiproLibraryDB;
GO

-- Create database users
CREATE USER LibrarianUser WITHOUT LOGIN;
CREATE USER MemberUser WITHOUT LOGIN;
GO

-- Librarian permissions
GRANT SELECT, INSERT, UPDATE, DELETE
ON dbo.Books TO LibrarianUser;

GRANT SELECT, INSERT, UPDATE
ON dbo.BookIssues TO LibrarianUser;

GRANT SELECT
ON dbo.Members TO LibrarianUser;

-- Member permissions
GRANT SELECT ON dbo.Books TO MemberUser;

GRANT UPDATE ON dbo.Books TO MemberUser;

REVOKE UPDATE ON dbo.Books FROM MemberUser;
GO

-- Verify permissions
SELECT
    USER_NAME(grantee_principal_id) AS UserName,
    OBJECT_NAME(major_id) AS TableName,
    permission_name AS Permission,
    state_desc AS PermissionStatus
FROM sys.database_permissions
WHERE USER_NAME(grantee_principal_id)
    IN ('LibrarianUser', 'MemberUser')
ORDER BY UserName, TableName, Permission;
GO

-- Verify effective permissions
EXECUTE AS USER = 'MemberUser';

SELECT
    USER_NAME() AS CurrentUser,
    HAS_PERMS_BY_NAME(
        'dbo.Books', 'OBJECT', 'SELECT'
    ) AS CanSelect,
    HAS_PERMS_BY_NAME(
        'dbo.Books', 'OBJECT', 'UPDATE'
    ) AS CanUpdate;

REVERT;
GO