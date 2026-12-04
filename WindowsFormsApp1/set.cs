using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class set : Form
    {
        public set()
        {
            InitializeComponent();
            UITheme.Apply(this);
        }

        private void set_Load(object sender, EventArgs e)
        {

        }

        private void btn訂單查詢_Click(object sender, EventArgs e)
        {
            Order_Inquiry myOrder_Inquiry = new Order_Inquiry();
            myOrder_Inquiry.ShowDialog();
        }

        private void btn品項管理_Click(object sender, EventArgs e)
        {
          itemset myitemset = new itemset();
          myitemset.ShowDialog();
        }

        private void btn返回選單_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btn營收_Click(object sender, EventArgs e)
        {
            Dailysales mydailysales = new Dailysales();
            mydailysales.ShowDialog(); 
        }
    }
}
