-- Run this script in SQL Server Management Studio or Visual Studio SQL Server Object Explorer.
IF DB_ID(N'Week4StudentsDb') IS NULL
    CREATE DATABASE Week4StudentsDb;
GO

USE Week4StudentsDb;
GO

IF OBJECT_ID(N'dbo.Students', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Students
    (
        StudentId INT IDENTITY(1,1) NOT NULL
            CONSTRAINT PK_Students PRIMARY KEY,
        FullName NVARCHAR(100) NOT NULL,
        Course NVARCHAR(20) NOT NULL,
        YearLevel INT NOT NULL,
        CONSTRAINT CK_Students_YearLevel CHECK (YearLevel BETWEEN 1 AND 4)
    );
END;
GO

-- Optional synthetic sample records. Avoid inserting duplicates if rerunning.
IF NOT EXISTS (SELECT 1 FROM dbo.Students)
BEGIN
    INSERT INTO dbo.Students (FullName, Course, YearLevel)
    VALUES
        (N'Ana Santos', N'BSIT', 2),
        (N'O''Brien', N'BSCS', 1);
END;
GO
