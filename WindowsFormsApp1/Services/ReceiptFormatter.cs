using System;
using System.Collections.Generic;
using WindowsFormsApp1.Models;

namespace WindowsFormsApp1.Services
{
    /// <summary>
    /// 產生輸出的文字內容 (訂單、每日營收)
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

        /// <summary>每日營收 txt 預設檔名</summary>
        public static string 營收檔名(DateTime 日期)
        {
            return $"{日期:yyyyMMdd}營收.txt";
        }

        /// <summary>每日營收 txt 內容</summary>
        public static List<string> 每日營收(DateTime 日期, DailySummary 統計)
        {
            return new List<string>
            {
                "------------------------- 每日營收 -------------------------",
                $"日期 {日期:yyyy/MM/dd}",
                $"總杯數 {統計.總杯數} 杯 ({統計.大杯} 大 {統計.小杯} 小)",
                $"環保杯 {統計.環保杯} 杯",
                $"總額 {統計.總額} 元 (不含塑膠袋)",
                "--------------------------------------------------------------",
            };
        }

        /// <summary>每日營收畫面顯示的一行摘要</summary>
        public static string 每日營收摘要(DailySummary 統計)
        {
            return $"總共販賣{統計.總杯數}杯({統計.大杯}大{統計.小杯}小)-環保杯:{統計.環保杯}-總額{統計.總額}元";
        }
    }
}
