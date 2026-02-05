using System;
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
    public partial class Form1 : Form
    {
        SqlConnectionStringBuilder scsb = new SqlConnectionStringBuilder();
        List<int> listId = new List<int>();
        List<string> list商品名稱 = new List<string>();
        List<int> list商品價格 = new List<int>();
        List<Button> list品項按鈕集合1 = new List<Button>();
        List<Button> list品項按鈕集合2 = new List<Button>();
        List<Button> list品項按鈕集合3 = new List<Button>();
        List<string> list甜度 = new List<string>();
        List<string> list冰塊 = new List<string>();
        List<string> list加料 = new List<string>();
        List<int> list加料價格 = new List<int>();
        List<string> list加味 = new List<string>();
        List<int> list加味價格 = new List<int>();
        string str訂單 = "";
        int 杯數 = 0;
        int 單價 = 0;
        int 單品總價 = 0;
        string 單品品項 = "";
        string 甜度 = "";
        string 冰塊 = "";
        string 加料 = "";
        string 加味 = "";
        bool 大小杯 = true; //true:大杯 false:小杯
        bool 袋子 = false; //true:要袋子 false:不要袋子
        bool 環保杯 = false; //true:環保杯 false:一般杯
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            list品項按鈕集合1.Add(btn101); list品項按鈕集合1.Add(btn102); list品項按鈕集合1.Add(btn103); list品項按鈕集合1.Add(btn104);
            list品項按鈕集合1.Add(btn105); list品項按鈕集合1.Add(btn106); list品項按鈕集合1.Add(btn107); list品項按鈕集合1.Add(btn108);
            list品項按鈕集合2.Add(btn201); list品項按鈕集合2.Add(btn202); list品項按鈕集合2.Add(btn203); list品項按鈕集合2.Add(btn204);
            list品項按鈕集合2.Add(btn205); list品項按鈕集合2.Add(btn206); list品項按鈕集合2.Add(btn207); list品項按鈕集合2.Add(btn208);
            list品項按鈕集合3.Add(btn301); list品項按鈕集合3.Add(btn302); list品項按鈕集合3.Add(btn303); list品項按鈕集合3.Add(btn304);
            list品項按鈕集合3.Add(btn305); list品項按鈕集合3.Add(btn306); list品項按鈕集合3.Add(btn307); list品項按鈕集合3.Add(btn308);

            scsb.DataSource = @".";
            scsb.InitialCatalog = "mydb";
            scsb.IntegratedSecurity = true;
            
            GlobalVar.strDBConnectionString = scsb.ConnectionString.ToString();
            
            try
            {

                SqlConnection con = new SqlConnection(GlobalVar.strDBConnectionString);
                con.Open();
                string strSQL = "SELECT * FROM Products";
                SqlCommand cmd = new SqlCommand(strSQL, con);
                SqlDataReader reader = cmd.ExecuteReader();
                int count = 0;
                while (reader.Read() == true)
                {
                    listId.Add((int)reader["id"]);
                    list商品名稱.Add((string)reader["pname"]);
                    list商品價格.Add((int)reader["price"]);
                    count += 1;
                }
                Console.WriteLine($"共有{count}筆");
                reader.Close();
                con.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            
            品項按鈕();

            //甜度
            list甜度.Add("正常糖");
            list甜度.Add("半糖");
            list甜度.Add("微糖");
            list甜度.Add("無糖");
            //冰塊
            list冰塊.Add("正常冰");
            list冰塊.Add("少冰");
            list冰塊.Add("微冰");
            list冰塊.Add("去冰");
            //加料
            list加料.Add("");
            list加料.Add("珍珠");
            list加料.Add("波霸");
            list加料.Add("椰果");
            list加料.Add("珍波椰");
            list加料.Add("燕麥");
            //
            list加料價格.Add(0);
            list加料價格.Add(10);
            list加料價格.Add(10);
            list加料價格.Add(10);
            list加料價格.Add(15);
            list加料價格.Add(10);
            //加味
            list加味.Add("");
            list加味.Add("梅子");
            list加味.Add("8冰");
            list加味.Add("旺來");
            list加味.Add("柚子");
            list加味.Add("鮮柚");
            //
            list加味價格.Add(0);
            list加味價格.Add(20);
            list加味價格.Add(25);
            list加味價格.Add(20);
            list加味價格.Add(20);
            list加味價格.Add(30);


            for (int i = 0; i < list甜度.Count; i += 1)
            {
                combo甜度.Items.Add($"{list甜度[i]}");
            }
            for (int i = 0; i < list冰塊.Count; i += 1)
            {
                combo冰塊.Items.Add($"{list冰塊[i]}");
            }
            for (int i = 0; i < list加料.Count; i += 1)
            {
                combo加料.Items.Add($"{list加料[i]}");
            }
            for (int i = 0; i < list加味.Count; i += 1)
            {
                combo加味.Items.Add($"{list加味[i]}");
            }
            //預設
            combo冰塊.SelectedIndex = 1;
            冰塊 = list冰塊[1];
            combo甜度.SelectedIndex = 3;
            甜度 = list甜度[3];
            combo加料.SelectedIndex = 0;
            加料 = list加料[0];
            combo加味.SelectedIndex = 0;
            加味 = list加味[0];
            杯數 = 1;
            txt杯數.Text = $"{杯數}";
            chk環保杯.Checked = false;
            chk手提袋.Checked = false;
            radio大杯.Checked = true;
            btn結帳.Text = $"結帳(共00元))";
            計算單品總價();
        }

        void 品項按鈕() 
        {   
            int f = 0; int s = 0; int t = 0;
            for (int i = 0; i < listId.Count; i += 1)
            {
                
                if (listId[i] > 100 && listId[i] < 200)
                {
                    list品項按鈕集合1[f].Text = $"{list商品名稱[i]}\n{list商品價格[i]}元";
                    list品項按鈕集合1[f].Tag = i;
                    Console.WriteLine($"第1頁:{listId[i]} {list商品名稱[i]} {list商品價格[i]}");
                    list品項按鈕集合1[f].Click += dButton_Click;
                    f += 1;
                }
                else if (listId[i] > 200 && listId[i] < 300)
                {
                    list品項按鈕集合2[s].Text = $"{list商品名稱[i]}\n{list商品價格[i]}元";
                    list品項按鈕集合2[s].Tag = i;
                    Console.WriteLine($"第2頁:{listId[i]} {list商品名稱[i]} {list商品價格[i]}");
                    list品項按鈕集合2[s].Click += dButton_Click;
                    s += 1;

                }
                else if (listId[i] > 300 && listId[i] < 400)
                {
                    list品項按鈕集合3[t].Text = $"{list商品名稱[i]}\n{list商品價格[i]}元";
                    list品項按鈕集合3[t].Tag = i;
                    Console.WriteLine($"第3頁:{listId[i]} {list商品名稱[i]} {list商品價格[i]}");
                    list品項按鈕集合3[t].Click += dButton_Click;
                    t += 1;
                }
            }
        }

        void 計算單品總價()
        {
            if (單價 == 0)
            {
                txt單品總價.Text = $"0";
                return;
            }
            if (radio大杯.Checked == true)
            {
                if (chk環保杯.Checked == true)
                {
                    單品總價 = (單價 + list加料價格[combo加料.SelectedIndex] + list加味價格[combo加味.SelectedIndex]-10) * 杯數;
                }
                else
                {
                    單品總價 = (單價 + list加料價格[combo加料.SelectedIndex] + list加味價格[combo加味.SelectedIndex]) * 杯數;
                }
                
            }
            else
            {
                if (chk環保杯.Checked == true)
                {
                    單品總價 = (單價 + list加料價格[combo加料.SelectedIndex] + list加味價格[combo加味.SelectedIndex] - 15) * 杯數;
                }
                else
                {
                    單品總價 = (單價 + list加料價格[combo加料.SelectedIndex] + list加味價格[combo加味.SelectedIndex] - 5) * 杯數;
                }
                    
            }
            txt單品總價.Text = $"{單品總價}";
        }


        private void bt加入訂單_Click(object sender, EventArgs e)
        {

        }

        private void btn刪除這筆_Click(object sender, EventArgs e)
        {

        }

        private void btn刪除全部_Click(object sender, EventArgs e)
        {

        }

        private void btn其他功能_Click(object sender, EventArgs e)
        {

        }

        private void btn結帳_Click(object sender, EventArgs e)
        {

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
            list品項按鈕集合1.ForEach(b => b.BackColor = Color.White);
            list品項按鈕集合2.ForEach(b => b.BackColor = Color.White);
            list品項按鈕集合3.ForEach(b => b.BackColor = Color.White);
            btn.BackColor = Color.Yellow;
            單品品項 = list商品名稱[(int)btn.Tag];
            單價 = list商品價格[(int)btn.Tag];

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
            
        }

        private void combo加味_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (combo加味.SelectedIndex >= 0 && 單價 > 0)
            {
                計算單品總價();
            }

        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            TabPage selectedPage = tabControl1.SelectedTab;
            if (selectedPage == tabPage奶 || selectedPage == tabPage無咖啡因)
            {
                list品項按鈕集合1.ForEach(b => b.BackColor = Color.White);
                list品項按鈕集合2.ForEach(b => b.BackColor = Color.White);
                list品項按鈕集合3.ForEach(b => b.BackColor = Color.White);
                combo加味.Visible = false;
                label13.Visible = false;
                單品品項 = "";
                單價 = 0;
                combo加料.SelectedIndex = 0;
                加料 = list加料[0];
                combo加味.SelectedIndex = 0;
                加味 = list加味[0];
                杯數 = 1;
                txt杯數.Text = $"{杯數}";
                chk環保杯.Checked = false;
                chk手提袋.Checked = false;
                radio大杯.Checked = true;
                計算單品總價();
            }
            else 
            {
                list品項按鈕集合1.ForEach(b => b.BackColor = Color.White);
                list品項按鈕集合2.ForEach(b => b.BackColor = Color.White);
                list品項按鈕集合3.ForEach(b => b.BackColor = Color.White);
                combo加味.Visible = true;
                label13.Visible = true;
                單品品項 = "";
                單價 = 0;
                combo加料.SelectedIndex = 0;
                加料 = list加料[0];
                combo加味.SelectedIndex = 0;
                加味 = list加味[0];
                杯數 = 1;
                txt杯數.Text = $"{杯數}";
                chk環保杯.Checked = false;
                chk手提袋.Checked = false;
                radio大杯.Checked = true;
                計算單品總價();
            }
        }

        private void chk環保杯_CheckedChanged(object sender, EventArgs e)
        {
            if (chk環保杯.Checked == true)
            {
                環保杯 = true;
            }
            else
            {
                環保杯 = false;
            }
            計算單品總價();
        }

        private void radio大杯_CheckedChanged(object sender, EventArgs e)
        {
            if (radio大杯.Checked == true)
            {
                大小杯 = true;
            }
            else
            {
                大小杯 = false;
            }
            計算單品總價();
        }

        private void radio小杯_CheckedChanged(object sender, EventArgs e)
        {
            if (radio小杯.Checked == true)
            {
                大小杯 = false;
            }
            else
            {
                大小杯 = true;
            }
            計算單品總價();
        }
    }
}
