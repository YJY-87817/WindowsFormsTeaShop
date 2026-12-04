using System;
using System.Collections.Generic;

namespace WindowsFormsApp1.Models
{
    /// <summary>
    /// 一筆訂單 (對應資料表 Orders 及其 OrderDetail)
    /// </summary>
    public class Order
    {
        public int OrderId { get; set; }
        public DateTime 時間 { get; set; }
        public bool is袋子 { get; set; }
        public int 總杯數 { get; set; }
        public int 大杯 { get; set; }
        public int 小杯 { get; set; }
        public int 總額 { get; set; }
        public List<OrderLine> 品項 { get; set; } = new List<OrderLine>();
    }
}
