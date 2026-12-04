using System;
using System.Collections.Generic;
using System.Linq;
using WindowsFormsApp1.Models;

namespace WindowsFormsApp1.Services
{
    /// <summary>
    /// 計價規則, 所有金額計算都應呼叫這裡
    /// </summary>
    public static class PricingRules
    {
        /// <summary>手提袋費用</summary>
        public const int 袋子費用 = 2;

        /// <summary>點餐畫面每個類別最多顯示的品項按鈕數</summary>
        public const int 每頁品項數 = 12;

        /// <summary>大杯使用環保杯的折扣</summary>
        public const int 大杯環保杯折扣 = 10;

        /// <summary>小杯的折扣</summary>
        public const int 小杯折扣 = 5;

        /// <summary>小杯使用環保杯的折扣</summary>
        public const int 小杯環保杯折扣 = 15;

        /// <summary>
        /// 每杯的折扣金額
        /// </summary>
        public static int 單杯折扣(bool is大杯, bool is環保杯)
        {
            if (is大杯 == true)
            {
                return is環保杯 ? 大杯環保杯折扣 : 0;
            }
            return is環保杯 ? 小杯環保杯折扣 : 小杯折扣;
        }

        /// <summary>
        /// 計算單品總價 (折扣後單杯價格最低為 0 元)
        /// </summary>
        public static int 單品總價(int 單價, int 加料價格, int 加味價格, bool is大杯, bool is環保杯, int 杯數)
        {
            int 單杯價格 = Math.Max(單價 + 加料價格 + 加味價格 - 單杯折扣(is大杯, is環保杯), 0);
            return 單杯價格 * 杯數;
        }

        /// <summary>
        /// 訂單總額 = 各品項小計加總 + 袋子費用 (沒有品項時不收袋子錢)
        /// </summary>
        public static int 訂單總額(IEnumerable<int> 各品項小計, bool is袋子)
        {
            int 總額 = 各品項小計.Sum();
            if (is袋子 == true && 總額 > 0)
            {
                總額 += 袋子費用;
            }
            return 總額;
        }

        public static int 訂單總額(IEnumerable<OrderLine> 品項, bool is袋子)
        {
            return 訂單總額(品項.Select(x => x.小計), is袋子);
        }
    }
}
