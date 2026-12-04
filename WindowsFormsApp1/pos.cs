using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1.Models;
using WindowsFormsApp1.Services;

namespace WindowsFormsApp1
{
    public partial class pos : Form
    {
        List<Button> list品項按鈕集合1 = new List<Button>();
        List<Button> list品項按鈕集合2 = new List<Button>();
        List<Button> list品項按鈕集合3 = new List<Button>();
        List<string> list甜度 = new List<string>();
        List<string> list冰塊 = new List<string>();
        int 杯數 = 0;
        int 單價 = 0;
        int 單品總價 = 0;
        string 單品品項 = "";
        string 甜度 = "";
        string 冰塊 = "";
        string 加料 = "";
        string 加味 = "";
        bool is大小杯 = true; //true:大杯 false:小杯
        bool is環保杯 = false; //true:有環保杯
        readonly MenuCatalog 菜單 = new MenuCatalog();
        readonly OrderCart 購物車 = new OrderCart();

        public pos()
        {
            InitializeComponent();
            UITheme.Apply(this);
            購物車.Changed += (o, e) => 顯示購物車();
            菜單.Changed += (o, e) => { 品項更新(); 清除選擇內容(); };
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            list品項按鈕集合1.Add(btn101); list品項按鈕集合1.Add(btn102); list品項按鈕集合1.Add(btn103); list品項按鈕集合1.Add(btn104);
            list品項按鈕集合1.Add(btn105); list品項按鈕集合1.Add(btn106); list品項按鈕集合1.Add(btn107); list品項按鈕集合1.Add(btn108);
            list品項按鈕集合1.Add(btn109); list品項按鈕集合1.Add(btn110); list品項按鈕集合1.Add(btn111); list品項按鈕集合1.Add(btn112);
            
            list品項按鈕集合2.Add(btn201); list品項按鈕集合2.Add(btn202); list品項按鈕集合2.Add(btn203); list品項按鈕集合2.Add(btn204);
            list品項按鈕集合2.Add(btn205); list品項按鈕集合2.Add(btn206); list品項按鈕集合2.Add(btn207); list品項按鈕集合2.Add(btn208);
            list品項按鈕集合2.Add(btn209); list品項按鈕集合2.Add(btn210); list品項按鈕集合2.Add(btn211); list品項按鈕集合2.Add(btn212);

            list品項按鈕集合3.Add(btn301); list品項按鈕集合3.Add(btn302); list品項按鈕集合3.Add(btn303); list品項按鈕集合3.Add(btn304);
            list品項按鈕集合3.Add(btn305); list品項按鈕集合3.Add(btn306); list品項按鈕集合3.Add(btn307); list品項按鈕集合3.Add(btn308);
            list品項按鈕集合3.Add(btn309); list品項按鈕集合3.Add(btn310); list品項按鈕集合3.Add(btn311); list品項按鈕集合3.Add(btn312);

            try
            {
                菜單.Reload(); //成功後由 Changed 事件更新按鈕
            }
            catch (Exception ex)
            {
                MessageBox.Show($"品項資料讀取失敗, 請確認資料庫連線及加料/加味資料後再重新開啟\n{ex.Message}");
                Close();
                return;
            }
            
            //預設
            combo冰塊.SelectedIndex = 1;
            冰塊 = list冰塊[1];
            combo甜度.SelectedIndex = 3;
            甜度 = list甜度[3];
            combo加料.SelectedIndex = 0;
            加料 = 菜單.加料[0].名稱;
            combo加味.SelectedIndex = 0;
            加味 = 菜單.加味[0].名稱;
            杯數 = 1;
            txt杯數.Text = $"{杯數}";
            chk環保杯.Checked = false;
            chk手提袋.Checked = false;
            radio大杯.Checked = true;
            顯示購物車();
            計算單品總價();
        }

        /// <summary>
        /// 購物車內容改變時更新訂單清單、杯數、總額及手提袋
        /// </summary>
        void 顯示購物車()
        {
            listbox重整();
            計算杯數();
            chk手提袋.Checked = 購物車.要袋子;
            btn結帳.Text = $"結帳(共{購物車.總額}元)";
        }

