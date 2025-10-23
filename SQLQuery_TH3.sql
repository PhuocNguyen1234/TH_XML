CREATE DATABASE UTE;
GO
USE UTE;
GO

CREATE TABLE student(
    scode VARCHAR(10) PRIMARY KEY,
    sname NVARCHAR(100),
    class NVARCHAR(50),
    address NVARCHAR(200)
);
CREATE TABLE [user] (
    id INT PRIMARY KEY,       
    username NVARCHAR(50),    
    password NVARCHAR(50),    
    role NVARCHAR(50)         
);

select *from student
select *from [user]