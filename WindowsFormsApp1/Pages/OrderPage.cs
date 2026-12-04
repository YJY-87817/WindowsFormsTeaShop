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
    /// 點餐頁: 左邊品項、中間選項、右邊目前訂單及結帳 (原 pos + checkout 兩個視窗)
    /// </summary>
    public class OrderPage : UserControl, IPage
    {
        readonly OrderCart 購物車;
        readonly ProductPicker picker;

        readonly Label lbl訂單標題;
        readonly ListBox listBox訂單;
        readonly Button btn刪除這筆;
        readonly Button btn清空;
        readonly CheckBox chk手提袋;
        readonly Label lbl杯子;
        readonly Label lbl總額;
        readonly Button btn加入訂單;
        readonly Button btn結帳;
        readonly Panel pnl結帳完成;
        readonly Button btn輸出訂單;
        readonly Button btn下一筆;

        /// <summary>剛結帳完成的訂單 (可輸出), 開始下一筆後為 null</summary>
        Order 已結帳 = null;

        public OrderPage(MenuCatalog 菜單, OrderCart 購物車)
        {
            this.購物車 = 購物車;
            picker = new ProductPicker(菜單);
            Dock = DockStyle.Fill;

            TableLayoutPanel 版面 = UITheme.分欄(50, 22, 28);

            // ---- 左: 品項 ----
            版面.Controls.Add(picker.品項面板, 0, 0);

            // ---- 中: 選項 ----
            Panel 選項卡 = UITheme.卡片區塊();
            TableLayoutPanel 選項 = UITheme.分列(44, 0, 76);
            選項.Controls.Add(UITheme.區塊標題("選項"), 0, 0);
            選項.Controls.Add(picker.選項面板, 0, 1);
            btn加入訂單 = UITheme.按鈕("btn加入訂單", "加入訂單", (s, e) => 加入訂單());
            btn加入訂單.Font = UITheme.標題;
            選項.Controls.Add(btn加入訂單, 0, 2);
            選項卡.Controls.Add(選項);
            版面.Controls.Add(選項卡, 1, 0);

            // ---- 右: 目前訂單 ----
            Panel 訂單卡 = UITheme.卡片區塊();
            TableLayoutPanel 訂單 = UITheme.分列(44, 0, 64, 60, 36, 48, 80);
            lbl訂單標題 = UITheme.區塊標題("目前訂單");
            lbl訂單標題.Name = "lbl訂單標題";
            訂單.Controls.Add(lbl訂單標題, 0, 0);

            listBox訂單 = UITheme.觸控清單("listBox訂單");
            訂單.Controls.Add(listBox訂單, 0, 1);

            TableLayoutPanel 刪除列 = UITheme.分欄(50, 50);
            btn刪除這筆 = UITheme.按鈕("btn刪除這筆", "刪除這筆", (s, e) => 刪除這筆());
            btn清空 = UITheme.按鈕("btn清空", "清空", (s, e) => 清空());
            刪除列.Controls.Add(btn刪除這筆, 0, 0);
            刪除列.Controls.Add(btn清空, 1, 0);
            訂單.Controls.Add(刪除列, 0, 2);

            chk手提袋 = new CheckBox
            {
                Name = "chk手提袋",
                Text = $"手提袋 (+{PricingRules.袋子費用}元)",
                Appearance = Appearance.Button,
                Font = UITheme.內文粗,
                Dock = DockStyle.Fill,
                Margin = new Padding(4),
            };
            chk手提袋.CheckedChanged += (s, e) => 購物車.要袋子 = chk手提袋.Checked;
            訂單.Controls.Add(chk手提袋, 0, 3);

            lbl杯子 = new Label { Name = "lbl杯子", Font = UITheme.內文, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight };
            訂單.Controls.Add(lbl杯子, 0, 4);
            lbl總額 = new Label { Name = "lbl總額", Font = UITheme.金額, ForeColor = UITheme.主色_深, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight };
            訂單.Controls.Add(lbl總額, 0, 5);

            //結帳按鈕與結帳完成後的 [輸出訂單][下一筆] 放在同一格切換
            Panel 結帳格 = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0) };
            btn結帳 = UITheme.按鈕("btn結帳", "結帳", (s, e) => 結帳());
            btn結帳.Font = UITheme.金額;
            pnl結帳完成 = new Panel { Dock = DockStyle.Fill, Visible = false };
            TableLayoutPanel 完成列 = UITheme.分欄(50, 50);
            btn輸出訂單 = UITheme.按鈕("btn輸出訂單", "輸出訂單", (s, e) => 輸出訂單());
            btn下一筆 = UITheme.按鈕("btn下一筆", "下一筆", (s, e) => 下一筆());
            完成列.Controls.Add(btn輸出訂單, 0, 0);
            完成列.Controls.Add(btn下一筆, 1, 0);
            pnl結帳完成.Controls.Add(完成列);
            結帳格.Controls.Add(btn結帳);
            結帳格.Controls.Add(pnl結帳完成);
            訂單.Controls.Add(結帳格, 0, 6);

            訂單卡.Controls.Add(訂單);
            版面.Controls.Add(訂單卡, 2, 0);

            Controls.Add(版面);
            UITheme.Apply(this);
            UITheme.套用按鈕(btn下一筆, UITheme.按鈕類型.主要);

            購物車.Changed += (o, e) => 顯示購物車();
            菜單.Changed += (o, e) => picker.品項更新();
            picker.品項更新();
            顯示購物車();
        }

        public void 顯示() { }

        /// <summary>有品項但尚未結帳 (關閉程式前提醒)</summary>
        public bool 有未結帳品項 => 已結帳 == null && 購物車.Count > 0;

        public ProductPicker Picker => picker;

        void 顯示購物車()
        {
            listBox訂單.Items.Clear();
            foreach (OrderLine 品項 in 購物車.Items)
            {
                listBox訂單.Items.Add(品項.顯示文字());
            }
            CupCount c = 購物車.杯數;
            lbl杯子.Text = $"共 {c.總杯數} 杯 ({c.大杯}大 {c.小杯}小)";
            chk手提袋.Checked = 購物車.要袋子;
            lbl總額.Text = $"合計 {購物車.總額} 元";
            btn結帳.Text = 購物車.Count > 0 ? $"結帳  {購物車.總額} 元" : "結帳";
            更新狀態();
        }

        /// <summary>
        /// 結帳完成後鎖定目前訂單, 只能輸出或開始下一筆
        /// </summary>
        void 更新狀態()
        {
            bool 完成 = 已結帳 != null;
            lbl訂單標題.Text = 完成 ? $"訂單 #{已結帳.OrderId} 已結帳" : "目前訂單";
            lbl訂單標題.ForeColor = 完成 ? UITheme.主色_深 : UITheme.文字;
            btn結帳.Visible = !完成;
            pnl結帳完成.Visible = 完成;
            btn刪除這筆.Enabled = !完成;
            btn清空.Enabled = !完成;
            chk手提袋.Enabled = !完成;
        }

        void 加入訂單()
        {
            OrderLine line = picker.建立品項();
            if (line == null)
            {
                MessageBox.Show("請先點選品項");
                return;
            }
            if (已結帳 != null)
            {
                開始下一筆(); //上一筆已結帳, 直接開始新的訂單
            }
            購物車.Add(line);
            picker.清除選擇內容();
            listBox訂單.SelectedIndex = listBox訂單.Items.Count - 1; //標示剛加入的品項
        }

        void 刪除這筆()
        {
            if (listBox訂單.SelectedIndex < 0)
            {
                MessageBox.Show("請選擇要移除的品項");
                return;
            }
            購物車.RemoveAt(listBox訂單.SelectedIndex);
        }

        void 清空()
        {
            if (購物車.Count == 0)
            {
                return;
            }
            if (MessageBox.Show("確定要清空目前訂單嗎?", "清空確認", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                購物車.Clear();
                picker.清除選擇內容();
            }
        }

        void 結帳()
        {
            if (購物車.Count == 0)
            {
                MessageBox.Show("請至少加入一杯品項");
                return;
            }
            DialogResult result = MessageBox.Show($"共 {購物車.杯數.總杯數} 杯, 合計 {購物車.總額} 元\n結帳後需到訂單管理才可修改訂單, 確定送出?",
                "訂單確認", MessageBoxButtons.YesNo);
            if (result != DialogResult.Yes)
            {
                return;
            }
            List<OrderLine> 品項 = 購物車.Snapshot();
            bool 要袋子 = 購物車.要袋子;
            DateTime 時間 = DateTime.Now;
            int newId;
            try
            {
                //訂單與明細在同一個交易中寫入, 任一失敗全部復原
                newId = OrderRepository.Save(品項, 要袋子, 時間);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"結帳失敗, 訂單未儲存, 可再試一次。原因:{ex.Message}");
                return;
            }
            已結帳 = new Order { OrderId = newId, 時間 = 時間, is袋子 = 要袋子, 品項 = 品項, 總額 = PricingRules.訂單總額(品項, 要袋子) };
            更新狀態();
        }

        void 輸出訂單()
        {
            if (已結帳 == null)
            {
                return;
            }
            List<string> 內容 = ReceiptFormatter.訂單(已結帳.OrderId, 已結帳.時間, 已結帳.品項, 已結帳.is袋子);
            if (FileExport.另存文字檔(ReceiptFormatter.訂單檔名(已結帳.OrderId, 已結帳.時間), 內容) == true)
            {
                MessageBox.Show("訂單輸出成功");
            }
        }

        void 下一筆()
        {
            開始下一筆();
        }

        void 開始下一筆()
        {
            已結帳 = null;
            購物車.Reset(); //下一筆訂單預設不要袋子
            picker.清除選擇內容();
        }
    }
}
