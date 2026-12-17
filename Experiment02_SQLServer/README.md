# Experiment 02 - SQL Server Library Management System

## Aim

To implement DCL commands, triggers, clustered and
non-clustered indexes, and views using SQL Server.

## Technologies

- Microsoft SQL Server
- SQL Server Management Studio (SSMS)
- T-SQL
- Git and GitHub

## Database

WiproLibraryDB

## Tables

- Books
- Members
- BookIssues
- BooksAudit

## Features

- Database and table creation
- Role-specific database user permissions
- GRANT and REVOKE commands
- INSERT, UPDATE and DELETE audit trigger
- Clustered and non-clustered indexes
- Query execution plan comparison
- Member issued books view

## Database Users

LibrarianUser:
Can manage books and book issue records.

MemberUser:
Can read books but cannot update them.

## Execution

Execute SQL files 01 to 07 in numerical order
on a fresh lab database.

Enable Include Actual Execution Plan in SSMS
using Ctrl+M for index performance testing.

## Observed Results

- Four database tables created.
- Two database users created.
- Member SELECT permission verified.
- Member UPDATE permission revoked.
- Audit trigger created successfully.
- Clustered primary key index verified.
- Member issued books view returned three records.

## Pending Verification

- Audit records for INSERT, UPDATE and DELETE.
- Non-clustered index verification.
- Actual execution plan and logical read comparison.

## Evidence

Execution screenshots are stored in the Screenshots folder.