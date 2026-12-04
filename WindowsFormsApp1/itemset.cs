using System;
using System.Collections.Generic;
using System.Windows.Forms;
using WindowsFormsApp1.Data;
using WindowsFormsApp1.Models;
using WindowsFormsApp1.Services;

namespace WindowsFormsApp1
{
    public partial class itemset : Form
    {
        /// <summary>
        /// 一個類別頁籤上的控制項
        /// </summary>
        class 類別頁籤
        {
            public MenuCategory 類別;
            public string 顯示名稱;
            public ComboBox combo品項;
            public TextBox txt價格;
            public TextBox txt新品名;
            public TextBox txt新價格;
            /// <summary>combo 中顯示的品項 (加料 / 加味不顯示第一筆「不加」)</summary>
            public List<Product> 品項 = new List<Product>();

            public Product 選取品項
            {
                get
                {
                    int idx = combo品項.SelectedIndex;
                    return (idx >= 0 && idx < 品項.Count) ? 品項[idx] : null;
                }
            }
        }

        readonly Dictionary<MenuCategory, 類別頁籤> 頁籤 = new Dictionary<MenuCategory, 類別頁籤>();

        readonly MenuCatalog 菜單;

        public itemset(MenuCatalog 菜單)
        {
            this.菜單 = 菜單;
            InitializeComponent();
            UITheme.Apply(this);
            加入頁籤(MenuCategory.茶, "茶類", comboTea, txtTeap, txtNewT, txtPriceT);
            加入頁籤(MenuCategory.奶茶, "奶茶類", comboMTea, txtMTP, txtNewMT, txtPriceMT);
            加入頁籤(MenuCategory.無咖啡因, "無咖啡因類", comboCF, txtCFP, txtNewCF, txtPriceCF);
            加入頁籤(MenuCategory.加料, "加料", comboAdd_1, txtAdd_1P, txtNewAdd_1, txtPriceAdd_1);
            加入頁籤(MenuCategory.加味, "特調", comboAdd_2, txtAdd_2P, txtNewAdd_2, txtPriceAdd_2);
        }

        void 加入頁籤(MenuCategory 類別, string 顯示名稱, ComboBox combo, TextBox txt價格, TextBox txt新品名, TextBox txt新價格)
        {
            頁籤[類別] = new 類別頁籤
            {
                類別 = 類別,
                顯示名稱 = 顯示名稱,
                combo品項 = combo,
                txt價格 = txt價格,
                txt新品名 = txt新品名,
                txt新價格 = txt新價格,
            };
        }

        private void itemset_Load(object sender, EventArgs e)
        {
            資料更新();
        }

