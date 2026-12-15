/*
 CUSTOMER SUPPORT / HELPDESK DATABASE
 SQL Server / SQL Server Express LocalDB - Phase One
*/
IF DB_ID(N'CustomerSupportHelpdeskDB') IS NULL
    CREATE DATABASE CustomerSupportHelpdeskDB;
GO
USE CustomerSupportHelpdeskDB;
GO

CREATE TABLE dbo.Users (
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    FullName NVARCHAR(120) NOT NULL,
    Email NVARCHAR(150) NULL,
    UserRole NVARCHAR(30) NOT NULL DEFAULT N'SupportAgent',
    IsActive BIT NOT NULL DEFAULT 1,
    DateCreated DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(),
    CONSTRAINT CK_Users_Role CHECK (UserRole IN (N'Administrator', N'SupportAgent'))
);
GO

CREATE TABLE dbo.Customers (
    CustomerId INT IDENTITY(1,1) PRIMARY KEY,
    CustomerName NVARCHAR(120) NOT NULL,
    CustomerEmail NVARCHAR(150) NULL,
    CustomerPhone NVARCHAR(30) NULL,
    DateRegistered DATETIME2(0) NOT NULL DEFAULT SYSDATETIME()
);
GO

CREATE TABLE dbo.Tickets (
    TicketId INT IDENTITY(1,1) PRIMARY KEY,
    CustomerId INT NOT NULL,
    TicketTitle NVARCHAR(150) NOT NULL,
    TicketDescription NVARCHAR(MAX) NOT NULL,
    TicketPriority NVARCHAR(10) NOT NULL DEFAULT N'Medium',
    TicketStatus NVARCHAR(20) NOT NULL DEFAULT N'Open',
    DateCreated DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(),
    AssignedAgentId INT NULL,
    FirstResponseTime DATETIME2(0) NULL,
    ResolutionTime DATETIME2(0) NULL,
    ResolutionNotes NVARCHAR(MAX) NULL,
    CONSTRAINT FK_Tickets_Customers FOREIGN KEY (CustomerId)
        REFERENCES dbo.Customers(CustomerId),
    CONSTRAINT FK_Tickets_Agents FOREIGN KEY (AssignedAgentId)
        REFERENCES dbo.Users(UserId),
    CONSTRAINT CK_Tickets_Priority CHECK
        (TicketPriority IN (N'Low', N'Medium', N'High', N'Urgent')),
    CONSTRAINT CK_Tickets_Status CHECK
        (TicketStatus IN (N'Open', N'In Progress', N'Resolved', N'Closed')),
    CONSTRAINT CK_Tickets_ResponseTime CHECK
        (FirstResponseTime IS NULL OR FirstResponseTime >= DateCreated),
    CONSTRAINT CK_Tickets_ResolutionTime CHECK
        (ResolutionTime IS NULL OR ResolutionTime >= DateCreated)
);
GO

CREATE TABLE dbo.TicketResponses (
    ResponseId INT IDENTITY(1,1) PRIMARY KEY,
    TicketId INT NOT NULL,
    RespondedByUserId INT NOT NULL,
    ResponseMessage NVARCHAR(MAX) NOT NULL,
    ResponseDateTime DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(),
    CONSTRAINT FK_Responses_Tickets FOREIGN KEY (TicketId)
        REFERENCES dbo.Tickets(TicketId),
    CONSTRAINT FK_Responses_Users FOREIGN KEY (RespondedByUserId)
        REFERENCES dbo.Users(UserId)
);
GO

CREATE INDEX IX_Tickets_Status ON dbo.Tickets(TicketStatus);
CREATE INDEX IX_Tickets_Priority ON dbo.Tickets(TicketPriority);
CREATE INDEX IX_Tickets_CustomerId ON dbo.Tickets(CustomerId);
CREATE INDEX IX_Tickets_AssignedAgentId ON dbo.Tickets(AssignedAgentId);
GO

-- Add an administrator account placeholder.
-- Replace PasswordHash with a securely generated hash before real use.
INSERT INTO dbo.Users (Username, PasswordHash, FullName, UserRole)
VALUES (N'admin', N'REPLACE_WITH_SECURE_PASSWORD_HASH',
        N'System Administrator', N'Administrator');
GO

SELECT TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;
GO
