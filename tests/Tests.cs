// 自動測試: 以 WindowsFormsApp1.exe 為參考組件, 測試計價、購物車、品項及訂單的資料庫存取
// 執行方式見 tests/run-tests.sh
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using WindowsFormsApp1;
using WindowsFormsApp1.Data;
using WindowsFormsApp1.Models;
using WindowsFormsApp1.Services;

static class Tests
{
    static int 通過 = 0;
    static List<string> 失敗 = new List<string>();

    static void 檢查(string 名稱, object 預期, object 實際)
    {
        if (Equals(預期, 實際))
        {
            通過 += 1;
            Console.WriteLine($"  PASS  {名稱}");
        }
        else
        {
            失敗.Add(名稱);
            Console.WriteLine($"  FAIL  {名稱}: 預期 {預期}, 實際 {實際}");
        }
    }

    static int Main()
    {
        Console.OutputEncoding = new System.Text.UTF8Encoding(false);

        Console.WriteLine("計算單品總價");
        // (單價, 加料, 加味, 大杯, 環保杯, 杯數)
        檢查("大杯 一般杯 不折扣", 80, PricingRules.單品總價(30, 10, 0, true, false, 2));
        檢查("大杯 環保杯 折 10 元", 20, PricingRules.單品總價(30, 0, 0, true, true, 1));
        檢查("小杯 一般杯 折 5 元", 25, PricingRules.單品總價(30, 0, 0, false, false, 1));
        檢查("小杯 環保杯 折 15 元", 15, PricingRules.單品總價(30, 0, 0, false, true, 1));
        檢查("加料加味都計入", 3 * (45 + 10 + 20 - 5), PricingRules.單品總價(45, 10, 20, false, false, 3));
        檢查("單杯價格最低 0 元", 0, PricingRules.單品總價(10, 0, 0, false, true, 2));

        Console.WriteLine("PricingRules");
        檢查("大杯一般杯不折扣", 0, PricingRules.單杯折扣(true, false));
        檢查("大杯環保杯折扣", 10, PricingRules.單杯折扣(true, true));
        檢查("小杯一般杯折扣", 5, PricingRules.單杯折扣(false, false));
        檢查("小杯環保杯折扣", 15, PricingRules.單杯折扣(false, true));
        檢查("訂單總額 不要袋子", 105, PricingRules.訂單總額(new[] { 60, 45 }, false));
        檢查("訂單總額 要袋子", 105 + PricingRules.袋子費用, PricingRules.訂單總額(new[] { 60, 45 }, true));
        檢查("訂單總額 空訂單不收袋子錢", 0, PricingRules.訂單總額(new int[0], true));
        檢查("訂單總額 品項全為 0 元不收袋子錢", 0, PricingRules.訂單總額(new[] { 0, 0 }, true));
        檢查("袋子費用 2 元", 2, PricingRules.袋子費用);

        Console.WriteLine("OrderLine");
        OrderLine 品項 = OrderLine.Create("奶茶", 45, false, true, 2, "半糖", "少冰", "珍珠", 10, "", 0);
        檢查("OrderLine.Create 自動計算小計", 2 * (45 + 10 - 15), 品項.小計);
        檢查("OrderLine 尚未存檔 DetailId 為 0", 0, 品項.DetailId);
        檢查("OrderLine 訂單總額", 品項.小計 + 2, PricingRules.訂單總額(new List<OrderLine> { 品項 }, true));

        檢查("顯示文字", "奶茶(小)×2(環) 半糖 少冰 珍珠 80元", 品項.顯示文字());
        檢查("收據文字", "奶茶(小)×2杯(環) 半糖 少冰 珍珠 80元", 品項.收據文字());
        OrderLine 大杯品項 = OrderLine.Create("紅茶", 30, true, false, 3, "無糖", "去冰", "", 0, "", 0);
        CupCount 杯數統計 = CupCount.From(new List<OrderLine> { 品項, 大杯品項 });
        檢查("杯數統計 總杯數", 5, 杯數統計.總杯數);
        檢查("杯數統計 大杯", 3, 杯數統計.大杯);
        檢查("杯數統計 小杯", 2, 杯數統計.小杯);

        Console.WriteLine("ReceiptFormatter");
        DateTime 時間 = new DateTime(2026, 1, 2, 13, 4, 5);
        List<string> 收據 = ReceiptFormatter.訂單(7, 時間, new List<OrderLine> { 品項, 大杯品項 }, true);
        檢查("訂單檔名", "260102130405_7訂購單.txt", ReceiptFormatter.訂單檔名(7, 時間));
        檢查("收據含訂單編號", true, 收據.Contains("訂單編號 7"));
        檢查("收據含品項", true, 收據.Contains(品項.收據文字()));
        檢查("收據杯數", true, 收據.Contains("共5杯3大2小"));
        檢查("收據袋子", true, 收據.Contains("(塑膠袋 2 元)"));
        檢查("收據總額", true, 收據.Contains($"總共 {品項.小計 + 大杯品項.小計 + 2} 元"));
        檢查("不要袋子時沒有袋子行", false, ReceiptFormatter.訂單(7, 時間, new List<OrderLine> { 品項 }, false).Contains("(塑膠袋 2 元)"));
        SalesSummary 日統計 = new SalesSummary { 訂單數 = 2, 明細筆數 = 2, 總杯數 = 5, 大杯 = 3, 小杯 = 2, 環保杯 = 1, 總額 = 200, 袋子數 = 1 };
        日統計.品項排行.Add(new ProductSales { 品名 = "紅茶", 杯數 = 3, 金額 = 90 });
        日統計.品項排行.Add(new ProductSales { 品名 = "奶茶", 杯數 = 2, 金額 = 110 });
        List<string> 報表 = ReceiptFormatter.營收報表(時間.Date, 時間.Date, 日統計);
        檢查("單日營收檔名", "20260102營收.txt", ReceiptFormatter.營收檔名(時間.Date, 時間.Date));
        檢查("區間營收檔名", "20260102-20260105營收.txt", ReceiptFormatter.營收檔名(時間.Date, 時間.Date.AddDays(3)));
        檢查("單日期間文字", "期間 2026/01/02", 報表[0]);
        檢查("區間期間文字", "2026/01/02 ～ 2026/01/05", ReceiptFormatter.期間(時間.Date, 時間.Date.AddDays(3)));
        檢查("報表含杯數", true, 報表.Contains("訂單 2 筆, 共 5 杯 (3 大 2 小), 環保杯 1 杯"));
        檢查("報表合計含袋子", true, 報表.Contains("合計 202 元"));
        檢查("報表排行第一名", true, 報表.Contains("1. 紅茶 3 杯 90 元"));
        檢查("報表排行第二名", true, 報表.Contains("2. 奶茶 2 杯 110 元"));

        Console.WriteLine("MenuCategory");
        檢查("茶 對應資料表", "teaitem", MenuCategory.茶.TableName());
        檢查("奶茶 對應資料表", "milkteaitem", MenuCategory.奶茶.TableName());
        檢查("無咖啡因 對應資料表", "otherteaitem", MenuCategory.無咖啡因.TableName());
        檢查("加料 對應資料表", "Add_item1", MenuCategory.加料.TableName());
        檢查("加味 對應資料表", "Add_item2", MenuCategory.加味.TableName());
        檢查("加料不是飲品", false, MenuCategory.加料.IsDrink());
        檢查("奶茶是飲品", true, MenuCategory.奶茶.IsDrink());

        Console.WriteLine("OrderCart");
        OrderCart 購物車 = new OrderCart();
        int 事件次數 = 0;
        購物車.Changed += (o, e) => 事件次數 += 1;
        購物車.要袋子 = true;
        檢查("沒有品項時不收袋子錢", 0, 購物車.總額);
        購物車.Add(訂單品項(60));
        購物車.Add(訂單品項(45));
        檢查("要袋子加 2 元", 107, 購物車.總額);
        購物車.要袋子 = false;
        檢查("不要袋子", 105, 購物車.總額);
        購物車.要袋子 = false;
        檢查("袋子設定沒變時不發事件", 4, 事件次數);
        List<OrderLine> 複本 = 購物車.Snapshot();
        購物車.RemoveAt(0);
        檢查("刪除一筆", 45, 購物車.總額);
        檢查("Snapshot 不受之後修改影響", 2, 複本.Count);
        購物車.要袋子 = true;
        購物車.Clear();
        檢查("Clear 保留袋子設定", true, 購物車.要袋子);
        購物車.Add(訂單品項(30));
        購物車.Reset();
        檢查("Reset 清空品項", 0, 購物車.Count);
        檢查("Reset 預設不要袋子", false, 購物車.要袋子);
        檢查("每次修改都發出 Changed", 9, 事件次數);

        Console.WriteLine("MenuCatalog (Docker 資料庫)");
        string 連線字串 = Environment.GetEnvironmentVariable("TEASHOP_DB")
            ?? "Data Source=localhost,1433;Initial Catalog=myteashop;User ID=sa;Password=TeaShop_Dev123!;Encrypt=False";
        Db.ConnectionString = 連線字串;
        MenuCatalog 菜單 = new MenuCatalog();
        int 菜單事件 = 0;
        菜單.Changed += (o, e) => 菜單事件 += 1;
        菜單.Reload();
        檢查("讀取後發出 Changed", 1, 菜單事件);
        檢查("茶類品項數", 資料筆數(連線字串, "teaitem"), 菜單.飲品Of(MenuCategory.茶).Count);
        檢查("奶茶類品項數", 資料筆數(連線字串, "milkteaitem"), 菜單.飲品Of(MenuCategory.奶茶).Count);
        檢查("無咖啡因品項數", 資料筆數(連線字串, "otherteaitem"), 菜單.飲品Of(MenuCategory.無咖啡因).Count);
        檢查("加料數", 資料筆數(連線字串, "Add_item1"), 菜單.加料.Count);
        檢查("加味數", 資料筆數(連線字串, "Add_item2"), 菜單.加味.Count);
        檢查("加料第一筆為「不加」", "", 菜單.加料[0].名稱);
        檢查("加料第一筆 0 元", 0, 菜單.加料[0].價格);
        檢查("加味第一筆為「不加」", "", 菜單.加味[0].名稱);
        檢查("加味第一筆 0 元", 0, 菜單.加味[0].價格);
        int 第一次數量 = 菜單.飲品.Count;
        菜單.Reload();
        檢查("重複更新不會重複加入", 第一次數量, 菜單.飲品.Count);

        Console.WriteLine("MenuRepository (Docker 資料庫)");
        測試MenuRepository(連線字串);

        Console.WriteLine("OrderRepository (Docker 資料庫)");
        測試OrderRepository();

        Console.WriteLine();
        Console.WriteLine($"通過 {通過} 項, 失敗 {失敗.Count} 項");
        return 失敗.Count == 0 ? 0 : 1;
    }