        /// <summary>
        /// 從資料庫重新讀取所有類別並更新下拉選單
        /// </summary>
        void 資料更新()
        {
            try
            {
                foreach (類別頁籤 tab in 頁籤.Values)
                {
                    List<Product> list = MenuRepository.GetAll(tab.類別);
                    if (tab.類別.IsDrink() == false && list.Count > 0)
                    {
                        list.RemoveAt(0); //第一筆是「不加」, 不可修改
                    }
                    tab.品項 = list;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            顯示combo();
        }

        void 顯示combo()
        {
            foreach (類別頁籤 tab in 頁籤.Values)
            {
                tab.combo品項.Items.Clear();
                foreach (Product item in tab.品項)
                {
                    tab.combo品項.Items.Add(item.販售中 ? item.名稱 : $"{item.名稱}(停)");
                }
                tab.txt價格.Text = "";
            }
        }

        void combo預設()
        {
            foreach (類別頁籤 tab in 頁籤.Values)
            {
                tab.combo品項.SelectedIndex = -1;
            }
        }

        void 新增品項(MenuCategory 類別)
        {
            類別頁籤 tab = 頁籤[類別];
            string 名稱 = tab.txt新品名.Text.Trim();
            if (名稱 == "")
            {
                MessageBox.Show($"請輸入要新增的{tab.顯示名稱}品項");
                return;
            }
            if (tab.txt新價格.Text == "")
            {
                MessageBox.Show("請輸入品項價格");
                return;
            }
            int 價格;
            if (Int32.TryParse(tab.txt新價格.Text, out 價格) == false || 價格 < 0)
            {
                MessageBox.Show("品項價格請輸入數字");
                return;
            }
            if (MessageBox.Show($"確定要新增品項到{tab.顯示名稱}嗎？", "新增確認", MessageBoxButtons.YesNo) != DialogResult.Yes)
            {
                return;
            }
            try
            {
                MenuRepository.Add(類別, 名稱, 價格);
                MessageBox.Show($"新增{tab.顯示名稱}品項成功");
                tab.txt新品名.Text = "";
                tab.txt新價格.Text = "";
                資料更新();
            }
            catch (Exception ex)
            {
                MessageBox.Show("新增失敗" + ex.Message);
            }
        }

        void 切換停售(MenuCategory 類別)
        {
            Product item = 頁籤[類別].選取品項;
            if (item == null)
            {
                MessageBox.Show("請選擇要更改的品項");
                return;
            }
            if (MessageBox.Show("確定要更改這個品項暫時停售狀態嗎？", "停售狀態確認", MessageBoxButtons.YesNo) != DialogResult.Yes)
            {
                return;
            }
            try
            {
                if (MenuRepository.SetForSale(類別, item.Id, !item.販售中) == true)
                {
                    MessageBox.Show("修改成功");
                }
                else
                {
                    MessageBox.Show("查無此品項");
                }
                資料更新();
                combo預設();
            }
            catch (Exception ex)
            {
                MessageBox.Show("更新失敗, " + ex.Message);
            }
        }

        void 下架品項(MenuCategory 類別)
        {
            Product item = 頁籤[類別].選取品項;
            if (item == null)
            {
                MessageBox.Show("請選擇要下架的品項");
                return;
            }
            if (MessageBox.Show("確定要下架這個品項嗎？", "下架確認", MessageBoxButtons.YesNo) != DialogResult.Yes)
            {
                return;
            }
            try
            {
                if (MenuRepository.Delete(類別, item.Id) == true)
                {
                    MessageBox.Show("品項下架成功");
                }
                else
                {
                    MessageBox.Show("查無此品項");
                }
                資料更新();
                combo預設();
            }
            catch (Exception ex)
            {
                MessageBox.Show("下架失敗" + ex.Message);
            }
        }

        void 顯示價格(MenuCategory 類別)
        {
            類別頁籤 tab = 頁籤[類別];
            Product item = tab.選取品項;
            tab.txt價格.Text = (item == null) ? "" : item.價格.ToString();
        }

        // ---- 各頁籤的事件 (Designer 中綁定) ----
        private void btnNewT_Click(object sender, EventArgs e) { 新增品項(MenuCategory.茶); }
        private void btn暫Tea_Click(object sender, EventArgs e) { 切換停售(MenuCategory.茶); }
        private void btn下Tea_Click(object sender, EventArgs e) { 下架品項(MenuCategory.茶); }
        private void comboTea_SelectedIndexChanged(object sender, EventArgs e) { 顯示價格(MenuCategory.茶); }

        private void btnNewMT_Click(object sender, EventArgs e) { 新增品項(MenuCategory.奶茶); }
        private void btn暫MK_Click(object sender, EventArgs e) { 切換停售(MenuCategory.奶茶); }
        private void btn下MT_Click(object sender, EventArgs e) { 下架品項(MenuCategory.奶茶); }
        private void comboMTea_SelectedIndexChanged(object sender, EventArgs e) { 顯示價格(MenuCategory.奶茶); }

        private void btnNewCF_Click(object sender, EventArgs e) { 新增品項(MenuCategory.無咖啡因); }
        private void btn暫CF_Click(object sender, EventArgs e) { 切換停售(MenuCategory.無咖啡因); }
        private void btn下CF_Click(object sender, EventArgs e) { 下架品項(MenuCategory.無咖啡因); }
        private void comboCF_SelectedIndexChanged(object sender, EventArgs e) { 顯示價格(MenuCategory.無咖啡因); }

        private void btnNewAdd_1_Click(object sender, EventArgs e) { 新增品項(MenuCategory.加料); }
        private void btn暫Add_1_Click(object sender, EventArgs e) { 切換停售(MenuCategory.加料); }
        private void btn下Add_1_Click(object sender, EventArgs e) { 下架品項(MenuCategory.加料); }
        private void comboAdd_1_SelectedIndexChanged(object sender, EventArgs e) { 顯示價格(MenuCategory.加料); }

        private void btnNewAdd_2_Click(object sender, EventArgs e) { 新增品項(MenuCategory.加味); }
        private void btn暫Add_2_Click(object sender, EventArgs e) { 切換停售(MenuCategory.加味); }
        private void btn下Add_2_Click(object sender, EventArgs e) { 下架品項(MenuCategory.加味); }
        private void comboAdd_2_SelectedIndexChanged(object sender, EventArgs e) { 顯示價格(MenuCategory.加味); }

        private void btn更新_Click(object sender, EventArgs e)
        {
            資料更新();
            try
            {
                菜單.Reload(); //同步更新點餐畫面的品項按鈕
            }
            catch (Exception ex)
            {
                MessageBox.Show($"點餐畫面品項更新失敗\n{ex.Message}");
                return;
            }
            MessageBox.Show("更新完成");
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            combo預設();
            foreach (類別頁籤 tab in 頁籤.Values)
            {
                tab.txt新品名.Text = "";
            }
        }

        private void btn返回選單_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
