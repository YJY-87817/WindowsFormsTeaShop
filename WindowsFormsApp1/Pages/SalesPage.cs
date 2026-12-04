using System;
using System.Drawing;
using System.Windows.Forms;
using WindowsFormsApp1.Data;
using WindowsFormsApp1.Models;
using WindowsFormsApp1.Services;

namespace WindowsFormsApp1.Pages
{
    /// <summary>
    /// 營收頁: 期間選擇、數字卡片 (營收 / 訂單 / 杯數…) 及品項排行
    /// </summary>
    public class SalesPage : UserControl, IPage
    {
        readonly SegmentedButtons seg期間;
        readonly DateTimePicker dtp起日;
        readonly DateTimePicker dtp迄日;
        readonly Label lbl合計;
        readonly Label lbl品項營收;
        readonly Label lbl訂單數;
        readonly Label lbl杯數;
        readonly Label lbl環保杯;
        readonly Label lbl袋子;
        readonly Label lbl排行標題;
        readonly DataGridView grid排行;

        /// <summary>最近一次查詢的結果 (輸出時使用), 沒有販售資料時為 null</summary>
        DateTime 查詢起日;
        DateTime 查詢迄日;
        SalesSummary 查詢結果 = null;
        bool 已查詢 = false;
        bool 設定日期中 = false;