    static void 測試MenuRepository(string 連線字串)
    {
        foreach (MenuCategory 類別 in Enum.GetValues(typeof(MenuCategory)))
        {
            檢查($"{類別} 販售中筆數", 資料筆數(連線字串, 類別.TableName()), MenuRepository.GetAll(類別, true).Count);
        }
        檢查("加料依 id 排序, 第一筆為「不加」", "", MenuRepository.GetAll(MenuCategory.加料)[0].名稱);

        int id = MenuRepository.Add(MenuCategory.茶, "測試茶_repo", 25);
        try
        {
            Product 新品項 = MenuRepository.GetAll(MenuCategory.茶).Find(x => x.Id == id);
            檢查("新增品項", "測試茶_repo 25元 販售中", 新品項 == null ? null : $"{新品項.名稱} {新品項.價格}元 {(新品項.販售中 ? "販售中" : "停售")}");
            檢查("暫停販售", true, MenuRepository.SetForSale(MenuCategory.茶, id, false));
            檢查("暫停後不在販售清單", false, MenuRepository.GetAll(MenuCategory.茶, true).Exists(x => x.Id == id));
            檢查("恢復販售", true, MenuRepository.SetForSale(MenuCategory.茶, id, true));
            檢查("恢復後在販售清單", true, MenuRepository.GetAll(MenuCategory.茶, true).Exists(x => x.Id == id));
            檢查("修改價格", true, MenuRepository.UpdatePrice(MenuCategory.茶, id, 35));
            檢查("修改後的價格", 35, MenuRepository.GetAll(MenuCategory.茶).Find(x => x.Id == id).價格);
        }
        finally
        {
            檢查("刪除品項", true, MenuRepository.Delete(MenuCategory.茶, id));
        }
        檢查("刪除不存在的品項回傳 false", false, MenuRepository.Delete(MenuCategory.茶, id));
        檢查("修改不存在的品項回傳 false", false, MenuRepository.SetForSale(MenuCategory.茶, id, true));
        檢查("修改不存在品項的價格回傳 false", false, MenuRepository.UpdatePrice(MenuCategory.茶, id, 30));
    }

