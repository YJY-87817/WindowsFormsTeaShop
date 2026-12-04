-- 資料庫測試: 用程式中實際使用的 SQL 檢查資料表結構
-- 全部在交易中執行, 最後 ROLLBACK, 不會留下測試資料
-- 任何檢查失敗會 THROW, sqlcmd -b 會回傳非 0 結束碼
USE myteashop;
SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRAN;

-- 結帳 (OrderRepository.Save): 新增訂單並取得編號
DECLARE @newid INT;
INSERT INTO Orders (NumCup, LargeC, SmallC, Price, Pbag, DayTime) VALUES (3, 2, 1, 137, 1, GETDATE());
SELECT @newid = CAST(SCOPE_IDENTITY() AS INT);
IF @newid IS NULL THROW 50001, N'新增訂單後沒有取得訂單編號', 1;

-- 結帳 (OrderRepository.Save): 新增訂單明細 (id 自動編號)
INSERT INTO OrderDetail (teaname, ecocup, cupsize, price, cup, pricefull, sugar, ice, add_1, add_2, OrderID)
    VALUES (N'紅茶', 0, 1, 30, 2, 80, N'無糖', N'少冰', N'珍珠', N'', @newid);
INSERT INTO OrderDetail (teaname, ecocup, cupsize, price, cup, pricefull, sugar, ice, add_1, add_2, OrderID)
    VALUES (N'奶茶', 1, 0, 45, 1, 55, N'半糖', N'去冰', N'', N'梅子', @newid);

-- 每日營收 (OrderRepository.GetDailySummary)
DECLARE @start DATETIME = CAST(CAST(GETDATE() AS DATE) AS DATETIME);
DECLARE @cups INT, @total INT, @eco INT;
SELECT @cups = SUM(cup), @total = SUM(pricefull), @eco = SUM(CASE WHEN ecocup = 1 THEN cup ELSE 0 END)
FROM OrderDetail join Orders on Orders.OrderID = OrderDetail.OrderID
where Daytime >= @start and DayTime < DATEADD(DAY, 1, @start) and Orders.OrderID = @newid;
IF @cups <> 3 THROW 50002, N'每日營收杯數錯誤', 1;
IF @total <> 135 THROW 50003, N'每日營收總額錯誤', 1;
IF @eco <> 1 THROW 50004, N'環保杯數錯誤', 1;

-- 品項管理 (MenuRepository): 新增品項並暫停販售
INSERT INTO teaitem (pname, price, for_sale) VALUES (N'測試茶', 25, 1);
IF NOT EXISTS (SELECT 1 FROM teaitem where for_sale = 1 AND pname = N'測試茶')
    THROW 50005, N'新增品項失敗', 1;
UPDATE teaitem SET for_sale = 0 WHERE pname = N'測試茶';
IF EXISTS (SELECT 1 FROM teaitem where for_sale = 1 AND pname = N'測試茶')
    THROW 50006, N'暫停販售後仍出現在販售清單', 1;
-- 品項管理 (MenuRepository.UpdatePrice): 修改價格
UPDATE teaitem SET price = 32 WHERE pname = N'測試茶';
IF NOT EXISTS (SELECT 1 FROM teaitem WHERE pname = N'測試茶' AND price = 32)
    THROW 50010, N'修改價格失敗', 1;

-- 訂單管理 (OrderRepository.ListByDate): 列出當日訂單
IF NOT EXISTS (SELECT OrderID FROM Orders
               WHERE DayTime >= CAST(GETDATE() AS DATE) AND DayTime < DATEADD(DAY, 1, CAST(GETDATE() AS DATE))
                 AND OrderID = @newid)
    THROW 50011, N'當日訂單清單查無剛結帳的訂單', 1;

-- 訂單查詢 (OrderRepository.Delete): 刪除訂單及明細
DELETE FROM Orders WHERE OrderID = @newid;
DELETE FROM OrderDetail WHERE OrderID = @newid;
IF EXISTS (SELECT 1 FROM OrderDetail WHERE OrderID = @newid) THROW 50007, N'刪除訂單明細失敗', 1;

-- 預設資料: 加料/加味第一筆必須是「不加」
IF (SELECT TOP 1 pname FROM Add_item1 WHERE for_sale = 1 ORDER BY id) <> N''
    THROW 50008, N'Add_item1 第一筆不是「不加」', 1;
IF (SELECT TOP 1 pname FROM Add_item2 WHERE for_sale = 1 ORDER BY id) <> N''
    THROW 50009, N'Add_item2 第一筆不是「不加」', 1;

ROLLBACK;
PRINT N'資料庫測試全部通過';
