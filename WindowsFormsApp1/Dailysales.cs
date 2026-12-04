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
using WindowsFormsApp1.Services;

namespace WindowsFormsApp1
{
    public partial class Dailysales : Form
    {
        //最近一次查詢的結果, 輸出時使用
        DateTime 查詢日期;
        DailySummary 查詢結果 = null;

        public Dailysales()
        {
            InitializeComponent();
            UITheme.Apply(this);
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            查詢結果 = null;
            DateTime 日期 = dtpSelect.Value.Date;
            DailySummary 統計;
            try
            {
                統計 = OrderRepository.GetDailySummary(日期);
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
            查詢日期 = 日期;
            查詢結果 = 統計;
            textBox1.Text = ReceiptFormatter.每日營收摘要(統計);
        }

        private void btn輸出_Click(object sender, EventArgs e)
        {
            if (查詢結果 == null)
            {
                MessageBox.Show("請先查詢有販售資料的日期");
                return;
            }
            if (FileExport.另存文字檔(ReceiptFormatter.營收檔名(查詢日期), ReceiptFormatter.每日營收(查詢日期, 查詢結果)) == true)
            {
                MessageBox.Show("營收輸出成功");
            }
        }
    }
}