        void 品項更新()
        {
            //依類別把販售中飲品放到各頁籤的按鈕上, Tag 存放 Product
            List<Button>[] 各頁按鈕 = { list品項按鈕集合1, list品項按鈕集合2, list品項按鈕集合3 };
            MenuCategory[] 各頁類別 = { MenuCategory.茶, MenuCategory.奶茶, MenuCategory.無咖啡因 };
            int 未顯示 = 0;
            for (int page = 0; page < 各頁按鈕.Length; page += 1)
            {
                foreach (Button btn in 各頁按鈕[page])
                {
                    btn.Text = string.Empty;
                    btn.Tag = null;
                    btn.Click -= dButton_Click;
                }
                List<Product> 品項 = 菜單.飲品Of(各頁類別[page]);
                for (int i = 0; i < 品項.Count; i += 1)
                {
                    if (i >= 各頁按鈕[page].Count)
                    {
                        未顯示 += 1; //該頁按鈕已滿
                        continue;
                    }
                    Button btn = 各頁按鈕[page][i];
                    btn.Text = $"{品項[i].名稱}\n{品項[i].價格}元";
                    btn.Tag = 品項[i];
                    btn.Click += dButton_Click;
                }
            }
            //依有無品項更新按鈕外觀 (空位按鈕停用)
            list品項按鈕集合1.ForEach(b => UITheme.SetProductSelected(b, false));
            list品項按鈕集合2.ForEach(b => UITheme.SetProductSelected(b, false));
            list品項按鈕集合3.ForEach(b => UITheme.SetProductSelected(b, false));
            if (未顯示 > 0)
            {
                MessageBox.Show($"每類最多顯示 {PricingRules.每頁品項數} 個販售中品項, 有 {未顯示} 個品項未顯示, 請至品項管理調整");
            }

            list甜度.Clear();
            list甜度.Add("正常糖");
            list甜度.Add("半糖");
            list甜度.Add("微糖");
            list甜度.Add("無糖");
            list冰塊.Clear();
            list冰塊.Add("正常冰");
            list冰塊.Add("少冰");
            list冰塊.Add("微冰");
            list冰塊.Add("去冰");
            combo冰塊.Items.Clear();
            combo甜度.Items.Clear();
            combo加料.Items.Clear();
            combo加味.Items.Clear();
            for (int i = 0; i < list甜度.Count; i += 1)
            {
                combo甜度.Items.Add($"{list甜度[i]}");
            }
            for (int i = 0; i < list冰塊.Count; i += 1)
            {
                combo冰塊.Items.Add($"{list冰塊[i]}");
            }
            菜單.加料.ForEach(x => combo加料.Items.Add(x.名稱));
            菜單.加味.ForEach(x => combo加味.Items.Add(x.名稱));
        }

        void 計算單品總價()
        {
            if (combo加料.SelectedIndex == -1)
            {
                combo加料.SelectedIndex = 0;
            }
            if (combo加味.SelectedIndex == -1)
            {
                combo加味.SelectedIndex = 0;
            }
            if (單價 == 0)
            {
                txt單品總價.Text = $"0";
                return;
            }
            單品總價 = PricingRules.單品總價(單價,
                菜單.加料[combo加料.SelectedIndex].價格,
                菜單.加味[combo加味.SelectedIndex].價格,
                radio大杯.Checked, chk環保杯.Checked, 杯數);
            txt單品總價.Text = $"{單品總價}";
        }
        void 計算杯數()
        {
            CupCount c = 購物車.杯數;
            lbl杯子.Text = $"共{c.總杯數}杯({c.大杯}大{c.小杯}小)";
        }
        void 清除選擇內容() 
        {
            list品項按鈕集合1.ForEach(b => UITheme.SetProductSelected(b, false));
            list品項按鈕集合2.ForEach(b => UITheme.SetProductSelected(b, false));
            list品項按鈕集合3.ForEach(b => UITheme.SetProductSelected(b, false));
            單品品項 = "";
            單價 = 0;
            combo冰塊.SelectedIndex = 1;
            冰塊 = list冰塊[1];
            combo甜度.SelectedIndex = 3;
            甜度 = list甜度[3];
            combo加料.SelectedIndex = 0;
            加料 = 菜單.加料[0].名稱;
            combo加味.SelectedIndex = 0;
            加味 = 菜單.加味[0].名稱;
            杯數 = 1;
            txt杯數.Text = $"{杯數}";
            chk環保杯.Checked = false;
            radio大杯.Checked = true;
            計算單品總價();
        }

        void listbox重整() 
        {
            listBox訂單.Items.Clear();
            foreach (OrderLine 品項 in 購物車.Items)
            {
                listBox訂單.Items.Add(品項.顯示文字());
            }
        }

