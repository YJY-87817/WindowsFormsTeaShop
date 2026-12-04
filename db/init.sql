-- myteashop 測試資料庫初始化
-- 欄位順序需與程式中 "insert into ... values(...)" 一致

IF DB_ID(N'myteashop') IS NULL
    CREATE DATABASE myteashop;
GO

USE myteashop;
GO

IF OBJECT_ID(N'dbo.teaitem', N'U') IS NULL
CREATE TABLE dbo.teaitem (
    id       INT IDENTITY(1,1) PRIMARY KEY,
    pname    NVARCHAR(50) NOT NULL,
    price    INT NOT NULL,
    for_sale BIT NOT NULL
);

IF OBJECT_ID(N'dbo.milkteaitem', N'U') IS NULL
CREATE TABLE dbo.milkteaitem (
    id       INT IDENTITY(1,1) PRIMARY KEY,
    pname    NVARCHAR(50) NOT NULL,
    price    INT NOT NULL,
    for_sale BIT NOT NULL
);

IF OBJECT_ID(N'dbo.otherteaitem', N'U') IS NULL
CREATE TABLE dbo.otherteaitem (
    id       INT IDENTITY(1,1) PRIMARY KEY,
    pname    NVARCHAR(50) NOT NULL,
    price    INT NOT NULL,
    for_sale BIT NOT NULL
);

-- 加料
IF OBJECT_ID(N'dbo.Add_item1', N'U') IS NULL
CREATE TABLE dbo.Add_item1 (
    id       INT IDENTITY(1,1) PRIMARY KEY,
    pname    NVARCHAR(50) NOT NULL,
    price    INT NOT NULL,
    for_sale BIT NOT NULL
);

-- 加味
IF OBJECT_ID(N'dbo.Add_item2', N'U') IS NULL
CREATE TABLE dbo.Add_item2 (
    id       INT IDENTITY(1,1) PRIMARY KEY,
    pname    NVARCHAR(50) NOT NULL,
    price    INT NOT NULL,
    for_sale BIT NOT NULL
);

IF OBJECT_ID(N'dbo.Orders', N'U') IS NULL
CREATE TABLE dbo.Orders (
    OrderID INT IDENTITY(1,1) PRIMARY KEY,
    NumCup  INT NOT NULL,
    LargeC  INT NOT NULL,
    SmallC  INT NOT NULL,
    Price   INT NOT NULL,
    Pbag    BIT NOT NULL,
    DayTime DATETIME NOT NULL
);

IF OBJECT_ID(N'dbo.OrderDetail', N'U') IS NULL
CREATE TABLE dbo.OrderDetail (
    id        INT IDENTITY(1,1) PRIMARY KEY,
    teaname   NVARCHAR(50) NOT NULL,
    ecocup    BIT NOT NULL,
    cupsize   BIT NOT NULL,
    price     INT NOT NULL,
    cup       INT NOT NULL,
    pricefull INT NOT NULL,
    sugar     NVARCHAR(20) NOT NULL,
    ice       NVARCHAR(20) NOT NULL,
    add_1     NVARCHAR(20) NULL,
    add_2     NVARCHAR(20) NULL,
    OrderID   INT NOT NULL
);
GO

-- 預設品項 (資料表為空時才加入)
IF NOT EXISTS (SELECT 1 FROM dbo.teaitem)
INSERT INTO dbo.teaitem (pname, price, for_sale) VALUES
    (N'紅茶', 30, 1), (N'綠茶', 30, 1), (N'青茶', 30, 1), (N'烏龍茶', 35, 1),
    (N'四季春', 35, 1), (N'鐵觀音', 40, 1);

IF NOT EXISTS (SELECT 1 FROM dbo.milkteaitem)
INSERT INTO dbo.milkteaitem (pname, price, for_sale) VALUES
    (N'奶茶', 45, 1), (N'綠奶茶', 45, 1), (N'烏龍奶茶', 50, 1),
    (N'紅茶拿鐵', 60, 1), (N'鐵觀音拿鐵', 65, 1);

IF NOT EXISTS (SELECT 1 FROM dbo.otherteaitem)
INSERT INTO dbo.otherteaitem (pname, price, for_sale) VALUES
    (N'檸檬汁', 50, 1), (N'冬瓜茶', 30, 1), (N'洛神花茶', 40, 1), (N'可可', 55, 1);

-- 第一筆必須是「不加」(空白, 0 元), 程式以索引 0 當作預設值
IF NOT EXISTS (SELECT 1 FROM dbo.Add_item1)
INSERT INTO dbo.Add_item1 (pname, price, for_sale) VALUES
    (N'', 0, 1), (N'珍珠', 10, 1), (N'波霸', 10, 1), (N'椰果', 10, 1),
    (N'珍波椰', 15, 1), (N'燕麥', 10, 1);

IF NOT EXISTS (SELECT 1 FROM dbo.Add_item2)
INSERT INTO dbo.Add_item2 (pname, price, for_sale) VALUES
    (N'', 0, 1), (N'梅子', 20, 1), (N'8冰', 25, 1), (N'旺來', 20, 1),
    (N'柚子', 20, 1), (N'鮮柚', 30, 1);
GO

PRINT N'myteashop 資料庫初始化完成';
