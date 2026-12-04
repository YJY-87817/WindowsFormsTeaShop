using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using WindowsFormsApp1.Data;
using WindowsFormsApp1.Models;
using WindowsFormsApp1.Services;

namespace WindowsFormsApp1.Pages
{
    /// <summary>
    /// 訂單管理頁: 左邊依日期列出訂單 (或輸入編號查詢)、中間訂單明細、右邊加入品項
    /// </summary>
    public class OrderManagePage : UserControl, IPage
    {
        readonly ProductPicker picker;

        readonly DateTimePicker dtp日期;
        readonly TextBox txt訂單編號;
        readonly DataGridView grid訂單;
        readonly Label lbl訂單標題;
        readonly Label lbl訂單時間;
        readonly ListBox listBox明細;
        readonly Label lbl杯子;
        readonly Label lbl總價;
        readonly Button btn刪除這筆;
        readonly Button btn整筆刪除;
        readonly Button btn輸出訂單;
        readonly Button btn加入;

        /// <summary>目前顯示的訂單, 尚未選取時為 null</summary>
        Order 目前訂單 = null;
        List<Order> 當日訂單 = new List<Order>();

        public OrderManagePage(MenuCatalog 菜單)
        {
            picker = new ProductPicker(菜單);
            Dock = DockStyle.Fill;

            TableLayoutPanel 版面 = UITheme.分欄(24, 26, 50);

            // ---- 左: 訂單清單 ----
            Panel 清單卡 = UITheme.卡片區塊();
            TableLayoutPanel 清單 = UITheme.分列(44, 64, 64, 0);
            清單.Controls.Add(UITheme.區塊標題("訂單查詢"), 0, 0);

            TableLayoutPanel 日期列 = UITheme.分欄(64, 36);
            dtp日期 = new DateTimePicker
            {
                Name = "dtp日期",
                Font = UITheme.標題,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "yyyy/MM/dd",
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 12, 4, 0),
            };
            dtp日期.ValueChanged += (s, e) => 載入當日訂單();
            日期列.Controls.Add(dtp日期, 0, 0);
            日期列.Controls.Add(UITheme.按鈕("btn今天", "今天", (s, e) => dtp日期.Value = DateTime.Today), 1, 0);
            清單.Controls.Add(日期列, 0, 1);