        private void bt加入訂單_Click(object sender, EventArgs e)
        {
            if (單品品項 != "")
            {
                購物車.Add(new OrderLine
                {
                    品名 = 單品品項,
                    is環保杯 = is環保杯,
                    is大杯 = is大小杯,
                    單價 = 單價,
                    杯數 = 杯數,
                    小計 = 單品總價,
                    甜度 = 甜度,
                    冰塊 = 冰塊,
                    加料 = 加料,
                    加味 = 加味,
                });
                清除選擇內容();
                MessageBox.Show("選擇品項已加入訂單");
            }
            else 
            {
                MessageBox.Show("請點選品項");
            }
        }

        private void btn刪除這筆_Click(object sender, EventArgs e)
        {
            if (listBox訂單.SelectedIndex >= 0)
            {
                購物車.RemoveAt(listBox訂單.SelectedIndex);
                清除選擇內容();
            }
            else
            {
                MessageBox.Show("請選擇移除品項");
            }
        }

        private void btn刪除全部_Click(object sender, EventArgs e)
        {
            if (listBox訂單.Items.Count > 0)
            {
                購物車.Clear();
                清除選擇內容();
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

        private void btn加杯_Click(object sender, EventArgs e)
        {
            杯數 += 1;
            txt杯數.Text = $"{杯數}";
        }

        private void btn減杯_Click(object sender, EventArgs e)
        {
            杯數 -= 1;
            txt杯數.Text = $"{杯數}";
        }
        private void dButton_Click(object sender, EventArgs e)
        { //共用事件
            Button btn = (Button)sender;
            list品項按鈕集合1.ForEach(b => UITheme.SetProductSelected(b, false));
            list品項按鈕集合2.ForEach(b => UITheme.SetProductSelected(b, false));
            list品項按鈕集合3.ForEach(b => UITheme.SetProductSelected(b, false));
            UITheme.SetProductSelected(btn, true);
            Product 品項 = (Product)btn.Tag;
            單品品項 = 品項.名稱;
            單價 = 品項.價格;

            計算單品總價();
        }

        private void txt杯數_TextChanged_1(object sender, EventArgs e)
        {
            if (txt杯數.Text != "")
            {
                bool is杯數正確 = Int32.TryParse(txt杯數.Text, out 杯數);

                if ((is杯數正確 == true) && (杯數 > 0) && (杯數 < 100))
                {
                    //杯數正確
                }
                else
                {   //杯數錯誤
                    MessageBox.Show("杯數輸入錯誤, 請輸入(1-99)杯");
                    杯數 = 1;
                    txt杯數.Text = $"{杯數}";
                }
            }
            else
            {
                杯數 = 1;
                txt杯數.Text = $"{杯數}";
            }
            計算單品總價();
        }

        private void combo加料_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(combo加料.SelectedIndex >= 0 && 單價 > 0)
            {
                計算單品總價();
            }
            if (combo加料.SelectedIndex >= 0 && combo加料.SelectedIndex < 菜單.加料.Count)
            {
                加料 = 菜單.加料[combo加料.SelectedIndex].名稱;
            }
        }

        private void combo加味_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (combo加味.SelectedIndex >= 0 && 單價 > 0)
            {
                計算單品總價();
            }
            if (combo加味.SelectedIndex >= 0 && combo加味.SelectedIndex < 菜單.加味.Count)
            {
                加味 = 菜單.加味[combo加味.SelectedIndex].名稱;
            }
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            TabPage selectedPage = tabControl1.SelectedTab;
            if (selectedPage == tabPage奶 || selectedPage == tabPage無咖啡因)
            {
                combo加味.Visible = false;
                label13.Visible = false;
                清除選擇內容();
                計算單品總價();
            }
            else 
            {
                combo加味.Visible = true;
                label13.Visible = true;
                清除選擇內容();
                計算單品總價();
            }
        }

        private void chk環保杯_CheckedChanged(object sender, EventArgs e)
        {
            if (chk環保杯.Checked == true)
            {
                is環保杯 = true;
            }
            else
            {
                is環保杯 = false;
            }
            計算單品總價();
        }

        private void radio大杯_CheckedChanged(object sender, EventArgs e)
        {
            if (radio大杯.Checked == true)
            {
                is大小杯 = true;
            }
            else
            {
                is大小杯 = false;
            }
            計算單品總價();
        }

        private void radio小杯_CheckedChanged(object sender, EventArgs e)
        {
            if (radio小杯.Checked == true)
            {
                is大小杯 = false;
            }
            else
            {
                is大小杯 = true;
            }
            計算單品總價();
        }

        private void chk手提袋_CheckedChanged(object sender, EventArgs e)
        {
            購物車.要袋子 = chk手提袋.Checked;
        }


        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                菜單.Reload(); //成功後由 Changed 事件更新按鈕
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
