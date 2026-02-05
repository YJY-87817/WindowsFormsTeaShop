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

namespace WindowsFormsApp1
{
    public partial class Dailysales : Form
    {
        int EcoCup = 0;
        DateTime startdate = DateTime.Now;
        DateTime enddate = DateTime.Now;
        public Dailysales()
        {
            InitializeComponent();
        }

        private void Dailysales_Load(object sender, EventArgs e)
        {

        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            int Cup = 0;
            int LCup = 0;
            int SCup = 0;
            int SalesTotal = 0;
            int EcoCup = 0;

            List<int> ListId = new List<int>();
            startdate = dtpSelect.Value.Date;
            enddate = startdate.AddDays(1);
            SqlConnection con = new SqlConnection(GlobalVar.strDBConnectionString);
            con.Open();
            string strSQL = "SELECT * FROM OrderDetail join Orders on Orders.OrderID = OrderDetail.OrderID where Daytime >= @NewDateStart and DayTime < @NewDateEnd;";
            SqlCommand cmd = new SqlCommand(strSQL, con);
            cmd.Parameters.AddWithValue("@NewDateStart", startdate);
            cmd.Parameters.AddWithValue("@NewDateEnd", enddate);
            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read() == false)
            {
                MessageBox.Show("查無當天販售資料");
                reader.Close();
                con.Close();
                return;
            }
            while (reader.Read() == true)
            {
                foreach (var item in reader)
                {
                    int cup = (int)reader["cup"];
                    bool sizeC = (bool)reader["cupsize"];
                    if (sizeC == true)
                    {
                        LCup += cup;
                    }
                    else
                    {
                        SCup += cup;
                    }
                    int p = (int)reader["pricefull"];
                    bool isEco = (bool)reader["ecocup"];
                    if (isEco == true)
                    {
                        EcoCup += cup;
                    }
                    Cup += cup;
                    SalesTotal += p;
                }
            }
            reader.Close();
            con.Close();

            textBox1.Text = $"總共販賣{Cup}杯({LCup}大{SCup}小)-環保杯:{EcoCup}-總額{SalesTotal}元";
        }

        private void btn輸出_Click(object sender, EventArgs e)
        {

        }
    }
}
