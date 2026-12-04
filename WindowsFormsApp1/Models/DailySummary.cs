namespace WindowsFormsApp1.Models
{
    /// <summary>
    /// 一天的販售統計 (總額為各品項小計加總, 不含袋子費用)
    /// </summary>
    public class DailySummary
    {
        public int 明細筆數 { get; set; }
        public int 總杯數 { get; set; }
        public int 大杯 { get; set; }
        public int 小杯 { get; set; }
        public int 環保杯 { get; set; }
        public int 總額 { get; set; }
    }
}
