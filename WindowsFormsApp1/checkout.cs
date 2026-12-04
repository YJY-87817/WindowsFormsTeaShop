using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Forms;
using WindowsFormsApp1.Data;
using WindowsFormsApp1.Models;
using WindowsFormsApp1.Services;

namespace WindowsFormsApp1
{
    public partial class checkout : Form
    {
        readonly OrderCart 購物車;
        int Cup = 0;
        int LC = 0;
        int SC = 0;
        //以下為結帳時儲存的資料, 輸出訂單時使用
        int checkprice = 0;
        bool isBag = false;
        int newId = 0;
        DateTime datetimecheck = DateTime.Now;
        List<OrderLine> 已結帳品項 = new List<OrderLine>();

        public checkout(OrderCart 購物車)
        {
            this.購物車 = 購物車;
            InitializeComponent();
            UITheme.Apply(this);
            購物車.Changed += 購物車_Changed;
            FormClosed += checkout_FormClosed;
        }

        private void checkout_FormClosed(object sender, FormClosedEventArgs e)
        {
            購物車.Changed -= 購物車_Changed;
            //已結帳(含直接按 X 關閉)時清空訂單, 避免同一筆訂單被重複結帳
            if (newId > 0)
            {
                購物車.Reset();
            }
        }

        private void checkout_Load(object sender, EventArgs e)
        {
            顯示購物車();
        }

        void 購物車_Changed(object sender, EventArgs e)
        {
            顯示購物車();
        }

        void 顯示購物車()
        {
            listBox訂單.Items.Clear();
            foreach (OrderLine item in 購物車.Items)
            {
                listBox訂單.Items.Add(item.顯示文字());
            }
            txt總額.Text = 購物車.總額.ToString();
            計算杯數();
            chk手提袋.Checked = 購物車.要袋子;
        }

        void 計算杯數()
        {
            CupCount c = 購物車.杯數;
            Cup = c.總杯數;
            LC = c.大杯;
            SC = c.小杯;
            txt杯數.Text = Cup.ToString();
            lbl大小.Text = $"{LC}大{SC}小";
        }

        private void btn返回_Click(object sender, EventArgs e)
        {
            Close(); //關閉表單
        }

        private void btnDelOne_Click(object sender, EventArgs e)
        {
            if (listBox訂單.SelectedIndex >= 0)
            {
                購物車.RemoveAt(listBox訂單.SelectedIndex);
            }
            else
            {
                MessageBox.Show("請選擇移除品項");
            }
        }

        private void btnDelAll_Click(object sender, EventArgs e)
        {
            if (購物車.Count > 0)
            {
                購物車.Clear();
            }
            else
            {
                MessageBox.Show("無品項可移除");
            }
        }

        private void btn輸出_Click(object sender, EventArgs e)
        {
            if (newId > 0) 
            {
                string str預設檔案輸出路徑 = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                string str檔名 = $"{datetimecheck.ToString("yyMMddHHmmss")}_{newId.ToString()}{"訂購單.txt"}";
                string str完整路徑檔名 = str預設檔案輸出路徑 + @"\" + str檔名;
                Console.WriteLine(str完整路徑檔名);

                SaveFileDialog sfd = new SaveFileDialog();
                sfd.InitialDirectory = str預設檔案輸出路徑;
                sfd.FileName = str檔名;
                sfd.Filter = "文字檔 Text File|*.txt";
                DialogResult R = sfd.ShowDialog();

                if (R == DialogResult.OK)
                { 
                    str完整路徑檔名 = sfd.FileName;
                    Console.WriteLine(str完整路徑檔名);
                }
                else
                {
                    return;
                }
                
                //訂單輸出
                List<string> list訂單內容 = new List<string>();
                list訂單內容.Add("------------------------- 飲料店訂單 ------------------------");
                list訂單內容.Add("--------------------------------------------------------------");
                list訂單內容.Add($"訂購時間 {datetimecheck}");
                list訂單內容.Add($"訂單編號 {newId}");
                list訂單內容.Add($"============= << 訂單品項 >> =============");

                foreach (OrderLine item in 已結帳品項)
                {
                    list訂單內容.Add(item.收據文字());
                }
                list訂單內容.Add($"共{Cup}杯{LC}大{SC}小");
                if (isBag == true) //使用結帳時儲存的資料
                {
                    list訂單內容.Add($"(塑膠袋 {PricingRules.袋子費用} 元)");
                }
                list訂單內容.Add($"======================================");
                list訂單內容.Add($"總共 {checkprice} 元");
                list訂單內容.Add($"======================================");
                list訂單內容.Add($"============= << 謝謝光臨 >> ==============");


                File.WriteAllLines(str完整路徑檔名, list訂單內容, Encoding.UTF8);
                MessageBox.Show("訂單輸出成功");
            }

            else
            {
                MessageBox.Show("請先結帳在輸出訂單");
            }
        }

        private void btn結帳_Click(object sender, EventArgs e)
        {
            if (購物車.Count == 0)
            {
                MessageBox.Show("至少加入一個品項");
                return;
            }
            DialogResult result = MessageBox.Show("結帳後需到訂單管理才可修改訂單，確定送出?", "訂單確認", MessageBoxButtons.YesNo);
            if (result != DialogResult.Yes)
            {
                return;
            }
            計算杯數();
            List<OrderLine> 品項 = 購物車.Snapshot();
            bool 要袋子 = 購物車.要袋子;
            DateTime 時間 = DateTime.Now;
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
            //全部成功才保存結帳資料
            已結帳品項 = 品項;
            isBag = 要袋子;
            checkprice = PricingRules.訂單總額(品項, 要袋子);
            datetimecheck = 時間;
            btn返回.Enabled = false;
            btnDelOne.Enabled = false;
            btnDelAll.Enabled = false;
            chk手提袋.Enabled = false; //已結帳, 不可再修改袋子
            btn結帳.Enabled = false;
            MessageBox.Show($"完成結帳,訂單編號為{newId}");
        }

        private void chk手提袋_CheckedChanged(object sender, EventArgs e)
        {
            購物車.要袋子 = chk手提袋.Checked;
        }

        private void btn新增下一筆_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show($"將會清空目前選單, 請確認是否已結帳輸出訂單", "新增確認", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                購物車.Reset(); //下一筆訂單預設不要袋子
                Close();
            }
        }
    }
}
