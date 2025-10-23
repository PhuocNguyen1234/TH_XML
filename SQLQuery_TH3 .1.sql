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
INSERT INTO student (scode, sname, class, address) VALUES
('S01', N'Lê Văn Danh', N'XML01', N'Thanh Hóa'),
('S02', N'Nguyễn Thị Thu Hằng', N'XML02', N'Lào Cai'),
('S03', N'Bùi Như Lạc', N'XML02', N'Lai Châu'),
('S04', N'Phạm Văn Tùng', N'XML03', N'Hà Nội'),
('S05', N'Trần Thị Mai', N'XML03', N'Hải Phòng');
select *from student
select *from [user]
