using System;
using System.Collections.Generic;
using System.Windows.Forms;
using WindowsFormsApp1.Data;
using WindowsFormsApp1.Models;
using WindowsFormsApp1.Services;

namespace WindowsFormsApp1
{
    /// <summary>
    /// 訂單查詢: 查詢、加入品項、刪除品項、刪除整筆訂單及輸出
    /// </summary>
    public partial class Order_Inquiry : Form
    {
        readonly ProductPicker picker;
        /// <summary>目前查詢的訂單, 尚未查詢時為 null</summary>
        Order 查詢訂單結果 = null;

        public Order_Inquiry(MenuCatalog 菜單)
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
        }

        int 查詢id => 查詢訂單結果 == null ? 0 : 查詢訂單結果.OrderId;

        private void Order_Inquiry_Load(object sender, EventArgs e)
        {
            picker.品項更新();
            顯示訂單();
        }

        /// <summary>
        /// 依輸入的訂單編號查詢, 查到回傳 true
        /// </summary>
        bool 查詢訂單()
        {
            if (txt訂單編號.Text == "")
            {
                MessageBox.Show("請輸入訂單編號");
                return false;
            }
            int 訂單編號;
            if (Int32.TryParse(txt訂單編號.Text, out 訂單編號) == false)
            {
                查詢訂單結果 = null;
                MessageBox.Show("訂單編號為數字");
                return false;
            }
            return 重新讀取(訂單編號, true);
        }

        /// <summary>
        /// 從資料庫重新讀取訂單並更新畫面
        /// </summary>
        bool 重新讀取(int 訂單編號, bool 查無時提示)
        {
            try
            {
                查詢訂單結果 = OrderRepository.Find(訂單編號);
            }
            catch (Exception ex)
            {
                查詢訂單結果 = null;
                顯示訂單();
                MessageBox.Show($"查詢失敗, 原因:{ex.Message}");
                return false;
            }
            顯示訂單();
            if (查詢訂單結果 == null && 查無時提示 == true)
            {
                MessageBox.Show("查無訂單");
            }
            return 查詢訂單結果 != null;
        }

        void 顯示訂單()
        {
            listBox訂單.Items.Clear();
            List<OrderLine> 品項 = 查詢訂單結果 == null ? new List<OrderLine>() : 查詢訂單結果.品項;
            bool 袋子 = 查詢訂單結果 != null && 查詢訂單結果.is袋子;
            foreach (OrderLine item in 品項)
            {
                listBox訂單.Items.Add(item.顯示文字());
            }
            int 總額 = PricingRules.訂單總額(品項, 袋子);
            lbl總價.Text = 袋子 ? $"共{總額}元(袋)" : $"共{總額}元";
            CupCount c = CupCount.From(品項);
            lbl杯子.Text = $"共{c.總杯數}杯({c.大杯}大{c.小杯}小)";
            if (查詢訂單結果 != null)
            {
                dtp日期.Value = 查詢訂單結果.時間;
            }
        }

        private void btn查詢_Click(object sender, EventArgs e)
        {
            查詢訂單();
        }

        private void btn刪除這筆_Click(object sender, EventArgs e)
        {
            if (查詢id == 0)
            {
                MessageBox.Show("請先查詢訂單");
                return;
            }
            if (listBox訂單.SelectedIndex < 0)
            {
                MessageBox.Show("請選擇要刪除的品項");
                return;
            }
            DialogResult result = MessageBox.Show("確定要刪除這筆嗎？", "刪除確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes)
            {
                return;
            }
            int 訂單編號 = 查詢id;
            try
            {
                int detailId = 查詢訂單結果.品項[listBox訂單.SelectedIndex].DetailId;
                //刪除明細與重算訂單總額在同一個交易中
                bool 訂單已刪除;
                if (OrderRepository.RemoveLine(訂單編號, detailId, out 訂單已刪除) == false)
                {
                    MessageBox.Show("無要刪除的訂單");
                    return;
                }
                重新讀取(訂單編號, false);
                MessageBox.Show(訂單已刪除 ? "項目刪除成功, 訂單已無品項, 整筆訂單已刪除" : "項目刪除成功");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"刪除失敗,原因:{ex.Message}");
            }
        }

        private void btn刪除全部_Click(object sender, EventArgs e)
        {
            if (查詢id == 0)
            {
                MessageBox.Show("請先查詢訂單");
                return;
            }
            DialogResult result = MessageBox.Show("確定要刪除這筆訂單嗎？", "刪除確認",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (result != DialogResult.Yes)
            {
                return;
            }
            try
            {
                if (OrderRepository.Delete(查詢id) == false)
                {
                    MessageBox.Show("查無刪除的訂單");
                    return;
                }
                查詢訂單結果 = null;
                顯示訂單();
                MessageBox.Show("訂單刪除成功");
            }
            catch (Exception ex)
            {
                MessageBox.Show("刪除失敗" + ex.Message);
            }
        }

        private void btn加入_Click(object sender, EventArgs e)
        {
            if (查詢id == 0)
            {
                MessageBox.Show("請先查詢訂單");
                return;
            }
            OrderLine line = picker.建立品項();
            if (line == null)
            {
                MessageBox.Show("請點選品項");
                return;
            }
            DialogResult result = MessageBox.Show("確認要新增品項到這個訂單?", "加入訂單確認", MessageBoxButtons.YesNo);
            if (result != DialogResult.Yes)
            {
                return;
            }
            int 訂單編號 = 查詢id;
            try
            {
                //新增明細與重算訂單總額在同一個交易中
                OrderRepository.AddLine(訂單編號, line);
                重新讀取(訂單編號, false);
                picker.清除選擇內容();
                MessageBox.Show("新增成功");
            }
            catch (Exception ex)
            {
                MessageBox.Show("新增失敗" + ex.Message);
            }
        }

        private void btn輸出_Click(object sender, EventArgs e)
        {
            if (查詢id == 0)
            {
                MessageBox.Show("請先查詢訂單");
                return;
            }
            //輸出前重新讀取, 確保是資料庫中最新的內容
            if (重新讀取(查詢id, false) == false || 查詢訂單結果.品項.Count == 0)
            {
                MessageBox.Show("查無要輸出的訂單");
                return;
            }
            Order order = 查詢訂單結果;
            List<string> 內容 = ReceiptFormatter.訂單(order.OrderId, order.時間, order.品項, order.is袋子);
            if (FileExport.另存文字檔(ReceiptFormatter.訂單檔名(order.OrderId, order.時間), 內容) == true)
            {
                MessageBox.Show("訂單輸出成功");
            }
        }

        private void btn返回選單_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
