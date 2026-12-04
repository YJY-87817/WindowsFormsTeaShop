using WindowsFormsApp1.Services;

namespace WindowsFormsApp1.Models
{
    /// <summary>
    /// 訂單中的一個品項 (對應資料表 OrderDetail 的一筆)
    /// </summary>
    public class OrderLine
    {
        /// <summary>OrderDetail.id, 尚未存入資料庫時為 0</summary>
        public int DetailId { get; set; }
        public string 品名 { get; set; } = "";
        public bool is環保杯 { get; set; }
        /// <summary>true:大杯 false:小杯</summary>
        public bool is大杯 { get; set; } = true;
        /// <summary>飲品單價 (不含加料加味及折扣)</summary>
        public int 單價 { get; set; }
        public int 杯數 { get; set; } = 1;
        /// <summary>單品總價 = 單杯價格(含加料加味及折扣) × 杯數</summary>
        public int 小計 { get; set; }
        public string 甜度 { get; set; } = "";
        public string 冰塊 { get; set; } = "";
        public string 加料 { get; set; } = "";
        public string 加味 { get; set; } = "";
        /// <summary>Orders.OrderID, 尚未存入資料庫時為 0</summary>
        public int OrderId { get; set; }

        public string 大小杯文字 => is大杯 ? "大" : "小";
        public string 環保杯文字 => is環保杯 ? "(環)" : "";

        /// <summary>訂單清單 (ListBox) 顯示的文字</summary>
        public string 顯示文字()
        {
            return $"{品名}({大小杯文字})×{杯數}{環保杯文字} {甜度} {冰塊} {加料} {加味}{小計}元";
        }

        /// <summary>輸出訂單 txt 時的文字</summary>
        public string 收據文字()
        {
            return $"{品名}({大小杯文字})×{杯數}杯{環保杯文字} {甜度} {冰塊} {加料} {加味}{小計}元";
        }

        /// <summary>
        /// 依計價規則建立品項, 小計自動計算
        /// </summary>
        public static OrderLine Create(string 品名, int 單價, bool is大杯, bool is環保杯, int 杯數,
            string 甜度, string 冰塊, string 加料, int 加料價格, string 加味, int 加味價格)
        {
            return new OrderLine
            {
                品名 = 品名,
                單價 = 單價,
                is大杯 = is大杯,
                is環保杯 = is環保杯,
                杯數 = 杯數,
                甜度 = 甜度,
                冰塊 = 冰塊,
                加料 = 加料,
                加味 = 加味,
                小計 = PricingRules.單品總價(單價, 加料價格, 加味價格, is大杯, is環保杯, 杯數),
            };
        }
    }
}