        public SalesPage()
        {
            Dock = DockStyle.Fill;
            TableLayoutPanel 版面 = UITheme.分列(92, 130, 0);

            // ---- 上: 期間 ----
            Panel 期間卡 = UITheme.卡片區塊();
            期間卡.Padding = new Padding(8);
            TableLayoutPanel 期間 = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 7, RowCount = 1, Margin = new Padding(0) };
            期間.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));   // 今天 / 本週 / 本月
            期間.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 24));
            期間.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));   // 起日
            期間.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 40));  // ～
            期間.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));   // 迄日
            期間.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15));   // 查詢
            期間.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15));   // 輸出
            期間.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            seg期間 = new SegmentedButtons { Name = "seg期間", Dock = DockStyle.Fill };
            seg期間.設定選項(new[] { "今天", "本週", "本月" });
            seg期間.SelectedIndexChanged += (s, e) => 選擇期間();
            期間.Controls.Add(seg期間, 0, 0);
            dtp起日 = 日期("dtp起日");
            dtp迄日 = 日期("dtp迄日");
            dtp起日.ValueChanged += (s, e) => 自訂日期();
            dtp迄日.ValueChanged += (s, e) => 自訂日期();
            期間.Controls.Add(dtp起日, 2, 0);
            期間.Controls.Add(new Label { Text = "～", Font = UITheme.標題, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter }, 3, 0);
            期間.Controls.Add(dtp迄日, 4, 0);
            期間.Controls.Add(UITheme.按鈕("btn查詢", "查詢", (s, e) => 查詢()), 5, 0);
            期間.Controls.Add(UITheme.按鈕("btn輸出", "輸出報表", (s, e) => 輸出()), 6, 0);
            期間卡.Controls.Add(期間);
            版面.Controls.Add(期間卡, 0, 0);

            // ---- 中: 數字卡片 ----
            TableLayoutPanel 卡片 = UITheme.分欄(20, 16, 16, 16, 16, 16);
            卡片.Controls.Add(UITheme.數字卡片("合計營收 (含袋子)", out lbl合計, "lbl合計"), 0, 0);
            卡片.Controls.Add(UITheme.數字卡片("品項營收", out lbl品項營收, "lbl品項營收"), 1, 0);
            卡片.Controls.Add(UITheme.數字卡片("訂單數", out lbl訂單數, "lbl訂單數"), 2, 0);
            卡片.Controls.Add(UITheme.數字卡片("杯數", out lbl杯數, "lbl杯數"), 3, 0);
            卡片.Controls.Add(UITheme.數字卡片("環保杯", out lbl環保杯, "lbl環保杯"), 4, 0);
            卡片.Controls.Add(UITheme.數字卡片("手提袋", out lbl袋子, "lbl袋子"), 5, 0);
            版面.Controls.Add(卡片, 0, 1);

            // ---- 下: 品項排行 ----
            Panel 排行卡 = UITheme.卡片區塊();
            TableLayoutPanel 排行 = UITheme.分列(44, 0);
            lbl排行標題 = UITheme.區塊標題("品項排行");
            lbl排行標題.Name = "lbl排行標題";
            排行.Controls.Add(lbl排行標題, 0, 0);
            grid排行 = new DataGridView { Name = "grid排行", Dock = DockStyle.Fill };
            UITheme.套用表格(grid排行);
            grid排行.Columns.Add("名次", "名次");
            grid排行.Columns.Add("品名", "品名");
            grid排行.Columns.Add("杯數", "杯數");
            grid排行.Columns.Add("金額", "金額");
            grid排行.Columns.Add("佔比", "佔營收");
            grid排行.Columns[0].FillWeight = 12;
            grid排行.Columns[1].FillWeight = 40;
            排行.Controls.Add(grid排行, 0, 1);
            排行卡.Controls.Add(排行);
            版面.Controls.Add(排行卡, 0, 2);

            Controls.Add(版面);
            UITheme.Apply(this);
        }

        static DateTimePicker 日期(string name)
        {
            return new DateTimePicker
            {
                Name = name,
                Font = UITheme.標題,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "yyyy/MM/dd",
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 10, 0, 0),
            };
        }

        /// <summary>切換到此頁: 第一次顯示今天, 之後重新查詢目前期間</summary>
        public void 顯示()
        {
            if (已查詢 == false)
            {
                seg期間.SelectedIndex = -1;
                seg期間.SelectedIndex = 0; //今天, 會自動查詢
            }
            else
            {
                查詢();
            }
        }

        void 選擇期間()
        {
            if (seg期間.SelectedIndex < 0) { return; }
            DateTime 今天 = DateTime.Today;
            DateTime 起日 = 今天;
            switch (seg期間.SelectedIndex)
            {
                case 1: //本週 (週一開始)
                    起日 = 今天.AddDays(-(((int)今天.DayOfWeek + 6) % 7));
                    break;
                case 2: //本月
                    起日 = new DateTime(今天.Year, 今天.Month, 1);
                    break;
            }
            設定日期中 = true;
            dtp起日.Value = 起日;
            dtp迄日.Value = 今天;
            設定日期中 = false;
            查詢();
        }

        void 自訂日期()
        {
            if (設定日期中) { return; }
            seg期間.SelectedIndex = -1; //自訂期間, 按「查詢」
        }

        void 查詢()
        {
            已查詢 = true;
            DateTime 起日 = dtp起日.Value.Date;
            DateTime 迄日 = dtp迄日.Value.Date;
            if (迄日 < 起日)
            {
                顯示統計(null);
                MessageBox.Show("結束日期不可早於開始日期");
                return;
            }
            SalesSummary 統計;
            try
            {
                統計 = OrderRepository.GetSalesSummary(起日, 迄日);
            }
            catch (Exception ex)
            {
                顯示統計(null);
                MessageBox.Show("查詢失敗, " + ex.Message);
                return;
            }
            查詢起日 = 起日;
            查詢迄日 = 迄日;
            顯示統計(統計.明細筆數 == 0 ? null : 統計);
            lbl排行標題.Text = 統計.明細筆數 == 0
                ? $"品項排行  ({ReceiptFormatter.期間(起日, 迄日)} 查無販售資料)"
                : $"品項排行  ({ReceiptFormatter.期間(起日, 迄日)})";
        }

        void 顯示統計(SalesSummary 統計)
        {
            查詢結果 = 統計;
            SalesSummary s = 統計 ?? new SalesSummary();
            int 袋子金額 = s.袋子數 * PricingRules.袋子費用;
            lbl合計.Text = $"{s.總額 + 袋子金額:N0} 元";
            lbl品項營收.Text = $"{s.總額:N0} 元";
            lbl訂單數.Text = $"{s.訂單數} 筆";
            lbl杯數.Text = $"{s.總杯數} 杯";
            lbl環保杯.Text = $"{s.環保杯} 杯";
            lbl袋子.Text = $"{s.袋子數} 個";
            grid排行.Rows.Clear();
            for (int i = 0; i < s.品項排行.Count; i += 1)
            {
                ProductSales p = s.品項排行[i];
                string 佔比 = s.總額 > 0 ? $"{p.金額 * 100.0 / s.總額:0.0}%" : "";
                grid排行.Rows.Add(i + 1, p.品名, $"{p.杯數} 杯", $"{p.金額:N0} 元", 佔比);
            }
            grid排行.ClearSelection();
            lbl排行標題.Text = "品項排行";
        }

        void 輸出()
        {
            if (查詢結果 == null)
            {
                MessageBox.Show("請先查詢有販售資料的期間");
                return;
            }
            if (FileExport.另存文字檔(ReceiptFormatter.營收檔名(查詢起日, 查詢迄日),
                ReceiptFormatter.營收報表(查詢起日, 查詢迄日, 查詢結果)) == true)
            {
                MessageBox.Show("營收輸出成功");
            }
        }
    }
}
