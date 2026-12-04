using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class itemset : Form
    {
        List<int> TeaIdL = new List<int>();
        List<string> TNameL = new List<string>();
        List<int> TPriceL = new List<int>();
        List<bool> TForSaleL = new List<bool>();

        List<int> MTeaIdL = new List<int>();
        List<string> MTNameL = new List<string>();
        List<int> MTPriceL = new List<int>();
        List<bool> MTForSaleL = new List<bool>();

        List<int> CFIdL = new List<int>();
        List<string> CFNameL = new List<string>();
        List<int> CFPriceL = new List<int>();
        List<bool> CFForSaleL = new List<bool>();

        List<int> Add1IdL = new List<int>();
        List<string> Add1NameL = new List<string>();
        List<int> Add1PriceL = new List<int>();
        List<bool> Add1ForSaleL = new List<bool>();

        List<int> Add2IdL = new List<int>();
        List<string> Add2NameL = new List<string>();
        List<int> Add2PriceL = new List<int>();
        List<bool> Add2ForSaleL = new List<bool>();

        public itemset()
        {
            InitializeComponent();
            UITheme.Apply(this);
        }

        private void itemset_Load(object sender, EventArgs e)
        {
            資料更新();
            顯示combo();
        }

        void 資料更新() 
        {
            TeaIdL.Clear();TNameL.Clear();TPriceL.Clear();TForSaleL.Clear();
            MTeaIdL.Clear();MTNameL.Clear();MTPriceL.Clear();MTForSaleL.Clear();
            CFIdL.Clear();CFNameL.Clear(); CFPriceL.Clear(); CFForSaleL.Clear();
            Add1IdL.Clear();Add1NameL.Clear();Add1PriceL.Clear();Add1ForSaleL.Clear();
            Add2IdL.Clear();Add1NameL.Clear();Add2PriceL.Clear();Add2ForSaleL.Clear();
            try
            {
                SqlConnection con = new SqlConnection(GlobalVar.strDBConnectionString);
                con.Open();
                string strSQL1 = "SELECT * FROM teaitem ";
                SqlCommand cmd1 = new SqlCommand(strSQL1, con);
                SqlDataReader reader1 = cmd1.ExecuteReader();
                int count = 0;
                while (reader1.Read() == true)
                {
                    TeaIdL.Add((int)reader1["id"]);
                    TNameL.Add((string)reader1["pname"]);
                    TPriceL.Add((int)reader1["price"]);
                    TForSaleL.Add((bool)reader1["for_sale"]);
                    count += 1;
                }
                reader1.Close();

                string strSQL2 = "SELECT * FROM milkteaitem";
                SqlCommand cmd2 = new SqlCommand(strSQL2, con);
                SqlDataReader reader2 = cmd2.ExecuteReader();
                while (reader2.Read() == true)
                {
                    MTeaIdL.Add((int)reader2["id"]);
                    MTNameL.Add((string)reader2["pname"]);
                    MTPriceL.Add((int)reader2["price"]);
                    MTForSaleL.Add((bool)reader2["for_sale"]);
                    count += 1;
                }
                reader2.Close();

                string strSQL3 = "SELECT * FROM otherteaitem";
                SqlCommand cmd3 = new SqlCommand(strSQL3, con);
                SqlDataReader reader3 = cmd3.ExecuteReader();
                while (reader3.Read() == true)
                {
                    CFIdL.Add((int)reader3["id"]);
                    CFNameL.Add((string)reader3["pname"]);
                    CFPriceL.Add((int)reader3["price"]);
                    CFForSaleL.Add((bool)reader3["for_sale"]);
                    count += 1;
                }
                reader3.Close();

                string strSQL4 = "SELECT * FROM Add_item1";
                SqlCommand cmd4 = new SqlCommand(strSQL4, con);
                SqlDataReader reader4 = cmd4.ExecuteReader();
                while (reader4.Read() == true)
                {
                    Add1IdL.Add((int)reader4["id"]);
                    Add1NameL.Add((string)reader4["pname"]);
                    Add1PriceL.Add((int)reader4["price"]);
                    Add1ForSaleL.Add((bool)reader4["for_sale"]);
                    count += 1;
                }
                reader4.Close();

                string strSQL5 = "SELECT * FROM Add_item2";
                SqlCommand cmd5 = new SqlCommand(strSQL5, con);
                SqlDataReader reader5 = cmd5.ExecuteReader();
                while (reader5.Read() == true)
                {
                    Add2IdL.Add((int)reader5["id"]);
                    Add2NameL.Add((string)reader5["pname"]);
                    Add2PriceL.Add((int)reader5["price"]);
                    Add2ForSaleL.Add((bool)reader5["for_sale"]);
                    count += 1;
                }
                reader5.Close();

                con.Close();
                Console.WriteLine($"共有{count}筆");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
        void combo預設()
        {
            comboTea.SelectedIndex = -1;
            comboMTea.SelectedIndex = -1;
            comboCF.SelectedIndex = -1;
            comboAdd_1.SelectedIndex = -1;
            comboAdd_2.SelectedIndex = -1;
        }

        void 顯示combo()
        {
            comboTea.Items.Clear();
            comboMTea.Items.Clear();
            comboCF.Items.Clear();
            comboAdd_1.Items.Clear();
            comboAdd_2.Items.Clear();
            for (int i = 0; i < TeaIdL.Count; i++)
            {
                if (TForSaleL[i] == true)
                {
                    comboTea.Items.Add($"{TNameL[i]}");
                }
                if (TForSaleL[i] == false)
                {
                    comboTea.Items.Add($"{TNameL[i]}(停)");
                }
            }
            for (int i = 0; i < MTeaIdL.Count; i++)
            {
                if (MTForSaleL[i] == true)
                {
                    comboMTea.Items.Add($"{MTNameL[i]}");
                }
                if (MTForSaleL[i] == false)
                {
                    comboMTea.Items.Add($"{MTNameL[i]}(停)");
                }
            }

            for (int i = 0; i < CFIdL.Count; i++)
            {
                if (CFForSaleL[i] == true)
                {
                    comboCF.Items.Add($"{CFNameL[i]}");
                }
                if (CFForSaleL[i] == false)
                {
                    comboCF.Items.Add($"{CFNameL[i]}(停)");
                }
            }

            for (int i = 1; i < Add1IdL.Count; i++)
            {
                if (Add1ForSaleL[i] == true)
                {
                    comboAdd_1.Items.Add($"{Add1NameL[i]}");
                }
                if (Add1ForSaleL[i] == false)
                {
                    comboAdd_1.Items.Add($"{Add1NameL[i]}(停)");
                }
            }

            for (int i = 1; i < Add2IdL.Count; i++)
            {
                if (Add2ForSaleL[i] == true)
                {
                    comboAdd_2.Items.Add($"{Add2NameL[i]}");
                }
                if (Add2ForSaleL[i] == false)
                {
                    comboAdd_2.Items.Add($"{Add2NameL[i]}(停)");
                }
            }
        }

        private void btnNewT_Click(object sender, EventArgs e)
        {
            if (txtNewT.Text == "") 
            {
                MessageBox.Show("請輸入要新增的茶類品項");
            }
            if (txtPriceT.Text != "")
            {
                string strNewItem = "";
                int NewPrice = 0;
                if (Int32.TryParse(txtPriceT.Text, out NewPrice) == true)
                {
                    DialogResult result = MessageBox.Show("確定要新增品項到茶類嗎？", "新增確認", MessageBoxButtons.YesNo);
                    if (result == DialogResult.No)
                    {
                        return;
                    }
                    if (result == DialogResult.Yes)
                    {
                        try
                        {
                            strNewItem = txtNewT.Text;
                            SqlConnection con = new SqlConnection(GlobalVar.strDBConnectionString);
                            con.Open();
                            string strSQL = "insert into teaitem values(@NewItem, @NewPrice, 1) ;";
                            SqlCommand cmd = new SqlCommand(strSQL, con);

                            cmd.Parameters.AddWithValue("@NewItem", strNewItem);
                            cmd.Parameters.AddWithValue("@NewPrice", NewPrice);
                            int rows = cmd.ExecuteNonQuery();
                            Console.WriteLine($"新增了{rows}筆資料");
                            con.Close();
                            MessageBox.Show("新增茶類品項成功");
                            txtNewT.Text = "";
                            txtPriceT.Text = "";
                        }
                        catch (Exception ex) 
                        {
                            MessageBox.Show("新增失敗" + ex.Message);
                        }
                    }
                }
                else 
                {
                    MessageBox.Show("品項價格請輸入數字");
                }

            }
            else 
            {
                MessageBox.Show("請輸入品項價格");
            }
        }

        private void btn暫Tea_Click(object sender, EventArgs e)
        {
            if (comboTea.SelectedIndex >= 0)
            {
                DialogResult result = MessageBox.Show("確定要更改這個品項暫時停售狀態嗎？", "停售狀態確認", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes) 
                {
                    if (TForSaleL[comboTea.SelectedIndex] == true)
                    {
                        try
                        {
                            int id = TeaIdL[comboTea.SelectedIndex];
                            myteashopDataContext myteashop = new myteashopDataContext(GlobalVar.strDBConnectionString);
                            var updateOrder = myteashop.teaitem.Where(s => s.id == id).FirstOrDefault();
                            if (updateOrder != null)
                            {
                                updateOrder.for_sale = false;
                                myteashop.SubmitChanges();
                                MessageBox.Show("修改成功");
                            }
                            else
                            {
                                MessageBox.Show("查無此品項");
                            }
                            combo預設();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("更新失敗, " + ex.Message);
                        }
                    }
                    else
                    {
                        try
                        {
                            int id = TeaIdL[comboTea.SelectedIndex];
                            myteashopDataContext myteashop = new myteashopDataContext(GlobalVar.strDBConnectionString);
                            var updateOrder = myteashop.teaitem.Where(s => s.id == id).FirstOrDefault();
                            if (updateOrder != null)
                            {
                                updateOrder.for_sale = true;
                                myteashop.SubmitChanges();
                                MessageBox.Show("修改成功");
                            }
                            else
                            {
                                MessageBox.Show("查無此品項");
                            }
                            combo預設();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("更新失敗, " + ex.Message);
                        }
                    }
                }
            }
            else 
            {
                MessageBox.Show("請選擇要更改的品項");   
            }
        }

        private void btn下Tea_Click(object sender, EventArgs e)
        {
            if (comboTea.SelectedIndex >= 0) 
            {
                DialogResult result = MessageBox.Show("確定要下架這個品項嗎？", "下架確認", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    try
                    {
                        int id = TeaIdL[comboTea.SelectedIndex];
                        SqlConnection con = new SqlConnection(GlobalVar.strDBConnectionString);
                        con.Open();
                        string strSQL = "delete from teaitem where id = @NewId ;";
                        SqlCommand cmd = new SqlCommand(strSQL, con);
                        cmd.Parameters.AddWithValue("@NewId", id);
                        int rows = cmd.ExecuteNonQuery();
                        Console.WriteLine($"影響了{rows}筆資料");
                        con.Close();
                        MessageBox.Show("品項下架成功");
                        combo預設();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("下架失敗" + ex.Message);
                    }

                }
            }
            else
            {
                MessageBox.Show("請選擇要下架的品項");
            }
        }

        private void btnNewMT_Click(object sender, EventArgs e)
        {
            if (txtNewMT.Text == "")
            {
                MessageBox.Show("請輸入要新增的奶茶類品項");
            }

            if (txtPriceMT.Text != "")
            {
                string strNewItem = "";
                int NewPrice = 0;
                if (Int32.TryParse(txtPriceMT.Text, out NewPrice) == true)
                {
                    DialogResult result = MessageBox.Show("確定要新增品項到奶茶類嗎？", "新增確認", MessageBoxButtons.YesNo);
                    if (result == DialogResult.No)
                    {
                        return;
                    }
                    if (result == DialogResult.Yes)
                    {
                        try
                        {
                            strNewItem = txtNewMT.Text;
                            SqlConnection con = new SqlConnection(GlobalVar.strDBConnectionString);
                            con.Open();
                            string strSQL = "insert into milkteaitem values(@NewItem, @NewPrice, 1) ;";
                            SqlCommand cmd = new SqlCommand(strSQL, con);

                            cmd.Parameters.AddWithValue("@NewItem", strNewItem);
                            cmd.Parameters.AddWithValue("@NewPrice", NewPrice);
                            int rows = cmd.ExecuteNonQuery();
                            Console.WriteLine($"新增了{rows}筆資料");
                            con.Close();
                            MessageBox.Show("新增奶茶類品項成功");
                            txtNewMT.Text = "";
                            txtPriceMT.Text = "";
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("新增失敗" + ex.Message);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("品項價格請輸入數字");
                }

            }
            else
            {
                MessageBox.Show("請輸入品項價格");
            }
        }

        private void btn暫MK_Click(object sender, EventArgs e)
        {
            if (comboMTea.SelectedIndex >= 0)
            {
                DialogResult result = MessageBox.Show("確定要更改這個品項暫時停售狀態嗎？", "停售狀態確認", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    if (MTForSaleL[comboMTea.SelectedIndex] == true)
                    {
                        try
                        {
                            int id = MTeaIdL[comboMTea.SelectedIndex];
                            myteashopDataContext myteashop = new myteashopDataContext(GlobalVar.strDBConnectionString);
                            var updateOrder = myteashop.milkteaitem.Where(s => s.id == id).FirstOrDefault();
                            if (updateOrder != null)
                            {
                                updateOrder.for_sale = false;
                                myteashop.SubmitChanges();
                                MessageBox.Show("修改成功");
                            }
                            else
                            {
                                MessageBox.Show("查無此品項");
                            }
                            combo預設();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("更新失敗, " + ex.Message);
                        }
                    }
                    else
                    {
                        try
                        {
                            int id = MTeaIdL[comboMTea.SelectedIndex];
                            myteashopDataContext myteashop = new myteashopDataContext(GlobalVar.strDBConnectionString);
                            var updateOrder = myteashop.milkteaitem.Where(s => s.id == id).FirstOrDefault();
                            if (updateOrder != null)
                            {
                                updateOrder.for_sale = true;
                                myteashop.SubmitChanges();
                                MessageBox.Show("修改成功");
                            }
                            else
                            {
                                MessageBox.Show("查無此品項");
                            }
                            combo預設();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("更新失敗, " + ex.Message);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("請選擇要更改的品項");
            }
        }

        private void btn下MT_Click(object sender, EventArgs e)
        {
            if (comboMTea.SelectedIndex >= 0)
            {
                DialogResult result = MessageBox.Show("確定要下架這個品項嗎？", "下架確認", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    try
                    {
                        int id = MTeaIdL[comboMTea.SelectedIndex];
                        SqlConnection con = new SqlConnection(GlobalVar.strDBConnectionString);
                        con.Open();
                        string strSQL = "delete from milkteaitem where id = @NewId ;";
                        SqlCommand cmd = new SqlCommand(strSQL, con);
                        cmd.Parameters.AddWithValue("@NewId", id);
                        int rows = cmd.ExecuteNonQuery();
                        Console.WriteLine($"影響了{rows}筆資料");
                        con.Close();
                        MessageBox.Show("品項下架成功");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("下架失敗" + ex.Message);
                    }
                    combo預設();
                }
            }
            else
            {
                MessageBox.Show("請選擇要下架的品項");
            }
        }

        private void btnNewCF_Click(object sender, EventArgs e)
        {
            if (txtNewCF.Text == "")
            {
                MessageBox.Show("請輸入要新增的奶茶類品項");
            }
            if (txtPriceCF.Text != "")
            {
                string strNewItem = "";
                int NewPrice = 0;
                if (Int32.TryParse(txtPriceCF.Text, out NewPrice) == true)
                {
                    DialogResult result = MessageBox.Show("確定要新增品項到無咖啡因類嗎？", "新增確認", MessageBoxButtons.YesNo);
                    if (result == DialogResult.No)
                    {
                        return;
                    }
                    if (result == DialogResult.Yes)
                    {
                        try
                        {
                            strNewItem = txtNewCF.Text;
                            SqlConnection con = new SqlConnection(GlobalVar.strDBConnectionString);
                            con.Open();
                            string strSQL = "insert into otherteaitem values(@NewItem, @NewPrice, 1) ;";
                            SqlCommand cmd = new SqlCommand(strSQL, con);

                            cmd.Parameters.AddWithValue("@NewItem", strNewItem);
                            cmd.Parameters.AddWithValue("@NewPrice", NewPrice);
                            int rows = cmd.ExecuteNonQuery();
                            Console.WriteLine($"新增了{rows}筆資料");
                            con.Close();
                            MessageBox.Show("新增無咖啡因類品項成功");
                            txtNewCF.Text = "";
                            txtPriceCF.Text = "";
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("新增失敗" + ex.Message);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("品項價格請輸入數字");
                }

            }
            else
            {
                MessageBox.Show("請輸入品項價格");
            }
        }

        private void btn暫CF_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("確定要更改這個品項暫時停售狀態嗎？", "停售狀態確認", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                if (CFForSaleL[comboCF.SelectedIndex] == true)
                {
                    try
                    {
                        int id = CFIdL[comboCF.SelectedIndex];
                        myteashopDataContext myteashop = new myteashopDataContext(GlobalVar.strDBConnectionString);
                        var updateOrder = myteashop.otherteaitem.Where(s => s.id == id).FirstOrDefault();
                        if (updateOrder != null)
                        {
                            updateOrder.for_sale = false;
                            myteashop.SubmitChanges();
                            MessageBox.Show("修改成功");
                        }
                        else
                        {
                            MessageBox.Show("查無此品項");
                        }
                        combo預設();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("更新失敗, " + ex.Message);
                    }
                }
                else
                {
                    try
                    {
                        int id = CFIdL[comboCF.SelectedIndex];
                        myteashopDataContext myteashop = new myteashopDataContext(GlobalVar.strDBConnectionString);
                        var updateOrder = myteashop.otherteaitem.Where(s => s.id == id).FirstOrDefault();
                        if (updateOrder != null)
                        {
                            updateOrder.for_sale = true;
                            myteashop.SubmitChanges();
                            MessageBox.Show("修改成功");
                        }
                        else
                        {
                            MessageBox.Show("查無此品項");
                        }
                        combo預設();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("更新失敗, " + ex.Message);
                    }
                }
            }
        }

        private void btn下CF_Click(object sender, EventArgs e)
        {
            if (comboCF.SelectedIndex >= 0)
            {
                DialogResult result = MessageBox.Show($"確定要下架這個品項嗎？", "下架確認", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    try
                    {
                        int id = CFIdL[comboCF.SelectedIndex];
                        SqlConnection con = new SqlConnection(GlobalVar.strDBConnectionString);
                        con.Open();
                        string strSQL = "delete from otherteaitem where id = @NewId ;";
                        SqlCommand cmd = new SqlCommand(strSQL, con);
                        cmd.Parameters.AddWithValue("@NewId", id);
                        int rows = cmd.ExecuteNonQuery();
                        Console.WriteLine($"影響了{rows}筆資料");
                        con.Close();
                        MessageBox.Show("品項下架成功");
                        combo預設();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("下架失敗" + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("請選擇要下架的品項");
            }
        }

        private void btnNewAdd_1_Click(object sender, EventArgs e)
        {
            if (txtNewAdd_1.Text == "")
            {
                MessageBox.Show("請輸入要新增的加料品項");
            }
            if (txtPriceAdd_1.Text != "")
            {
                string strNewItem = "";
                int NewPrice = 0;
                if (Int32.TryParse(txtPriceAdd_1.Text, out NewPrice) == true)
                {
                    DialogResult result = MessageBox.Show("確定要新增品項到加料嗎？", "新增確認", MessageBoxButtons.YesNo);
                    if (result == DialogResult.No)
                    {
                        return;
                    }
                    if (result == DialogResult.Yes)
                    {
                        try
                        {
                            strNewItem = txtNewAdd_1.Text;
                            SqlConnection con = new SqlConnection(GlobalVar.strDBConnectionString);
                            con.Open();
                            string strSQL = "insert into Add_item1 values(@NewItem, @NewPrice, 1) ;";
                            SqlCommand cmd = new SqlCommand(strSQL, con);

                            cmd.Parameters.AddWithValue("@NewItem", strNewItem);
                            cmd.Parameters.AddWithValue("@NewPrice", NewPrice);
                            int rows = cmd.ExecuteNonQuery();
                            Console.WriteLine($"新增了{rows}筆資料");
                            con.Close();
                            MessageBox.Show("新增加料品項成功");
                            txtNewAdd_1.Text = "";
                            txtPriceAdd_1.Text = "";
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("新增失敗" + ex.Message);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("品項價格請輸入數字");
                }

            }
            else
            {
                MessageBox.Show("請輸入品項價格");
            }
        }

        private void btn暫Add_1_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("確定要更改這個品項暫時停售狀態嗎？", "停售狀態確認", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                if (Add1ForSaleL[comboAdd_1.SelectedIndex + 1] == true)
                {
                    try
                    {
                        int id = Add1IdL[comboAdd_1.SelectedIndex + 1];
                        myteashopDataContext myteashop = new myteashopDataContext(GlobalVar.strDBConnectionString);
                        var updateOrder = myteashop.Add_item1.Where(s => s.id == id).FirstOrDefault();
                        if (updateOrder != null)
                        {
                            updateOrder.for_sale = false;
                            myteashop.SubmitChanges();
                            MessageBox.Show("修改成功");
                        }
                        else
                        {
                            MessageBox.Show("查無此品項");
                        }
                        combo預設();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("更新失敗, " + ex.Message);
                    }
                }
                else
                {
                    try
                    {
                        int id = Add1IdL[comboAdd_1.SelectedIndex + 1];
                        myteashopDataContext myteashop = new myteashopDataContext(GlobalVar.strDBConnectionString);
                        var updateOrder = myteashop.Add_item1.Where(s => s.id == id).FirstOrDefault();
                        if (updateOrder != null)
                        {
                            updateOrder.for_sale = true;
                            myteashop.SubmitChanges();
                            MessageBox.Show("修改成功");
                        }
                        else
                        {
                            MessageBox.Show("查無此品項");
                        }
                        combo預設();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("更新失敗, " + ex.Message);
                    }
                }
            }
        }

        private void btn下Add_1_Click(object sender, EventArgs e)
        {
            if (comboAdd_1.SelectedIndex >= 0)
            {
                DialogResult result = MessageBox.Show($"確定要下架這個品項嗎？", "下架確認", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    try
                    {
                        int id = Add1IdL[comboAdd_1.SelectedIndex + 1];
                        SqlConnection con = new SqlConnection(GlobalVar.strDBConnectionString);
                        con.Open();
                        string strSQL = "delete from Add_item1 where id = @NewId ;";
                        SqlCommand cmd = new SqlCommand(strSQL, con);
                        cmd.Parameters.AddWithValue("@NewId", id);
                        int rows = cmd.ExecuteNonQuery();
                        Console.WriteLine($"影響了{rows}筆資料");
                        con.Close();
                        MessageBox.Show("品項下架成功");
                        combo預設();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("下架失敗" + ex.Message);
                    }

                }
            }
            else
            {
                MessageBox.Show("請選擇要下架的品項");
            }
        }

        private void btnNewAdd_2_Click(object sender, EventArgs e)
        {
            if (txtNewAdd_2.Text == "")
            {
                MessageBox.Show("請輸入要新增的特調品項");
            }
            if (txtPriceAdd_2.Text != "")
            {
                string strNewItem = "";
                int NewPrice = 0;
                if (Int32.TryParse(txtPriceAdd_2.Text, out NewPrice) == true)
                {
                    DialogResult result = MessageBox.Show("確定要新增品項到特調嗎？", "新增確認", MessageBoxButtons.YesNo);
                    if (result == DialogResult.No)
                    {
                        return;
                    }
                    if (result == DialogResult.Yes)
                    {
                        try
                        {
                            strNewItem = txtNewAdd_2.Text;
                            SqlConnection con = new SqlConnection(GlobalVar.strDBConnectionString);
                            con.Open();
                            string strSQL = "insert into Add_item2 values(@NewItem, @NewPrice, 1) ;";
                            SqlCommand cmd = new SqlCommand(strSQL, con);

                            cmd.Parameters.AddWithValue("@NewItem", strNewItem);
                            cmd.Parameters.AddWithValue("@NewPrice", NewPrice);
                            int rows = cmd.ExecuteNonQuery();
                            Console.WriteLine($"新增了{rows}筆資料");
                            con.Close();
                            MessageBox.Show("新增特調品項成功");
                            txtNewAdd_2.Text = "";
                            txtPriceAdd_2.Text = "";
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("新增失敗" + ex.Message);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("品項價格請輸入數字");
                }

            }
            else
            {
                MessageBox.Show("請輸入品項價格");
            }
        }

        private void btn暫Add_2_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("確定要更改這個品項暫時停售狀態嗎？", "停售狀態確認", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                if (Add2ForSaleL[comboAdd_2.SelectedIndex + 1] == true)
                {
                    try
                    {
                        int id = Add2IdL[comboAdd_2.SelectedIndex + 1];
                        myteashopDataContext myteashop = new myteashopDataContext(GlobalVar.strDBConnectionString);
                        var updateOrder = myteashop.Add_item2.Where(s => s.id == id).FirstOrDefault();
                        if (updateOrder != null)
                        {
                            updateOrder.for_sale = false;
                            myteashop.SubmitChanges();
                            MessageBox.Show("修改成功");
                        }
                        else
                        {
                            MessageBox.Show("查無此品項");
                        }
                        combo預設();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("更新失敗, " + ex.Message);
                    }
                }
                else
                {
                    try
                    {
                        int id = Add2IdL[comboAdd_2.SelectedIndex + 1];
                        myteashopDataContext myteashop = new myteashopDataContext(GlobalVar.strDBConnectionString);
                        var updateOrder = myteashop.Add_item2.Where(s => s.id == id).FirstOrDefault();
                        if (updateOrder != null)
                        {
                            updateOrder.for_sale = true;
                            myteashop.SubmitChanges();
                            MessageBox.Show("修改成功");
                        }
                        else
                        {
                            MessageBox.Show("查無此品項");
                        }
                        combo預設();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("更新失敗, " + ex.Message);
                    }
                }
            }
        }

        private void btn下Add_2_Click(object sender, EventArgs e)
        {
            if (comboAdd_2.SelectedIndex >= 0)
            {
                DialogResult result = MessageBox.Show($"確定要下架這個品項嗎？", "下架確認", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    try
                    {
                        int id = Add2IdL[comboAdd_2.SelectedIndex + 1];
                        SqlConnection con = new SqlConnection(GlobalVar.strDBConnectionString);
                        con.Open();
                        string strSQL = "delete from Add_item2 where id = @NewId ;";
                        SqlCommand cmd = new SqlCommand(strSQL, con);
                        cmd.Parameters.AddWithValue("@NewId", id);
                        int rows = cmd.ExecuteNonQuery();
                        Console.WriteLine($"影響了{rows}筆資料");
                        con.Close();
                        MessageBox.Show("品項下架成功");
                        combo預設();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("下架失敗" + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("請選擇要下架的品項");
            }
        }

        private void comboTea_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtTeap.Text = "";
            if (comboTea.SelectedIndex >= 0)
            {
                txtTeap.Text = TPriceL[comboTea.SelectedIndex].ToString();
            }
        }

        private void comboMTea_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtMTP.Text = "";
            if (comboMTea.SelectedIndex >= 0)
            {
                txtMTP.Text = MTPriceL[comboMTea.SelectedIndex].ToString();
            }
        }

        private void comboCF_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtCFP.Text = "";
            if (comboCF.SelectedIndex >= 0)
            {
                txtCFP.Text = CFPriceL[comboCF.SelectedIndex].ToString();
            }
        }

        private void comboAdd_1_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtAdd_1P.Text = "";
            if (comboAdd_1.SelectedIndex >= 0)
            {
            txtAdd_1P.Text = Add1PriceL[comboAdd_1.SelectedIndex + 1].ToString();
            }        
        }

        private void comboAdd_2_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtAdd_2P.Text = "";
            if (comboAdd_2.SelectedIndex >= 0)
            {
                txtAdd_2P.Text = Add2PriceL[comboAdd_2.SelectedIndex + 1].ToString();
            }
        }


        private void btn更新_Click(object sender, EventArgs e)
        {
            資料更新();
            顯示combo();
            GlobalVar.連線更新資料();
            MessageBox.Show("更新完成");
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            TabPage selectedPage = tabControl1.SelectedTab;
            combo預設();
            txtNewAdd_1.Text = "";
            txtNewAdd_2.Text = "";
            txtNewCF.Text = "";
            txtNewMT.Text = "";
            txtNewT.Text = "";
        }

        private void btn返回選單_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
