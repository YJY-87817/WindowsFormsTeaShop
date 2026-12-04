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
        public pos()
        {
            InitializeComponent();
            UITheme.Apply(this);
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

            //連線字串設定在 App.config (預設為 Docker 測試資料庫)
            GlobalVar.strDBConnectionString = Properties.Settings.Default.myteashopConnectionString;
            bool is讀取成功 = GlobalVar.連線更新資料();

            品項更新();
            if (is讀取成功 == false || GlobalVar.list加料.Count == 0 || GlobalVar.list加味.Count == 0)
            {
                MessageBox.Show("品項資料讀取失敗, 請確認資料庫連線及加料/加味資料後再重新開啟");
                Close();
                return;
            }
            
            //預設
            combo冰塊.SelectedIndex = 1;
            冰塊 = list冰塊[1];
            combo甜度.SelectedIndex = 3;
            甜度 = list甜度[3];
            combo加料.SelectedIndex = 0;
            加料 = GlobalVar.list加料[0];
            combo加味.SelectedIndex = 0;
            加味 = GlobalVar.list加味[0];
            杯數 = 1;
            txt杯數.Text = $"{杯數}";
            chk環保杯.Checked = false;
            chk手提袋.Checked = false;
            radio大杯.Checked = true;
            btn結帳.Text = $"結帳(共{GlobalVar.結帳金額()}元)";
            計算單品總價();
        }

        void 品項更新()
        {
            foreach (Button btn in list品項按鈕集合1)
            {
                btn.Text = string.Empty;
                btn.Tag = null;
                btn.Click -= dButton_Click;
            }
            foreach (Button btn in list品項按鈕集合2)
            {
                btn.Text = string.Empty;
                btn.Tag = null;
                btn.Click -= dButton_Click;
            }
            foreach (Button btn in list品項按鈕集合3)
            {
                btn.Text = string.Empty;
                btn.Tag = null;
                btn.Click -= dButton_Click;
            }

            int f = 0; int s = 0; int t = 0;
            int 未顯示 = 0;
            for (int i = 0; i < GlobalVar.btnlistId.Count; i += 1)
            {
                if ((GlobalVar.btnlistId[i] == 0 && f >= list品項按鈕集合1.Count)
                    || (GlobalVar.btnlistId[i] == 1 && s >= list品項按鈕集合2.Count)
                    || (GlobalVar.btnlistId[i] == 2 && t >= list品項按鈕集合3.Count))
                {
                    未顯示 += 1; //該頁按鈕已滿
                    continue;
                }
                if (GlobalVar.btnlistId[i] == 0)
                {
                    list品項按鈕集合1[f].Text = $"{GlobalVar.list商品名稱[i]}\n{GlobalVar.list商品價格[i]}元";
                    list品項按鈕集合1[f].Tag = i;
                    //Console.WriteLine($"第1頁:{GlobalVar.btnlistId[i]} {GlobalVar.list商品名稱[i]} {GlobalVar.list商品價格[i]}");
                    list品項按鈕集合1[f].Click += dButton_Click;
                    f += 1;
                }
                else if (GlobalVar.btnlistId[i] == 1)
                {
                    list品項按鈕集合2[s].Text = $"{GlobalVar.list商品名稱[i]}\n{GlobalVar.list商品價格[i]}元";
                    list品項按鈕集合2[s].Tag = i;
                    //Console.WriteLine($"第2頁:{GlobalVar.btnlistId[i]} {GlobalVar.list商品名稱[i]} {GlobalVar.list商品價格[i]}");
                    list品項按鈕集合2[s].Click += dButton_Click;
                    s += 1;
                }
                else if (GlobalVar.btnlistId[i] == 2)
                {
                    list品項按鈕集合3[t].Text = $"{GlobalVar.list商品名稱[i]}\n{GlobalVar.list商品價格[i]}元";
                    list品項按鈕集合3[t].Tag = i;
                    //Console.WriteLine($"第3頁:{GlobalVar.btnlistId[i]} {GlobalVar.list商品名稱[i]} {GlobalVar.list商品價格[i]}");
                    list品項按鈕集合3[t].Click += dButton_Click;
                    t += 1;
                }
            }
            //依有無品項更新按鈕外觀 (空位按鈕停用)
            list品項按鈕集合1.ForEach(b => UITheme.SetProductSelected(b, false));
            list品項按鈕集合2.ForEach(b => UITheme.SetProductSelected(b, false));
            list品項按鈕集合3.ForEach(b => UITheme.SetProductSelected(b, false));
            if (未顯示 > 0)
            {
                MessageBox.Show($"每類最多顯示 {list品項按鈕集合1.Count} 個販售中品項, 有 {未顯示} 個品項未顯示, 請至品項管理調整");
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
            for (int i = 0; i < GlobalVar.list加料.Count; i += 1)
            {
                combo加料.Items.Add($"{GlobalVar.list加料[i]}");
            }
            for (int i = 0; i < GlobalVar.list加味.Count; i += 1)
            {
                combo加味.Items.Add($"{GlobalVar.list加味[i]}");
            }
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
            單品總價 = GlobalVar.計算單品總價(單價,
                GlobalVar.list加料價格[combo加料.SelectedIndex],
                GlobalVar.list加味價格[combo加味.SelectedIndex],
                radio大杯.Checked, chk環保杯.Checked, 杯數);
            txt單品總價.Text = $"{單品總價}";
        }
        void 計算杯數()
        {
            int Cup = 0;
            int LC = 0;
            int SC = 0;
            foreach (ArrayList item in GlobalVar.list訂單集合)
            {
                Cup += (int)item[4];
                if ((bool)item[2] == false) { SC += (int)item[4]; }
                else if ((bool)item[2] == true) { LC += (int)item[4]; }
            }
            lbl杯子.Text = $"共{Cup}杯({LC}大{SC}小)";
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
            加料 = GlobalVar.list加料[0];
            combo加味.SelectedIndex = 0;
            加味 = GlobalVar.list加味[0];
            杯數 = 1;
            txt杯數.Text = $"{杯數}";
            chk環保杯.Checked = false;
            radio大杯.Checked = true;
            計算單品總價();
        }

        void listbox重整() 
        {
            listBox訂單.Items.Clear();
            foreach (ArrayList 品項 in GlobalVar.list訂單集合)
            {
                string 品項名稱 = (string)品項[0];
                string 環保杯 = "";
                if ((bool)品項[1] == true) { 環保杯 = "(環)"; }
                ;
                string 大小杯 = "";
                if ((bool)品項[2] == false) { 大小杯 = "小"; }
                else if ((bool)品項[2] == true) { 大小杯 = "大"; }
                int 杯數 = (int)品項[4];
                int 單品總價 = (int)品項[5];
                string 甜度 = (string)品項[6];
                string 冰塊 = (string)品項[7];
                string 加料 = (string)品項[8];
                string 加味 = (string)品項[9];

                string strItem = $"{品項名稱}({大小杯})×{杯數}{環保杯} {甜度} {冰塊} {加料} {加味}{單品總價}元";
                listBox訂單.Items.Add(strItem);
            }
        }

        private void bt加入訂單_Click(object sender, EventArgs e)
        {
            if (單品品項 != "")
            {
                listBox訂單.Items.Clear();
                ArrayList 訂購單品資料 = new ArrayList();
                訂購單品資料.Add(單品品項);
                訂購單品資料.Add(is環保杯);
                訂購單品資料.Add(is大小杯);
                訂購單品資料.Add(單價);
                訂購單品資料.Add(杯數);
                訂購單品資料.Add(單品總價);
                訂購單品資料.Add(甜度);
                訂購單品資料.Add(冰塊);
                訂購單品資料.Add(加料);
                訂購單品資料.Add(加味);
                GlobalVar.list訂單集合.Add(訂購單品資料);
                listbox重整();
                清除選擇內容();
                btn結帳.Text = $"結帳(共{GlobalVar.結帳金額()}元)";
                計算單品總價();
                計算杯數();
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
                int delIdx = listBox訂單.SelectedIndex;
                GlobalVar.list訂單集合.RemoveAt(delIdx);
                listbox重整();
                清除選擇內容();
                btn結帳.Text = $"結帳(共{GlobalVar.結帳金額()}元)";
                計算單品總價();
                計算杯數();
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
                foreach (ArrayList 品項 in GlobalVar.list訂單集合)
                {
                    品項.Clear();
                }
                GlobalVar.list訂單集合.Clear();
                清除選擇內容();
                listbox重整();
                btn結帳.Text = $"結帳(共{GlobalVar.結帳金額()}元)";
                計算單品總價();
                計算杯數();
            }
            else
            {
                MessageBox.Show("無品項可移除");
            }
        }

        private void btn其他功能_Click(object sender, EventArgs e)
        {
            set myset = new set();
            myset.ShowDialog();
        }

        private void btn結帳_Click(object sender, EventArgs e)
        {
            if (GlobalVar.list訂單集合.Count > 0)
            {
                checkout mycheckout = new checkout();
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
            單品品項 = GlobalVar.list商品名稱[(int)btn.Tag];
            單價 = GlobalVar.list商品價格[(int)btn.Tag];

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
            if (combo加料.SelectedIndex >= 0 && combo加料.SelectedIndex < GlobalVar.list加料.Count)
            {
                加料 = GlobalVar.list加料[combo加料.SelectedIndex];
            }
        }

        private void combo加味_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (combo加味.SelectedIndex >= 0 && 單價 > 0)
            {
                計算單品總價();
            }
            if (combo加味.SelectedIndex >= 0 && combo加味.SelectedIndex < GlobalVar.list加味.Count)
            {
                加味 = GlobalVar.list加味[combo加味.SelectedIndex];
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
            if (chk手提袋.Checked == true)
            {
                GlobalVar.is袋子 = true;
            }
            else
            {
                GlobalVar.is袋子 = false;
            }
            btn結帳.Text = $"結帳(共{GlobalVar.結帳金額()}元)";   

        }

        private void pos_Activated(object sender, EventArgs e)
        {
            chk手提袋.Checked = GlobalVar.is袋子; //與結帳畫面同步
            listbox重整();
            清除選擇內容();
            btn結帳.Text = $"結帳(共{GlobalVar.結帳金額()}元)";
            計算單品總價();
            計算杯數();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (GlobalVar.連線更新資料() == false || GlobalVar.list加料.Count == 0 || GlobalVar.list加味.Count == 0)
            {
                MessageBox.Show("更新失敗, 請確認資料庫連線");
                return;
            }
            品項更新();
            清除選擇內容();
            MessageBox.Show("更新完成");
        }
    }
}
