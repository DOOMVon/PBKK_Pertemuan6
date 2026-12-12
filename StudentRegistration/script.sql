IF DB_ID('StudentRegistrationDB') IS NULL
    CREATE DATABASE StudentRegistrationDB;
GO

USE StudentRegistrationDB;
GO

IF OBJECT_ID('dbo.Students', 'U') IS NOT NULL DROP TABLE dbo.Students;
IF OBJECT_ID('dbo.Programs', 'U') IS NOT NULL DROP TABLE dbo.Programs;
GO

CREATE TABLE dbo.Programs
(
    ProgramId   INT IDENTITY(1,1) NOT NULL,
    ProgramCode VARCHAR(10)       NOT NULL,
    ProgramName NVARCHAR(100)     NOT NULL,
    IsActive    BIT               NOT NULL CONSTRAINT DF_Programs_IsActive DEFAULT (1),
    CONSTRAINT PK_Programs PRIMARY KEY (ProgramId),
    CONSTRAINT UQ_Programs_Code UNIQUE (ProgramCode)
);
GO

CREATE TABLE dbo.Students
(
    StudentId INT IDENTITY(1,1) NOT NULL,
    NIM       VARCHAR(12)       NOT NULL,
    Name      NVARCHAR(100)     NOT NULL,
    ProgramId INT               NOT NULL,
    Gender    NVARCHAR(10)      NOT NULL,
    CreatedAt DATETIME2         NOT NULL CONSTRAINT DF_Students_CreatedAt DEFAULT (SYSDATETIME()),
    UpdatedAt DATETIME2         NULL,
    CONSTRAINT PK_Students PRIMARY KEY (StudentId),
    CONSTRAINT UQ_Students_NIM UNIQUE (NIM),
    CONSTRAINT CK_Students_Gender CHECK (Gender IN (N'Laki-laki', N'Perempuan')),
    CONSTRAINT FK_Students_Programs FOREIGN KEY (ProgramId)
        REFERENCES dbo.Programs (ProgramId)
);
GO

CREATE INDEX IX_Students_ProgramId ON dbo.Students (ProgramId);
GO

INSERT INTO dbo.Programs (ProgramCode, ProgramName) VALUES
    ('TI',  N'Teknik Informatika'),
    ('SI',  N'Sistem Informasi'),
    ('MNJ', N'Manajemen'),
    ('AKT', N'Akuntansi');
GO

INSERT INTO dbo.Students (NIM, Name, ProgramId, Gender) VALUES
    ('5025241238', N'Malvin Jonathan', 1, N'Laki-laki'),
    ('5025241001', N'Anindya Paramita', 2, N'Perempuan'),
    ('5025241002', N'Rangga Pratama',  1, N'Laki-laki');
GO
