using System;
using System.Collections.Generic;
using WindowsFormsApp1.Models;

namespace WindowsFormsApp1.Services
{
    /// <summary>
    /// 產生輸出的文字內容 (訂單、營收報表)
    /// </summary>
    public static class ReceiptFormatter
    {
        /// <summary>訂單 txt 預設檔名</summary>
        public static string 訂單檔名(int orderId, DateTime 時間)
        {
            return $"{時間:yyMMddHHmmss}_{orderId}訂購單.txt";
        }

        /// <summary>訂單 txt 內容</summary>
        public static List<string> 訂單(int orderId, DateTime 時間, IList<OrderLine> 品項, bool is袋子)
        {
            CupCount c = CupCount.From(品項);
            List<string> lines = new List<string>();
            lines.Add("------------------------- 飲料店訂單 ------------------------");
            lines.Add("--------------------------------------------------------------");
            lines.Add($"訂購時間 {時間}");
            lines.Add($"訂單編號 {orderId}");
            lines.Add("============= << 訂單品項 >> =============");
            foreach (OrderLine line in 品項)
            {
                lines.Add(line.收據文字());
            }
            lines.Add($"共{c.總杯數}杯{c.大杯}大{c.小杯}小");
            if (is袋子 == true)
            {
                lines.Add($"(塑膠袋 {PricingRules.袋子費用} 元)");
            }
            lines.Add("======================================");
            lines.Add($"總共 {PricingRules.訂單總額(品項, is袋子)} 元");
            lines.Add("======================================");
            lines.Add("============= << 謝謝光臨 >> ==============");
            return lines;
        }

        /// <summary>營收 txt 預設檔名</summary>
        public static string 營收檔名(DateTime 起日, DateTime 迄日)
        {
            return 起日.Date == 迄日.Date ? $"{起日:yyyyMMdd}營收.txt" : $"{起日:yyyyMMdd}-{迄日:yyyyMMdd}營收.txt";
        }

        /// <summary>期間文字, 同一天只顯示一個日期</summary>
        public static string 期間(DateTime 起日, DateTime 迄日)
        {
            return 起日.Date == 迄日.Date ? $"{起日:yyyy/MM/dd}" : $"{起日:yyyy/MM/dd} ～ {迄日:yyyy/MM/dd}";
        }

        /// <summary>營收報表內容 (畫面顯示及輸出 txt 共用)</summary>
        public static List<string> 營收報表(DateTime 起日, DateTime 迄日, SalesSummary 統計)
        {
            List<string> lines = new List<string>
            {
                $"期間 {期間(起日, 迄日)}",
                $"訂單 {統計.訂單數} 筆, 共 {統計.總杯數} 杯 ({統計.大杯} 大 {統計.小杯} 小), 環保杯 {統計.環保杯} 杯",
                $"品項總額 {統計.總額} 元",
                $"塑膠袋 {統計.袋子數} 個, {統計.袋子數 * PricingRules.袋子費用} 元",
                $"合計 {統計.總額 + 統計.袋子數 * PricingRules.袋子費用} 元",
                "",
                "== 品項排行 (依杯數) ==",
            };
            for (int i = 0; i < 統計.品項排行.Count; i += 1)
            {
                ProductSales p = 統計.品項排行[i];
                lines.Add($"{i + 1}. {p.品名} {p.杯數} 杯 {p.金額} 元");
            }
            return lines;
        }
    }
}
