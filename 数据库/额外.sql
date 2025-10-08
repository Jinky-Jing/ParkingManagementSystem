USE ParkingManagementDB;
GO

-- 插入一个用于处理临时车辆/现金支付的特殊用户
-- 确保该用户名和车牌号是唯一的
INSERT INTO Users (Username, Password, FullName, LicensePlate, Role)
VALUES ('cash_user', 'no_login', '现金/临时用户', 'CASH0000', 'User');
GO