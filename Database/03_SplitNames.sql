USE HousingManagementDB;
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    IF COL_LENGTH('dbo.Accounts', 'PayerName') IS NOT NULL
    BEGIN
        ALTER TABLE dbo.Accounts ADD FirstName nvarchar(100) NULL, LastName nvarchar(100) NULL;

        EXEC sys.sp_executesql N'
            IF EXISTS (
                SELECT 1 FROM dbo.Accounts
                WHERE LTRIM(RTRIM(PayerName)) NOT LIKE N''% %''
                   OR LTRIM(RTRIM(PayerName)) LIKE N''% % %''
            )
                THROW 50001, ''Check payer names before splitting.'', 1;

            UPDATE dbo.Accounts
            SET FirstName = LEFT(n.FullName, CHARINDEX(N'' '', n.FullName) - 1),
                LastName = SUBSTRING(n.FullName, CHARINDEX(N'' '', n.FullName) + 1, 100)
            FROM dbo.Accounts AS a
            CROSS APPLY (VALUES (LTRIM(RTRIM(a.PayerName)))) AS n(FullName);

            ALTER TABLE dbo.Accounts ALTER COLUMN FirstName nvarchar(100) NOT NULL;
            ALTER TABLE dbo.Accounts ALTER COLUMN LastName nvarchar(100) NOT NULL;
            ALTER TABLE dbo.Accounts DROP COLUMN PayerName;
        ';
    END;

    IF COL_LENGTH('dbo.Employees', 'FullName') IS NOT NULL
    BEGIN
        ALTER TABLE dbo.Employees ADD FirstName nvarchar(100) NULL, LastName nvarchar(100) NULL;

        EXEC sys.sp_executesql N'
            IF EXISTS (
                SELECT 1 FROM dbo.Employees
                WHERE LTRIM(RTRIM(FullName)) NOT LIKE N''% %''
                   OR LTRIM(RTRIM(FullName)) LIKE N''% % %''
            )
                THROW 50002, ''Check employee names before splitting.'', 1;

            UPDATE dbo.Employees
            SET FirstName = LEFT(n.FullName, CHARINDEX(N'' '', n.FullName) - 1),
                LastName = SUBSTRING(n.FullName, CHARINDEX(N'' '', n.FullName) + 1, 100)
            FROM dbo.Employees AS e
            CROSS APPLY (VALUES (LTRIM(RTRIM(e.FullName)))) AS n(FullName);

            ALTER TABLE dbo.Employees ALTER COLUMN FirstName nvarchar(100) NOT NULL;
            ALTER TABLE dbo.Employees ALTER COLUMN LastName nvarchar(100) NOT NULL;
            ALTER TABLE dbo.Employees DROP COLUMN FullName;
        ';
    END;

    IF COL_LENGTH('dbo.Accounts', 'MiddleName') IS NULL
        ALTER TABLE dbo.Accounts ADD MiddleName nvarchar(100) NULL;

    IF COL_LENGTH('dbo.Employees', 'MiddleName') IS NULL
        ALTER TABLE dbo.Employees ADD MiddleName nvarchar(100) NULL;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
