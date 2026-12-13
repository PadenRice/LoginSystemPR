IF DB_ID(N'LoginDatabase') IS NULL
    CREATE DATABASE LoginDatabase;
GO
USE LoginDatabase;
GO
IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users (
        UserID INT IDENTITY(1,1) PRIMARY KEY,
        Username NVARCHAR(50) NOT NULL UNIQUE,
        PasswordHash NVARCHAR(256) NOT NULL,
        PasswordSalt NVARCHAR(256) NOT NULL
    );
END;
GO
SELECT * FROM dbo.Users;
