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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;


namespace WindowsFormsApp1
{

    public partial class checkout : Form
    {
        int Cup = 0;
        int LC = 0;
        int SC = 0;
        int checkprice = 0;
        int count品項 = 0;
        bool isBag = false;
        int newId = 0;
        DateTime datetimecheck = DateTime.Now;

        List<string> str品項 = new List<string>();
        List<bool> is環保杯 = new List<bool>();
        List<bool> is大小杯 = new List<bool>();
        List<int> int價格 = new List<int>();
        List<int> int杯數 = new List<int>();
        List<int> int總價 = new List<int>();
        List<string> str甜度 = new List<string>();
        List<string> str冰塊 = new List<string>();
        List<string> strAdd_1 = new List<string>();
        List<string> strAdd_2 = new List<string>();


        public checkout()
        {
            InitializeComponent();
            UITheme.Apply(this);
            FormClosed += checkout_FormClosed;
        }

        private void checkout_FormClosed(object sender, FormClosedEventArgs e)
        {
            //已結帳(含直接按 X 關閉)時清空訂單, 避免同一筆訂單被重複結帳
            if (newId > 0)
            {
                GlobalVar.list訂單集合.Clear();
                GlobalVar.is袋子 = false;
            }
        }

        private void checkout_Load(object sender, EventArgs e)
        {
            foreach (ArrayList item in GlobalVar.list訂單集合)
            {
                string 品項名稱 = (string)item[0];
                string 環保杯 = "";
                if ((bool)item[1] == true) { 環保杯 = "(環)"; };
                string 大小杯 = ""; 
                if ((bool)item[2] == false) { 大小杯 = "小";}
                else if ((bool)item[2] == true) { 大小杯 = "大";}
                int 杯數 = (int)item[4];
                int 單品總價 = (int)item[5];
                string 甜度 = (string)item[6];
                string 冰塊 = (string)item[7];
                string 加料 = (string)item[8];
                string 加味 = (string)item[9];
                
                string strItem = $"{品項名稱}({大小杯})×{杯數}{環保杯} {甜度} {冰塊} {加料} {加味}{單品總價}元";
                listBox訂單.Items.Add(strItem);
            }
            txt總額.Text = GlobalVar.結帳金額().ToString();
            計算杯數();
            chk手提袋.Checked = GlobalVar.is袋子;
        }

        void 計算杯數() 
        {
            Cup = 0;
            LC = 0;
            SC = 0;
            foreach (ArrayList item in GlobalVar.list訂單集合)
            {
                Cup += (int)item[4];
                if ((bool)item[2] == false) { SC += (int)item[4]; }
                else if ((bool)item[2] == true) {LC += (int)item[4]; }
            }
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
                int delIdx = listBox訂單.SelectedIndex;
                listBox訂單.Items.RemoveAt(delIdx);
                GlobalVar.list訂單集合.RemoveAt(delIdx);
                txt總額.Text = GlobalVar.結帳金額().ToString();
                計算杯數();
            }
            else
            {
                MessageBox.Show("請選擇移除品項");
            }
        }

