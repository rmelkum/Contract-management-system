DROP TABLE [User];
DROP TABLE UserRole;
DROP TABLE Contract;
DROP TABLE Employee;
DROP TABLE Company;

CREATE TABLE UserRole(
    Id INT PRIMARY KEY ,
    RoleName NVARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE Company(
    Id INT PRIMARY KEY IDENTITY(100001,1),
    [Name] NVARCHAR(100) UNIQUE NOT NULL,
    Email NVARCHAR(100) NOT NULL,
    PhoneNumber NVARCHAR(30) NOT NULL
);

CREATE TABLE Employee(
    Id INT PRIMARY KEY IDENTITY(100001,1),
    Firstname NVARCHAR(100) NOT NULL,
    Lastname NVARCHAR(100) NOT NULL,
    CompanyId INT,

    FOREIGN KEY (CompanyId) REFERENCES Company(Id)
);

CREATE TABLE [User](
    Id INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(100) UNIQUE NOT NULL,
    PasswordHash NVARCHAR(500) NOT NULL,
    RoleId INT NOT NULL,
    EmployeeId INT UNIQUE NULL,

    FOREIGN KEY (RoleId) REFERENCES UserRole(Id),
    FOREIGN KEY (EmployeeId) REFERENCES Employee(Id)
);

CREATE TABLE Contract(
    Id INT PRIMARY KEY IDENTITY(100001,1),
    EmployeeId INT NOT NULL,
    Position NVARCHAR(100) NOT NULL,
    [Description] NVARCHAR(512),
    StartDate DATE NOT NULL,
    EndDate DATE,
    Wage INT NOT NULL,

    FOREIGN KEY (EmployeeId) REFERENCES Employee(Id)
);

INSERT INTO UserRole(Id,RoleName) VALUES
(1,'User'),
(2,'Admin'),
(3,'SuperAdmin')

SELECT * FROM Company;
SELECT * FROM Employee;
SELECT * FROM [User];
SELECT * FROM Contract;

UPDATE [User] SET RoleId = 3 WHERE Username = 'melkumyanruben' 