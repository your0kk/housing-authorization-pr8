USE HousingManagementDB
GO

SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF OBJECT_ID(N'dbo.Roles', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Roles
    (
        RoleID int NOT NULL CONSTRAINT PK_Roles PRIMARY KEY,
        RoleCode varchar(20) NOT NULL CONSTRAINT UQ_Roles_RoleCode UNIQUE
    );

    INSERT INTO dbo.Roles (RoleID, RoleCode)
    VALUES (1, 'Resident'), (2, 'Dispatcher'), (3, 'Admin');
END;

IF COL_LENGTH(N'dbo.Users', N'RoleID') IS NULL
BEGIN
    ALTER TABLE dbo.Users
        ADD RoleID int NOT NULL CONSTRAINT DF_Users_RoleID DEFAULT (1);

    ALTER TABLE dbo.Users WITH CHECK
        ADD CONSTRAINT FK_Users_Roles FOREIGN KEY (RoleID) REFERENCES dbo.Roles(RoleID);
END;

COMMIT TRANSACTION;
GO
