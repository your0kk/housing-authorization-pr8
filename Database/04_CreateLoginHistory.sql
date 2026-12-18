USE HousingManagementDB;
GO

IF OBJECT_ID(N'dbo.LoginHistory', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.LoginHistory
    (
        Id int IDENTITY(1,1) CONSTRAINT PK_LoginHistory PRIMARY KEY,
        UserLogin nvarchar(50) NOT NULL,
        AttemptTime datetime NOT NULL,
        IsSuccess bit NOT NULL,
        FailReason nvarchar(100) NULL
    );
END;
