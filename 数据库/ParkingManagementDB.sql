-- 使用目标数据库
USE ParkingManagementDB;
GO

-- 1. 创建用户表 (Users)
-- Role: 'User' 代表普通用户, 'Admin' 代表管理员
CREATE TABLE Users (
    UserID INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(50) NOT NULL UNIQUE,
    Password NVARCHAR(50) NOT NULL,
    FullName NVARCHAR(100),
    LicensePlate NVARCHAR(20) UNIQUE,
    RegistrationDate DATETIME DEFAULT GETDATE(),
    Role NVARCHAR(10) NOT NULL CHECK (Role IN ('User', 'Admin'))
);
GO

-- 2. 创建车位表 (ParkingSpaces)
CREATE TABLE ParkingSpaces (
    SpaceID INT PRIMARY KEY IDENTITY(1,1),
    SpaceNumber NVARCHAR(10) NOT NULL UNIQUE,
    IsOccupied BIT NOT NULL DEFAULT 0, -- 0 for Available, 1 for Occupied
    LocationArea NVARCHAR(50) -- 例如 'A区', 'B区'
);
GO

-- 3. 创建停车记录表 (ParkingRecords)
-- Fee: 费用，可以允许为空，在车辆离开时计算并更新
CREATE TABLE ParkingRecords (
    RecordID INT PRIMARY KEY IDENTITY(1,1),
    SpaceID INT FOREIGN KEY REFERENCES ParkingSpaces(SpaceID),
    UserID INT FOREIGN KEY REFERENCES Users(UserID),
    EntryTime DATETIME NOT NULL,
    ExitTime DATETIME,
    Fee DECIMAL(10, 2)
);
GO

-- 插入测试数据 --

-- 插入管理员用户 (密码: admin123)
INSERT INTO Users (Username, Password, FullName, LicensePlate, Role)
VALUES ('admin', 'admin123', '系统管理员', 'ADMIN01', 'Admin');

-- 插入普通用户 (密码: user123, user456, user789)
INSERT INTO Users (Username, Password, FullName, LicensePlate, Role)
VALUES
('zhangsan', 'user123', '张三', '京A88888', 'User'),
('lisi', 'user456', '李四', '沪B66666', 'User'),
('wangwu', 'user789', '王五', '粤C12345', 'User');
GO

-- 插入停车位数据
INSERT INTO ParkingSpaces (SpaceNumber, IsOccupied, LocationArea)
VALUES
('A01', 1, 'A区'), -- 假设A01被占用
('A02', 0, 'A区'),
('A03', 0, 'A区'),
('B01', 0, 'B区'),
('B02', 1, 'B区'), -- 假设B02被占用
('B03', 0, 'B区'),
('C01', 0, 'C区');
GO

-- 插入停车记录数据
-- 假设张三的车(京A88888)停在A01车位
INSERT INTO ParkingRecords(SpaceID, UserID, EntryTime)
VALUES (1, 2, DATEADD(hour, -2, GETDATE())); -- 假设2小时前进入

-- 假设李四的车(沪B66666)停在B02车位
INSERT INTO ParkingRecords(SpaceID, UserID, EntryTime)
VALUES (5, 3, DATEADD(hour, -5, GETDATE())); -- 假设5小时前进入

-- 插入一条已完成的历史记录
INSERT INTO ParkingRecords(SpaceID, UserID, EntryTime, ExitTime, Fee)
VALUES (4, 4, '2025-06-20 08:00:00', '2025-06-20 10:30:00', 12.50);
GO

PRINT '数据库表结构和测试数据创建成功！';