    static void 測試OrderRepository()
    {
        //用很久以前的日期, 不影響其他資料的每日統計
        DateTime 日期 = new DateTime(2001, 2, 3, 10, 0, 0);
        OrderLine 紅茶 = OrderLine.Create("紅茶", 30, true, false, 2, "無糖", "少冰", "珍珠", 10, "", 0);  // 80
        OrderLine 奶茶 = OrderLine.Create("奶茶", 45, false, true, 1, "半糖", "去冰", "", 0, "梅子", 20); // 50
        int orderId = OrderRepository.Save(new List<OrderLine> { 紅茶, 奶茶 }, true, 日期);
        try
        {
            Order order = OrderRepository.Find(orderId);
            檢查("儲存後可查詢", true, order != null);
            檢查("訂單總額 (含袋子)", 80 + 50 + 2, order.總額);
            檢查("訂單杯數", "3杯 2大 1小", $"{order.總杯數}杯 {order.大杯}大 {order.小杯}小");
            檢查("要袋子", true, order.is袋子);
            檢查("訂單時間", 日期, order.時間);
            檢查("明細筆數", 2, order.品項.Count);
            檢查("明細內容", 奶茶.顯示文字(), order.品項[1].顯示文字());
            檢查("明細有 DetailId", true, order.品項[0].DetailId > 0);

            SalesSummary 統計 = OrderRepository.GetDailySummary(日期.Date);
            檢查("每日統計 杯數", 3, 統計.總杯數);
            檢查("每日統計 大小杯", "2大 1小", $"{統計.大杯}大 {統計.小杯}小");
            檢查("每日統計 環保杯", 1, 統計.環保杯);
            檢查("每日統計 總額 (不含袋子)", 130, 統計.總額);
            檢查("隔天沒有資料", 0, OrderRepository.GetDailySummary(日期.Date.AddDays(1)).明細筆數);
            檢查("每日統計 訂單數", 1, 統計.訂單數);
            檢查("每日統計 袋子數", 1, 統計.袋子數);
            檢查("排行 第一名為杯數最多", "紅茶 2杯 80元", $"{統計.品項排行[0].品名} {統計.品項排行[0].杯數}杯 {統計.品項排行[0].金額}元");
            檢查("排行 品項數", 2, 統計.品項排行.Count);

            //隔天再一筆不要袋子的訂單, 測試日期區間
            int 隔天訂單 = OrderRepository.Save(new List<OrderLine> { 奶茶, 奶茶 }, false, 日期.AddDays(1));
            try
            {
                List<Order> 當天 = OrderRepository.ListByDate(日期.Date);
                檢查("當日訂單清單 筆數", 1, 當天.Count);
                檢查("當日訂單清單 內容", $"{orderId} 3杯 132元", 當天.Count == 0 ? "" : $"{當天[0].OrderId} {當天[0].總杯數}杯 {當天[0].總額}元");
                檢查("隔天訂單清單 筆數", 1, OrderRepository.ListByDate(日期.Date.AddDays(1)).Count);
                SalesSummary 區間 = OrderRepository.GetSalesSummary(日期.Date, 日期.Date.AddDays(1));
                檢查("區間 訂單數", 2, 區間.訂單數);
                檢查("區間 杯數", 5, 區間.總杯數);
                檢查("區間 總額", 130 + 100, 區間.總額);
                檢查("區間 袋子數", 1, 區間.袋子數);
                檢查("區間 排行第一名", "奶茶 3杯 150元", $"{區間.品項排行[0].品名} {區間.品項排行[0].杯數}杯 {區間.品項排行[0].金額}元");
                檢查("只查隔天", 2, OrderRepository.GetSalesSummary(日期.Date.AddDays(1), 日期.Date.AddDays(1)).總杯數);
            }
            finally
            {
                OrderRepository.Delete(隔天訂單);
            }
            bool 日期錯誤 = false;
            try { OrderRepository.GetSalesSummary(日期.Date.AddDays(1), 日期.Date); }
            catch (ArgumentException) { 日期錯誤 = true; }
            檢查("結束日期早於開始日期", true, 日期錯誤);

            OrderRepository.AddLine(orderId, OrderLine.Create("綠茶", 30, false, false, 1, "微糖", "正常冰", "", 0, "", 0)); // 25
            order = OrderRepository.Find(orderId);
            檢查("加入品項後重算總額", 80 + 50 + 25 + 2, order.總額);
            檢查("加入品項後重算杯數", 4, order.總杯數);

            bool 訂單已刪除;
            檢查("刪除一個品項", true, OrderRepository.RemoveLine(orderId, order.品項[0].DetailId, out 訂單已刪除));
            檢查("還有品項時不刪訂單", false, 訂單已刪除);
            order = OrderRepository.Find(orderId);
            檢查("刪除品項後重算總額", 50 + 25 + 2, order.總額);
            檢查("刪除品項後重算杯數", "2杯 0大 2小", $"{order.總杯數}杯 {order.大杯}大 {order.小杯}小");
            檢查("刪除不屬於此訂單的品項回傳 false", false, OrderRepository.RemoveLine(orderId + 100000, order.品項[0].DetailId, out 訂單已刪除));

            OrderRepository.RemoveLine(orderId, order.品項[0].DetailId, out 訂單已刪除);
            OrderRepository.RemoveLine(orderId, order.品項[1].DetailId, out 訂單已刪除);
            檢查("刪除最後一個品項時一併刪除訂單", true, 訂單已刪除);
            檢查("訂單已不存在", true, OrderRepository.Find(orderId) == null);
        }
        finally
        {
            OrderRepository.Delete(orderId);
        }

        int 第二筆 = OrderRepository.Save(new List<OrderLine> { 紅茶 }, false, 日期);
        檢查("不要袋子總額", 80, OrderRepository.Find(第二筆).總額);
        檢查("刪除整筆訂單", true, OrderRepository.Delete(第二筆));
        檢查("刪除後查無訂單", true, OrderRepository.Find(第二筆) == null);
        檢查("刪除不存在的訂單回傳 false", false, OrderRepository.Delete(第二筆));
        檢查("刪除後每日統計歸零", 0, OrderRepository.GetDailySummary(日期.Date).明細筆數);

        bool 空訂單失敗 = false;
        try { OrderRepository.Save(new List<OrderLine>(), false, 日期); }
        catch (ArgumentException) { 空訂單失敗 = true; }
        檢查("不能儲存空訂單", true, 空訂單失敗);
    }

    static OrderLine 訂單品項(int 單品總價)
    {
        return new OrderLine { 品名 = "測試", is大杯 = true, 單價 = 單品總價, 杯數 = 1, 小計 = 單品總價, 甜度 = "無糖", 冰塊 = "少冰" };
    }

    static int 資料筆數(string 連線字串, string 資料表)
    {
        using (SqlConnection con = new SqlConnection(連線字串))
        using (SqlCommand cmd = new SqlCommand($"SELECT COUNT(*) FROM {資料表} WHERE for_sale = 1", con))
        {
            con.Open();
            return (int)cmd.ExecuteScalar();
        }
    }
}
