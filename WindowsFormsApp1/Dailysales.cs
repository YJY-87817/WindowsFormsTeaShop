using System;
using System.Windows.Forms;
using WindowsFormsApp1.Data;
using WindowsFormsApp1.Models;
using WindowsFormsApp1.Services;

namespace WindowsFormsApp1
{
    /// <summary>
    /// 營收查詢: 單日或日期區間的販售統計及品項排行
    /// </summary>
    public partial class Dailysales : Form
    {
        //最近一次查詢的結果, 輸出時使用
        DateTime 查詢起日;
        DateTime 查詢迄日;
        SalesSummary 查詢結果 = null;

        public Dailysales()
        {
            InitializeComponent();
            UITheme.Apply(this);
            dtpSelect.Value = DateTime.Today;
            dtpEnd.Value = DateTime.Today;
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            查詢結果 = null;
            textBox1.Text = "";
            DateTime 起日 = dtpSelect.Value.Date;
            DateTime 迄日 = dtpEnd.Value.Date;
            if (迄日 < 起日)
            {
                MessageBox.Show("結束日期不可早於開始日期");
                return;
            }
            SalesSummary 統計;
            try
            {
                統計 = OrderRepository.GetSalesSummary(起日, 迄日);
            }
            catch (Exception ex)
            {
                MessageBox.Show("查詢失敗, " + ex.Message);
                return;
            }

            if (統計.明細筆數 == 0)
            {
                MessageBox.Show(起日 == 迄日 ? "查無當天販售資料" : "查無此期間販售資料");
                return;
            }
            查詢起日 = 起日;
            查詢迄日 = 迄日;
            查詢結果 = 統計;
            textBox1.Lines = ReceiptFormatter.營收報表(起日, 迄日, 統計).ToArray();
        }

        private void btn輸出_Click(object sender, EventArgs e)
        {
            if (查詢結果 == null)
            {
                MessageBox.Show("請先查詢有販售資料的日期");
                return;
            }
            if (FileExport.另存文字檔(ReceiptFormatter.營收檔名(查詢起日, 查詢迄日),
                ReceiptFormatter.營收報表(查詢起日, 查詢迄日, 查詢結果)) == true)
            {
                MessageBox.Show("營收輸出成功");
            }
        }
    }
}