            TableLayoutPanel 編號列 = UITheme.分欄(64, 36);
            txt訂單編號 = new TextBox { Name = "txt訂單編號", Font = UITheme.標題, Dock = DockStyle.Fill, Margin = new Padding(0, 12, 4, 0) };
            txt訂單編號.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; 依編號查詢(); } };
            編號列.Controls.Add(txt訂單編號, 0, 0);
            編號列.Controls.Add(UITheme.按鈕("btn查詢", "查詢", (s, e) => 依編號查詢()), 1, 0);
            清單.Controls.Add(編號列, 0, 2);

            grid訂單 = new DataGridView { Name = "grid訂單", Dock = DockStyle.Fill, Margin = new Padding(0, 8, 0, 0) };
            UITheme.套用表格(grid訂單);
            grid訂單.Columns.Add("編號", "編號");
            grid訂單.Columns.Add("時間", "時間");
            grid訂單.Columns.Add("杯數", "杯數");
            grid訂單.Columns.Add("金額", "金額");
            grid訂單.CellClick += (s, e) => { if (e.RowIndex >= 0) { 選取訂單(e.RowIndex); } };
            清單.Controls.Add(grid訂單, 0, 3);
            清單卡.Controls.Add(清單);
            版面.Controls.Add(清單卡, 0, 0);

            // ---- 中: 訂單明細 ----
            Panel 明細卡 = UITheme.卡片區塊();
            TableLayoutPanel 明細 = UITheme.分列(44, 32, 0, 64, 36, 48, 64);
            lbl訂單標題 = UITheme.區塊標題("請選擇訂單");
            lbl訂單標題.Name = "lbl訂單標題";
            明細.Controls.Add(lbl訂單標題, 0, 0);
            lbl訂單時間 = new Label { Font = UITheme.內文, ForeColor = UITheme.次要文字, Dock = DockStyle.Fill };
            明細.Controls.Add(lbl訂單時間, 0, 1);
            listBox明細 = UITheme.觸控清單("listBox明細");
            明細.Controls.Add(listBox明細, 0, 2);
            TableLayoutPanel 刪除列 = UITheme.分欄(50, 50);
            btn刪除這筆 = UITheme.按鈕("btn刪除這筆", "刪除這筆", (s, e) => 刪除這筆());
            btn整筆刪除 = UITheme.按鈕("btn整筆刪除", "整筆刪除", (s, e) => 整筆刪除());
            刪除列.Controls.Add(btn刪除這筆, 0, 0);
            刪除列.Controls.Add(btn整筆刪除, 1, 0);
            明細.Controls.Add(刪除列, 0, 3);
            lbl杯子 = new Label { Name = "lbl杯子", Font = UITheme.內文, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight };
            明細.Controls.Add(lbl杯子, 0, 4);
            lbl總價 = new Label { Name = "lbl總價", Font = UITheme.金額, ForeColor = UITheme.主色_深, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight };
            明細.Controls.Add(lbl總價, 0, 5);
            btn輸出訂單 = UITheme.按鈕("btn輸出訂單", "輸出訂單", (s, e) => 輸出訂單());
            明細.Controls.Add(btn輸出訂單, 0, 6);
            明細卡.Controls.Add(明細);
            版面.Controls.Add(明細卡, 1, 0);

            // ---- 右: 加入品項 (品項 | 選項) ----
            TableLayoutPanel 加入區 = UITheme.分欄(55, 45);
            加入區.Controls.Add(picker.品項面板, 0, 0);
            Panel 選項卡 = UITheme.卡片區塊();
            TableLayoutPanel 選項 = UITheme.分列(44, 0, 76);
            選項.Controls.Add(UITheme.區塊標題("加入品項"), 0, 0);
            選項.Controls.Add(picker.選項面板, 0, 1);
            btn加入 = UITheme.按鈕("btn加入", "加入此訂單", (s, e) => 加入品項());
            btn加入.Font = UITheme.標題;
            選項.Controls.Add(btn加入, 0, 2);
            選項卡.Controls.Add(選項);
            加入區.Controls.Add(選項卡, 1, 0);
            版面.Controls.Add(加入區, 2, 0);

            Controls.Add(版面);
            UITheme.Apply(this);

            菜單.Changed += (o, e) => picker.品項更新();
            picker.品項更新();
            顯示訂單();
        }

        public ProductPicker Picker => picker;

        /// <summary>切換到此頁: 重新讀取當日訂單及目前訂單</summary>
        public void 顯示()
        {
            載入當日訂單();
            if (目前訂單 != null)
            {
                重新讀取(目前訂單.OrderId);
            }
        }

        void 載入當日訂單()
        {
            try
            {
                當日訂單 = OrderRepository.ListByDate(dtp日期.Value.Date);
            }
            catch (Exception ex)
            {
                當日訂單 = new List<Order>();
                MessageBox.Show($"讀取訂單失敗, 原因:{ex.Message}");
            }
            grid訂單.Rows.Clear();
            foreach (Order o in 當日訂單)
            {
                grid訂單.Rows.Add($"#{o.OrderId}", o.時間.ToString("HH:mm"), o.總杯數, o.總額);
            }
            標示目前訂單();
        }

        /// <summary>在清單中選取目前顯示的訂單 (若在清單中)</summary>
        void 標示目前訂單()
        {
            grid訂單.ClearSelection();
            if (目前訂單 == null) { return; }
            int idx = 當日訂單.FindIndex(o => o.OrderId == 目前訂單.OrderId);
            if (idx >= 0)
            {
                grid訂單.Rows[idx].Selected = true;
            }
        }

        void 選取訂單(int row)
        {
            if (row < 0 || row >= 當日訂單.Count) { return; }
            重新讀取(當日訂單[row].OrderId);
        }

        void 依編號查詢()
        {
            int 訂單編號;
            if (Int32.TryParse(txt訂單編號.Text.Trim().TrimStart('#'), out 訂單編號) == false)
            {
                MessageBox.Show("請輸入訂單編號 (數字)");
                return;
            }
            if (重新讀取(訂單編號) == false)
            {
                MessageBox.Show("查無訂單");
                return;
            }
            //切換到該訂單的日期, 清單中會標示這筆
            if (dtp日期.Value.Date != 目前訂單.時間.Date)
            {
                dtp日期.Value = 目前訂單.時間.Date; //觸發 載入當日訂單()
            }
            else
            {
                標示目前訂單();
            }
        }

        /// <summary>
        /// 從資料庫重新讀取訂單並更新明細, 查到回傳 true
        /// </summary>
        bool 重新讀取(int 訂單編號)
        {
            try
            {
                目前訂單 = OrderRepository.Find(訂單編號);
            }
            catch (Exception ex)
            {
                目前訂單 = null;
                MessageBox.Show($"查詢失敗, 原因:{ex.Message}");
            }
            顯示訂單();
            return 目前訂單 != null;
        }

        void 顯示訂單()
        {
            listBox明細.Items.Clear();
            bool 有訂單 = 目前訂單 != null;
            List<OrderLine> 品項 = 有訂單 ? 目前訂單.品項 : new List<OrderLine>();
            foreach (OrderLine item in 品項)
            {
                listBox明細.Items.Add(item.顯示文字());
            }
            lbl訂單標題.Text = 有訂單 ? $"訂單 #{目前訂單.OrderId}" : "請選擇訂單";
            lbl訂單時間.Text = 有訂單 ? 目前訂單.時間.ToString("yyyy/MM/dd HH:mm") + (目前訂單.is袋子 ? "  手提袋" : "") : "";
            int 總額 = PricingRules.訂單總額(品項, 有訂單 && 目前訂單.is袋子);
            lbl總價.Text = 有訂單 ? $"合計 {總額} 元" : "";
            CupCount c = CupCount.From(品項);
            lbl杯子.Text = 有訂單 ? $"共 {c.總杯數} 杯 ({c.大杯}大 {c.小杯}小)" : "";
            btn刪除這筆.Enabled = 有訂單;
            btn整筆刪除.Enabled = 有訂單;
            btn輸出訂單.Enabled = 有訂單;
            btn加入.Enabled = 有訂單;
        }

        void 刪除這筆()
        {
            if (目前訂單 == null) { return; }
            if (listBox明細.SelectedIndex < 0)
            {
                MessageBox.Show("請選擇要刪除的品項");
                return;
            }
            OrderLine line = 目前訂單.品項[listBox明細.SelectedIndex];
            if (MessageBox.Show($"確定要刪除「{line.品名}」嗎?", "刪除確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }
            int 訂單編號 = 目前訂單.OrderId;
            try
            {
                //刪除明細與重算訂單總額在同一個交易中
                bool 訂單已刪除;
                if (OrderRepository.RemoveLine(訂單編號, line.DetailId, out 訂單已刪除) == false)
                {
                    MessageBox.Show("查無要刪除的品項");
                }
                重新讀取(訂單編號);
                載入當日訂單();
                if (訂單已刪除)
                {
                    MessageBox.Show("訂單已無品項, 整筆訂單已刪除");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"刪除失敗, 原因:{ex.Message}");
            }
        }

        void 整筆刪除()
        {
            if (目前訂單 == null) { return; }
            if (MessageBox.Show($"確定要刪除訂單 #{目前訂單.OrderId} 嗎?", "刪除確認",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }
            try
            {
                if (OrderRepository.Delete(目前訂單.OrderId) == false)
                {
                    MessageBox.Show("查無要刪除的訂單");
                }
                目前訂單 = null;
                顯示訂單();
                載入當日訂單();
            }
            catch (Exception ex)
            {
                MessageBox.Show("刪除失敗, " + ex.Message);
            }
        }

        void 加入品項()
        {
            if (目前訂單 == null) { return; }
            OrderLine line = picker.建立品項();
            if (line == null)
            {
                MessageBox.Show("請先點選品項");
                return;
            }
            if (MessageBox.Show($"確定要將「{line.品名}」加入訂單 #{目前訂單.OrderId}?", "加入確認", MessageBoxButtons.YesNo) != DialogResult.Yes)
            {
                return;
            }
            int 訂單編號 = 目前訂單.OrderId;
            try
            {
                //新增明細與重算訂單總額在同一個交易中
                OrderRepository.AddLine(訂單編號, line);
                重新讀取(訂單編號);
                載入當日訂單();
                picker.清除選擇內容();
                listBox明細.SelectedIndex = listBox明細.Items.Count - 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("新增失敗, " + ex.Message);
            }
        }

        void 輸出訂單()
        {
            if (目前訂單 == null) { return; }
            //輸出前重新讀取, 確保是資料庫中最新的內容
            if (重新讀取(目前訂單.OrderId) == false || 目前訂單.品項.Count == 0)
            {
                MessageBox.Show("查無要輸出的訂單");
                return;
            }
            Order order = 目前訂單;
            List<string> 內容 = ReceiptFormatter.訂單(order.OrderId, order.時間, order.品項, order.is袋子);
            if (FileExport.另存文字檔(ReceiptFormatter.訂單檔名(order.OrderId, order.時間), 內容) == true)
            {
                MessageBox.Show("訂單輸出成功");
            }
        }
    }
}
