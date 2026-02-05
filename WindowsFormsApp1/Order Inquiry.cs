using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using static System.Net.Mime.MediaTypeNames;

namespace WindowsFormsApp1
{
    public partial class Order_Inquiry : Form
    {
        SqlConnectionStringBuilder scsb = new SqlConnectionStringBuilder();
        List<Button> list品項按鈕集合1 = new List<Button>();
        List<Button> list品項按鈕集合2 = new List<Button>();
        List<Button> list品項按鈕集合3 = new List<Button>();
        List<string> list甜度 = new List<string>();
        List<string> list冰塊 = new List<string>();
        int 查詢id = 0;
        int 杯數 = 0;
        int 單價 = 0;
        int 單品總價 = 0;
        string 單品品項 = "";
        string 甜度 = "";
        string 冰塊 = "";
        string 加料 = "";
        string 加味 = "";
        bool is大小杯 = true; //true:大杯 false:小杯
        bool is環保杯 = false;
        int Cup = 0;
        int LC = 0;
        int SC = 0;

        public Order_Inquiry()
        {
            InitializeComponent();
        }

        private void Order_Inquiry_Load(object sender, EventArgs e)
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
            品項更新();
            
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
            radio大杯.Checked = true;
            foreach (ArrayList item in GlobalVar.list查詢訂單集合)
            {
                item.Clear();
            }
            GlobalVar.list查詢訂單集合.Clear();
        }

