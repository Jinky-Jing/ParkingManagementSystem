-- 添加Status列到ParkingRecords表
IF NOT EXISTS(SELECT * FROM sys.columns 
              WHERE Name = N'Status' AND Object_ID = Object_ID(N'ParkingRecords'))
BEGIN
    -- 添加Status列，默认值为'Parked'
    ALTER TABLE ParkingRecords 
    ADD Status NVARCHAR(20) NOT NULL DEFAULT 'Parked';

    -- 更新所有已有的记录
    -- 没有出场时间的记录设置为"停车中"，有出场时间的记录设置为"已完成"
    UPDATE ParkingRecords 
    SET Status = 
        CASE 
            WHEN ExitTime IS NULL THEN 'Parked' 
            ELSE 'Completed' 
        END;

    PRINT '已成功添加Status字段到ParkingRecords表';
END
ELSE
BEGIN
    PRINT 'Status字段已存在于ParkingRecords表中';
END 