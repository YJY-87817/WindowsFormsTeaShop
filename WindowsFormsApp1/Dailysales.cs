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
using WindowsFormsApp1.Data;
using WindowsFormsApp1.Models;

namespace WindowsFormsApp1
{
    public partial class Dailysales : Form
    {
        public Dailysales()
        {
            InitializeComponent();
            UITheme.Apply(this);
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            DailySummary 統計;
            try
            {
                統計 = OrderRepository.GetDailySummary(dtpSelect.Value.Date);
            }
            catch (Exception ex)
            {
                MessageBox.Show("查詢失敗, " + ex.Message);
                return;
            }

            if (統計.明細筆數 == 0)
            {
                textBox1.Text = "";
                MessageBox.Show("查無當天販售資料");
                return;
            }
            textBox1.Text = $"總共販賣{統計.總杯數}杯({統計.大杯}大{統計.小杯}小)-環保杯:{統計.環保杯}-總額{統計.總額}元";
        }

        private void btn輸出_Click(object sender, EventArgs e)
        {

        }
    }
}
