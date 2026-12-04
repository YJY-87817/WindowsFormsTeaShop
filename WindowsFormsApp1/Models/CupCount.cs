using System.Collections.Generic;

namespace WindowsFormsApp1.Models
{
    /// <summary>
    /// 訂單杯數統計
    /// </summary>
    public class CupCount
    {
        public int 總杯數 { get; private set; }
        public int 大杯 { get; private set; }
        public int 小杯 { get; private set; }

        public static CupCount From(IEnumerable<OrderLine> 品項)
        {
            CupCount c = new CupCount();
            foreach (OrderLine line in 品項)
            {
                c.總杯數 += line.杯數;
                if (line.is大杯 == true) { c.大杯 += line.杯數; }
                else { c.小杯 += line.杯數; }
            }
            return c;
        }
    }
}
