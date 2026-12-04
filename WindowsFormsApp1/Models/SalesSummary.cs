using System.Collections.Generic;

namespace WindowsFormsApp1.Models
{
    /// <summary>
    /// 一段期間的販售統計 (總額為各品項小計加總, 不含袋子費用)
    /// </summary>
    public class SalesSummary
    {
        public int 訂單數 { get; set; }
        public int 明細筆數 { get; set; }
        public int 總杯數 { get; set; }
        public int 大杯 { get; set; }
        public int 小杯 { get; set; }
        public int 環保杯 { get; set; }
        public int 總額 { get; set; }
        /// <summary>要手提袋的訂單數</summary>
        public int 袋子數 { get; set; }
        /// <summary>品項排行 (杯數多的在前)</summary>
        public List<ProductSales> 品項排行 { get; set; } = new List<ProductSales>();
    }

    /// <summary>
    /// 單一品項的販售統計
    /// </summary>
    public class ProductSales
    {
        public string 品名 { get; set; } = "";
        public int 杯數 { get; set; }
        public int 金額 { get; set; }
    }
}