        private void btnDelAll_Click(object sender, EventArgs e)
        {
            if (listBox訂單.Items.Count > 0)
            {
                foreach (ArrayList item in GlobalVar.list訂單集合)
                {
                    item.Clear();
                }
                GlobalVar.list訂單集合.Clear();
                listBox訂單.Items.Clear();
                txt總額.Text = GlobalVar.結帳金額().ToString();
                計算杯數();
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

                foreach (ArrayList item in GlobalVar.list訂單集合)
                {
                    string 品項名稱 = (string)item[0];
                    string 環保杯 = "";
                    if ((bool)item[1] == true) { 環保杯 = "(環)"; }
                    ;
                    string 大小杯 = "";
                    if ((bool)item[2] == false) { 大小杯 = "小"; }
                    else if ((bool)item[2] == true) { 大小杯 = "大"; }
                    int 杯數 = (int)item[4];
                    int 單品總價 = (int)item[5];
                    string 甜度 = (string)item[6];
                    string 冰塊 = (string)item[7];
                    string 加料 = (string)item[8];
                    string 加味 = (string)item[9];

                    string strItem = $"{品項名稱}({大小杯})×{杯數}杯{環保杯} {甜度} {冰塊} {加料} {加味}{單品總價}元";
                    list訂單內容.Add(strItem);

                }
                list訂單內容.Add($"共{Cup}杯{LC}大{SC}小");
                if (isBag == true) //使用結帳時儲存的資料
                {
                    list訂單內容.Add("(塑膠袋 2 元)");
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
            if (GlobalVar.list訂單集合.Count > 0)
            {
                DialogResult result = MessageBox.Show("結帳後需到訂單管理才可修改訂單，確定送出?", "訂單確認",MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    計算杯數();
                    checkprice = GlobalVar.結帳金額();
                    datetimecheck = DateTime.Now;
                    isBag = GlobalVar.is袋子;

                    //每次結帳前清空, 避免失敗重試時重複加入
                    str品項.Clear(); is環保杯.Clear(); is大小杯.Clear(); int價格.Clear(); int杯數.Clear();
                    int總價.Clear(); str甜度.Clear(); str冰塊.Clear(); strAdd_1.Clear(); strAdd_2.Clear();
                    count品項 = 0;

                    foreach (ArrayList item in GlobalVar.list訂單集合)
                    {
                        str品項.Add((string)item[0]);
                        is環保杯.Add((bool)item[1]);
                        is大小杯.Add((bool)item[2]);
                        int價格.Add((int)item[3]);
                        int杯數.Add((int)item[4]);
                        int總價.Add((int)item[5]);
                        str甜度.Add((string)item[6]);
                        str冰塊.Add((string)item[7]);
                        strAdd_1.Add((string)item[8]);
                        strAdd_2.Add((string)item[9]);
                        count品項 += 1;
                    }

                    try
                    {
                        int 新訂單編號 = 0;
                        using (SqlConnection con = new SqlConnection(GlobalVar.strDBConnectionString))
                        {
                            con.Open();
                            //訂單與明細在同一個交易中寫入, 任一失敗全部復原
                            using (SqlTransaction tran = con.BeginTransaction())
                            {
                                try
                                {
                                    string strSQL1 = "insert into Orders values(@NewNumcup, @NewLargeC, @SmallC, @NewPrice, @NewPbag, @NewDayTime);"
                                                     + " SELECT CAST(SCOPE_IDENTITY() AS INT) AS 'newid'; ";
                                    using (SqlCommand cmd = new SqlCommand(strSQL1, con, tran))
                                    {
                                        cmd.Parameters.AddWithValue("@NewNumcup", Cup);
                                        cmd.Parameters.AddWithValue("@NewLargeC", LC);
                                        cmd.Parameters.AddWithValue("@SmallC", SC);
                                        cmd.Parameters.AddWithValue("@NewPrice", checkprice);
                                        cmd.Parameters.AddWithValue("@NewPbag", isBag);
                                        cmd.Parameters.AddWithValue("@NewDayTime", datetimecheck);
                                        新訂單編號 = (int)cmd.ExecuteScalar();
                                    }

                                    string strSQLInsert2 = "insert into OrderDetail values(@Newteaname, @IsEcocup, @Iscupsize, @NewPrice , @NewCup, @NewPricefull, @NewSuger , @NewIce, @NewAdd_1, @NewAdd_2, @NewOrderId) ;";
                                    for (int i = 0; i < count品項; i += 1)
                                    {
                                        using (SqlCommand cmd3 = new SqlCommand(strSQLInsert2, con, tran))
                                        {
                                            cmd3.Parameters.AddWithValue("@Newteaname", str品項[i]);
                                            cmd3.Parameters.AddWithValue("@IsEcocup", is環保杯[i]);
                                            cmd3.Parameters.AddWithValue("@Iscupsize", is大小杯[i]);
                                            cmd3.Parameters.AddWithValue("@NewPrice", int價格[i]);
                                            cmd3.Parameters.AddWithValue("@NewCup", int杯數[i]);
                                            cmd3.Parameters.AddWithValue("@NewPricefull", int總價[i]);
                                            cmd3.Parameters.AddWithValue("@NewSuger", str甜度[i]);
                                            cmd3.Parameters.AddWithValue("@NewIce", str冰塊[i]);
                                            cmd3.Parameters.AddWithValue("@NewAdd_1", strAdd_1[i]);
                                            cmd3.Parameters.AddWithValue("@NewAdd_2", strAdd_2[i]);
                                            cmd3.Parameters.AddWithValue("@NewOrderId", 新訂單編號);
                                            cmd3.ExecuteNonQuery();
                                        }
                                    }
                                    tran.Commit();
                                }
                                catch
                                {
                                    tran.Rollback();
                                    throw;
                                }
                            }
                        }
                        newId = 新訂單編號; //全部成功才設定訂單編號
                        btn返回.Enabled = false;
                        btnDelOne.Enabled = false;
                        btnDelAll.Enabled = false;
                        chk手提袋.Enabled = false; //已結帳, 不可再修改袋子
                        btn結帳.Enabled = false;
                        MessageBox.Show($"完成結帳,訂單編號為{newId}");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"結帳失敗, 訂單未儲存, 可再試一次。原因:{ex.Message}");
                    }
                }
            }
            else
            {
                MessageBox.Show("至少加入一個品項");
            }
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
            txt總額.Text = GlobalVar.結帳金額().ToString();
            計算杯數();
        }

        private void btn新增下一筆_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show($"將會清空目前選單, 請確認是否已結帳輸出訂單", "新增確認", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                foreach (ArrayList item in GlobalVar.list訂單集合)
                {
                    item.Clear();
                }
                GlobalVar.list訂單集合.Clear();
                GlobalVar.is袋子 = false; //下一筆訂單預設不要袋子
                listBox訂單.Items.Clear();
                txt總額.Text = GlobalVar.結帳金額().ToString();
                Close();
            }
        }
    }
}
