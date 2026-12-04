using System;
using System.Collections.Generic;
using System.Windows.Forms;
using WindowsFormsApp1.Models;
using WindowsFormsApp1.Services;

namespace WindowsFormsApp1
{
    /// <summary>
    /// 點餐主畫面
    /// </summary>
    public partial class pos : Form
    {
        readonly MenuCatalog 菜單 = new MenuCatalog();
        readonly OrderCart 購物車 = new OrderCart();
        readonly ProductPicker picker;

        public pos()
        {
            InitializeComponent();
            UITheme.Apply(this);
            picker = new ProductPicker(菜單, tabControl1, new[]
            {
                new List<Button> { btn101, btn102, btn103, btn104, btn105, btn106, btn107, btn108, btn109, btn110, btn111, btn112 },
                new List<Button> { btn201, btn202, btn203, btn204, btn205, btn206, btn207, btn208, btn209, btn210, btn211, btn212 },
                new List<Button> { btn301, btn302, btn303, btn304, btn305, btn306, btn307, btn308, btn309, btn310, btn311, btn312 },
            },
                combo甜度, combo冰塊, combo加料, combo加味, label13,
                txt杯數, btn加杯, btn減杯, chk環保杯, radio大杯, txt單品總價);
            購物車.Changed += (o, e) => 顯示購物車();
            菜單.Changed += (o, e) => picker.品項更新();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                菜單.Reload(); //成功後由 Changed 事件更新品項按鈕
            }
            catch (Exception ex)
            {
                MessageBox.Show($"品項資料讀取失敗, 請確認資料庫連線及加料/加味資料後再重新開啟\n{ex.Message}");
                Close();
                return;
            }
            顯示購物車();
        }

        /// <summary>
        /// 購物車內容改變時更新訂單清單、杯數、總額及手提袋
        /// </summary>
        void 顯示購物車()
        {
            listBox訂單.Items.Clear();
            foreach (OrderLine 品項 in 購物車.Items)
            {
                listBox訂單.Items.Add(品項.顯示文字());
            }
            CupCount c = 購物車.杯數;
            lbl杯子.Text = $"共{c.總杯數}杯({c.大杯}大{c.小杯}小)";
            chk手提袋.Checked = 購物車.要袋子;
            btn結帳.Text = $"結帳(共{購物車.總額}元)";
        }

        private void bt加入訂單_Click(object sender, EventArgs e)
        {
            OrderLine line = picker.建立品項();
            if (line == null)
            {
                MessageBox.Show("請點選品項");
                return;
            }
            購物車.Add(line);
            picker.清除選擇內容();
            MessageBox.Show("選擇品項已加入訂單");
        }

        private void btn刪除這筆_Click(object sender, EventArgs e)
        {
            if (listBox訂單.SelectedIndex >= 0)
            {
                購物車.RemoveAt(listBox訂單.SelectedIndex);
                picker.清除選擇內容();
            }
            else
            {
                MessageBox.Show("請選擇移除品項");
            }
        }

        private void btn刪除全部_Click(object sender, EventArgs e)
        {
            if (購物車.Count > 0)
            {
                購物車.Clear();
                picker.清除選擇內容();
            }
            else
            {
                MessageBox.Show("無品項可移除");
            }
        }

        private void btn其他功能_Click(object sender, EventArgs e)
        {
            set myset = new set(菜單);
            myset.ShowDialog();
        }

        private void btn結帳_Click(object sender, EventArgs e)
        {
            if (購物車.Count > 0)
            {
                checkout mycheckout = new checkout(購物車);
                mycheckout.ShowDialog();
            }
            else
            {
                MessageBox.Show("請至少加入一杯品項");
            }
        }

        private void chk手提袋_CheckedChanged(object sender, EventArgs e)
        {
            購物車.要袋子 = chk手提袋.Checked;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                菜單.Reload(); //成功後由 Changed 事件更新品項按鈕
            }
            catch (Exception ex)
            {
                MessageBox.Show($"更新失敗, 請確認資料庫連線\n{ex.Message}");
                return;
            }
            MessageBox.Show("更新完成");
        }
    }
}