        void 品項更新()
        {
            int f = 0; int s = 0; int t = 0;
            for (int i = 0; i < GlobalVar.btnlistId.Count; i += 1)
            {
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
            if (is大小杯 == true)
            {
                if (is環保杯 == true)
                {
                    單品總價 = (單價 + GlobalVar.list加料價格[combo加料.SelectedIndex] + GlobalVar.list加味價格[combo加味.SelectedIndex] - 10) * 杯數;
                }
                else
                {
                    單品總價 = (單價 + GlobalVar.list加料價格[combo加料.SelectedIndex] + GlobalVar.list加味價格[combo加味.SelectedIndex]) * 杯數;
                }
            }
            else
            {
                if (is環保杯 == true)
                {
                    單品總價 = (單價 + GlobalVar.list加料價格[combo加料.SelectedIndex] + GlobalVar.list加味價格[combo加味.SelectedIndex] - 15) * 杯數;
                }
                else
                {
                    單品總價 = (單價 + GlobalVar.list加料價格[combo加料.SelectedIndex] + GlobalVar.list加味價格[combo加味.SelectedIndex] - 5) * 杯數;
                }
            }
            txt單品總價.Text = $"{單品總價}";
        }

        void 計算杯數()
        {
            Cup = 0;
            LC = 0;
            SC = 0;
            foreach (ArrayList item in GlobalVar.list查詢訂單集合)
            {
                Cup += (int)item[5];
                if ((bool)item[3] == false) { SC += (int)item[5]; }
                else if ((bool)item[3] == true) { LC += (int)item[5]; }
            }
            lbl杯子.Text = $"共{Cup}杯({LC}大{SC}小)";
        }

        void 查詢訂單()
        {
            if (txt訂單編號.Text != "")
            {
                foreach (ArrayList item in GlobalVar.list查詢訂單集合)
                {
                    item.Clear();
                }
                GlobalVar.list查詢訂單集合.Clear();
                if (Int32.TryParse(txt訂單編號.Text, out 查詢id))
                {
                    myteashopDataContext myteashop = new myteashopDataContext(GlobalVar.strDBConnectionString);
                    var result = myteashop.OrderDetail.Where(s => s.OrderID == 查詢id);
                    if (result.Any())
                    {
                        foreach (var item in result)
                        {
                            ArrayList 訂購單品資料 = new ArrayList();
                            訂購單品資料.Add(item.id);
                            訂購單品資料.Add(item.teaname);
                            訂購單品資料.Add(item.ecocup);
                            訂購單品資料.Add(item.cupsize);
                            訂購單品資料.Add(item.price);
                            訂購單品資料.Add(item.cup);
                            訂購單品資料.Add(item.pricefull);
                            訂購單品資料.Add(item.sugar);
                            訂購單品資料.Add(item.ice);
                            訂購單品資料.Add(item.add_1);
                            訂購單品資料.Add(item.add_2);
                            訂購單品資料.Add(item.OrderID);

                            GlobalVar.list查詢訂單集合.Add(訂購單品資料);
                        }

                        var result2 = myteashop.Orders.Where(s => s.OrderID == 查詢id);
                        foreach (var item in result2)
                        {
                            GlobalVar.is查詢袋子 = item.Pbag;
                            GlobalVar.查詢訂單日期 = item.DayTime;
                            dtp日期.Value = GlobalVar.查詢訂單日期;
                        }
                    }
                    else
                    {
                        MessageBox.Show("查無訂單");
                    }
                }
                else
                {
                    MessageBox.Show("訂單編號為數字");
                }
            }
            else
            {
                MessageBox.Show("請輸入訂單編號");
            }
        }

        int 計算總額()
        {
            int p = 0;
            if (GlobalVar.list查詢訂單集合.Count > 0)
            {
                foreach (ArrayList item in GlobalVar.list查詢訂單集合)
                {
                    p += (int)item[6];
                }
            }
            if (GlobalVar.is查詢袋子 == true)
            { 
                p += 2; 
            }
            return p;
        }

        void listbox重整()
        {
            listBox訂單.Items.Clear();
            foreach (ArrayList item in GlobalVar.list查詢訂單集合)
            {
                string 品項名稱 = (string)item[1];
                string 環保杯 = "";
                if ((bool)item[2] == true) 
                {
                    環保杯 = "(環)";
                }
                string 大小杯 = "";
                if ((bool)item[3] == false)
                {
                    大小杯 = "小";
                }
                else if ((bool)item[3] == true) 
                {
                    大小杯 = "大"; 
                }
                int 杯數 = (int)item[5];
                int 單品總價 = (int)item[6];
                string 甜度 = (string)item[7];
                string 冰塊 = (string)item[8];
                string 加料 = (string)item[9];
                string 加味 = (string)item[10];
                string strItem = $"{品項名稱}({大小杯})×{杯數}{環保杯} {甜度} {冰塊} {加料} {加味}{單品總價}元";
                listBox訂單.Items.Add(strItem);
            }
            if (GlobalVar.is查詢袋子 == true)
            {
                lbl總價.Text = $"共{計算總額()}元(袋)";
            }
            else
            {
                lbl總價.Text = $"共{計算總額()}元";
            }
        }

        private void btn刪除這筆_Click(object sender, EventArgs e)
        {
            if (查詢id == 0)
            {
                MessageBox.Show("請先查詢訂單");
                return;
            }
            if (listBox訂單.SelectedIndex >= 0)
            {
                DialogResult result = MessageBox.Show("確定要刪除這筆嗎？", "刪除確認",MessageBoxButtons.YesNo,MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    try
                    { 
                        int idx = listBox訂單.SelectedIndex;
                        int id = (int)GlobalVar.list查詢訂單集合[idx][0];
                        int OrsderID = 查詢id;

                        myteashopDataContext myteashop = new myteashopDataContext(GlobalVar.strDBConnectionString);
                        var deleteItem = myteashop.OrderDetail.Where(s => s.id == id).FirstOrDefault();
                        var updateOrder = myteashop.Orders.Where(s => s.OrderID == OrsderID).FirstOrDefault();

                        if (deleteItem != null)
                        {
                            myteashop.OrderDetail.DeleteOnSubmit(deleteItem);
                            myteashop.SubmitChanges();
                            查詢訂單();
                            listbox重整();
                            計算杯數();
                            updateOrder.NumCup = Cup;
                            updateOrder.LargeC = LC;
                            updateOrder.SmallC = SC;
                            updateOrder.Price = 計算總額();
                            myteashop.SubmitChanges();
                            MessageBox.Show("項目刪除成功");
                        }
                        else
                        {
                            MessageBox.Show("無要刪除的訂單");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"刪除失敗,原因:{ex.Message}");
                    }
                }
            }
            else
            {
                MessageBox.Show("請選擇要刪除的品項");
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
            if (result == DialogResult.Yes)
            {
                try
                {
                    int OrsderID = 查詢id;
                    myteashopDataContext myteashop = new myteashopDataContext(GlobalVar.strDBConnectionString);
                    var deleteOrders = myteashop.Orders.Where(s => s.OrderID == OrsderID).FirstOrDefault();
                    var deleteOD = myteashop.OrderDetail.Where(s => s.OrderID == OrsderID);

                    if (deleteOrders != null && deleteOD != null)
                    {
                        myteashop.Orders.DeleteOnSubmit(deleteOrders);
                        myteashop.OrderDetail.DeleteAllOnSubmit(deleteOD);
                        myteashop.SubmitChanges();
                        MessageBox.Show("訂單刪除成功");
                        foreach (ArrayList item in GlobalVar.list查詢訂單集合)
                        {
                            item.Clear();
                        }
                        GlobalVar.list查詢訂單集合.Clear();
                        listbox重整();
                        計算杯數();
                    }
                    else
                    {
                        MessageBox.Show("查無刪除的訂單");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("刪除失敗" + ex.Message);
                }
            }
        }

        private void btn查詢_Click(object sender, EventArgs e)
        {
            try
            {
                查詢訂單();
                listbox重整();
                計算杯數();
            }
            catch (Exception ex)
            {
                MessageBox.Show("查詢失敗" + ex.Message);
            }
        }

        private void dButton_Click(object sender, EventArgs e)
        { //共用事件
            Button btn = (Button)sender;
            list品項按鈕集合1.ForEach(b => b.UseVisualStyleBackColor = true);
            list品項按鈕集合2.ForEach(b => b.UseVisualStyleBackColor = true);
            list品項按鈕集合3.ForEach(b => b.UseVisualStyleBackColor = true);
            btn.BackColor = Color.Yellow;
            單品品項 = GlobalVar.list商品名稱[(int)btn.Tag];
            單價 = GlobalVar.list商品價格[(int)btn.Tag];
            計算單品總價();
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

        private void txt杯數_TextChanged(object sender, EventArgs e)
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
            if (combo加料.SelectedIndex >= 0 && 單價 > 0)
            {
                計算單品總價();
            }
            加料 = GlobalVar.list加料[combo加料.SelectedIndex];
        }

        private void combo加味_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (combo加味.SelectedIndex >= 0 && 單價 > 0)
            {
                計算單品總價();
            }
            加味 = GlobalVar.list加味[combo加味.SelectedIndex];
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
        void 清除選擇內容()
        {
            list品項按鈕集合1.ForEach(b => b.UseVisualStyleBackColor = true);
            list品項按鈕集合2.ForEach(b => b.UseVisualStyleBackColor = true);
            list品項按鈕集合3.ForEach(b => b.UseVisualStyleBackColor = true);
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
        }
        private void btn返回選單_Click(object sender, EventArgs e)
        {
            foreach (ArrayList item in GlobalVar.list查詢訂單集合)
            {
                item.Clear();
            }
            GlobalVar.list查詢訂單集合.Clear();
            Close();
        }

        private void btn輸出_Click(object sender, EventArgs e)
        {
            if (查詢id == 0)
            {
                MessageBox.Show("請先查詢訂單");
                return;
            }
            查詢訂單();
            listbox重整();
            計算杯數();
            if (GlobalVar.list查詢訂單集合.Count > 0)
            {
                string str預設檔案輸出路徑 = @"C:\Users\iSpan\Desktop\Yen\專題\訂單";
                string str檔名 = $"{GlobalVar.查詢訂單日期.ToString("yyMMddHHmmss")}_{查詢id.ToString()}{"訂購單.txt"}";
                string str完整路徑檔名 = str預設檔案輸出路徑 + @"\" + str檔名;
                Console.WriteLine(str完整路徑檔名);

                SaveFileDialog sfd = new SaveFileDialog();
                sfd.InitialDirectory = str預設檔案輸出路徑;
                sfd.FileName = str檔名;
                sfd.Filter = "文字檔 Text File|*.txt";
                DialogResult R = sfd.ShowDialog();

                if (R == DialogResult.OK)
                { //確認存檔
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
                list訂單內容.Add($"訂購時間 {GlobalVar.查詢訂單日期}");
                list訂單內容.Add($"訂單編號 {查詢id}");
                list訂單內容.Add($"============= << 訂單品項 >> =============");
                foreach (ArrayList item in GlobalVar.list查詢訂單集合)
                {
                    string 品項名稱 = (string)item[1];
                    string 環保杯 = "";
                    if ((bool)item[2] == true) { 環保杯 = "(環)"; }
                    ;
                    string 大小杯 = "";
                    if ((bool)item[3] == false) { 大小杯 = "小"; }
                    else if ((bool)item[3] == true) { 大小杯 = "大"; }
                    int 杯數 = (int)item[5];
                    int 單品總價 = (int)item[6];
                    string 甜度 = (string)item[7];
                    string 冰塊 = (string)item[8];
                    string 加料 = (string)item[9];
                    string 加味 = (string)item[10];

                    string strItem = $"{品項名稱}({大小杯})×{杯數}杯{環保杯} {甜度} {冰塊} {加料} {加味}{單品總價}元";
                    list訂單內容.Add(strItem);
                }
                Console.WriteLine($"共{Cup}杯{LC}大{SC}小");
                if (GlobalVar.is查詢袋子 == true)
                {
                    list訂單內容.Add("(塑膠袋 2 元)");
                }
                list訂單內容.Add($"======================================");
                list訂單內容.Add($"總共{計算總額()}元");
                list訂單內容.Add($"======================================");
                list訂單內容.Add($"============= << 謝謝光臨 >> ==============");

                File.WriteAllLines(str完整路徑檔名, list訂單內容, Encoding.UTF8);
                MessageBox.Show("訂單輸出成功");
            }
            else
            {
                MessageBox.Show("查無要輸出的訂單");
            }
        }

        private void btn加入_Click(object sender, EventArgs e)
        {
            if (查詢id == 0)
            {
                MessageBox.Show("請先查詢訂單");
                return;
            }
            if (單品品項 != "")
            {
                DialogResult result = MessageBox.Show("確認要新增品項到這個訂單?", "加入訂單確認", MessageBoxButtons.YesNo);
                if (result == DialogResult.No)
                {
                    return;
                }
                try
                {
                    SqlConnection con = new SqlConnection(GlobalVar.strDBConnectionString);
                    con.Open();
                    string strSQLInsert = "insert into OrderDetail values(@Newteaname, @IsEcocup, @Iscupsize, @NewPrice , @NewCup, @NewPricefull, @NewSuger , @NewIce, @NewAdd_1, @NewAdd_2, @NewOrderId) ;";
                    SqlCommand cmd = new SqlCommand(strSQLInsert, con);

                    cmd.Parameters.AddWithValue("@Newteaname", (string)單品品項);
                    cmd.Parameters.AddWithValue("@IsEcocup", (bool)is環保杯);
                    cmd.Parameters.AddWithValue("@Iscupsize", (bool)is大小杯);
                    cmd.Parameters.AddWithValue("@NewPrice", (int)單價);
                    cmd.Parameters.AddWithValue("@NewCup", (int)杯數);
                    cmd.Parameters.AddWithValue("@NewPricefull", (int)單品總價);
                    cmd.Parameters.AddWithValue("@NewSuger", (string)甜度);
                    cmd.Parameters.AddWithValue("@NewIce", (string)冰塊);
                    cmd.Parameters.AddWithValue("@NewAdd_1", (string)加料);
                    cmd.Parameters.AddWithValue("@NewAdd_2", (string)加味);
                    cmd.Parameters.AddWithValue("@NewOrderId", (int)查詢id);
                    int rows = cmd.ExecuteNonQuery();
                    Console.WriteLine($"新增了{rows}筆資料");
                    con.Close();

                    myteashopDataContext myteashop = new myteashopDataContext(GlobalVar.strDBConnectionString);
                    查詢訂單();
                    listbox重整();
                    計算杯數();
                    var updateOrder = myteashop.Orders.Where(s => s.OrderID == 查詢id).FirstOrDefault();
                    updateOrder.NumCup = Cup;
                    updateOrder.LargeC = LC;
                    updateOrder.SmallC = SC;
                    updateOrder.Price = 計算總額();
                    updateOrder.Pbag = GlobalVar.is查詢袋子;
                    myteashop.SubmitChanges();
                    MessageBox.Show("新增成功");

                }
                catch (Exception ex)
                {
                    MessageBox.Show("新增失敗" + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("請點選品項");
            }
        }
    }
}
