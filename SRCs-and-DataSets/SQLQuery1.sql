-- College Management System database schema
-- Run once against a new SQL Server database named CollegeDB.
-- Password values must be salted password hashes, never plaintext.

CREATE TABLE tbLogin (
    username VARCHAR(50) NOT NULL PRIMARY KEY,
    password VARCHAR(255) NOT NULL,
    role VARCHAR(50) NULL
);
GO

CREATE TABLE tblDepartment (
    DepID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    DeptName VARCHAR(50) NOT NULL,
    DeptDesc VARCHAR(200) NULL,
    DeptDuration INT NULL
);
GO

CREATE TABLE tblStudent (
    StdID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Stdname VARCHAR(50) NOT NULL,
    StdGender VARCHAR(50) NULL,
    StdDOB DATE NULL,
    StdPhone VARCHAR(50) NULL,
    StdDept INT NULL,
    StdFees INT NULL
);
GO

CREATE TABLE tblTeacher (
    TID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Tname VARCHAR(50) NOT NULL,
    TGender VARCHAR(50) NULL,
    TDOB DATE NULL,
    TPhone VARCHAR(50) NULL,
    TDept INT NULL,
    TAddress VARCHAR(200) NULL
);
GO

CREATE TABLE tblFees (
    FID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    StdID INT NOT NULL,
    Stdname VARCHAR(50) NULL,
    Fdate DATE NULL,
    Amount INT NULL
);
GO

ALTER TABLE tblStudent
ADD CONSTRAINT FK_Student_Department
FOREIGN KEY (StdDept) REFERENCES tblDepartment(DepID);
GO

ALTER TABLE tblTeacher
ADD CONSTRAINT FK_Teacher_Department
FOREIGN KEY (TDept) REFERENCES tblDepartment(DepID);
GO

ALTER TABLE tblFees
ADD CONSTRAINT FK_Fees_Student
FOREIGN KEY (StdID) REFERENCES tblStudent(StdID);
GO

INSERT INTO tblDepartment (DeptName, DeptDesc, DeptDuration)
VALUES ('CS', 'Computer Science', 3),
       ('Civil', 'Civil Engineering', 4);
GO
