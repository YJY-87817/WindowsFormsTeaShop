using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using WindowsFormsApp1.Data;
using WindowsFormsApp1.Models;
using WindowsFormsApp1.Services;

namespace WindowsFormsApp1.Pages
{
    /// <summary>
    /// 品項管理頁: 左邊類別、中間該類別所有品項 (價格、販售狀態)、右邊修改價格及新增品項
    /// (原 itemset 的 5 個頁籤合併為一頁)
    /// </summary>
    public class MenuManagePage : UserControl, IPage
    {
        static readonly MenuCategory[] 類別清單 = { MenuCategory.茶, MenuCategory.奶茶, MenuCategory.無咖啡因, MenuCategory.加料, MenuCategory.加味 };

        readonly MenuCatalog 菜單;
        readonly SegmentedButtons seg類別;
        readonly Label lbl品項標題;
        readonly DataGridView grid品項;
        readonly Button btn停售;
        readonly Button btn下架;
        readonly Label lbl選取品項;
        readonly TextBox txt修改價格;
        readonly Button btn修改價格;
        readonly Label lbl新增標題;
        readonly TextBox txt新名稱;
        readonly TextBox txt新價格;
        readonly Button btn新增;

        /// <summary>各類別的品項 (加料 / 加味不含第一筆「不加」)</summary>
        readonly Dictionary<MenuCategory, List<Product>> 品項 = new Dictionary<MenuCategory, List<Product>>();

        public MenuManagePage(MenuCatalog 菜單)
        {
            this.菜單 = 菜單;
            Dock = DockStyle.Fill;
            foreach (MenuCategory c in 類別清單) { 品項[c] = new List<Product>(); }

            TableLayoutPanel 版面 = UITheme.分欄(18, 50, 32);

            // ---- 左: 類別 ----
            Panel 類別卡 = UITheme.卡片區塊();
            TableLayoutPanel 類別 = UITheme.分列(44, 0);
            類別.Controls.Add(UITheme.區塊標題("類別"), 0, 0);
            seg類別 = new SegmentedButtons { Name = "seg類別", Dock = DockStyle.Fill, 直向 = true, 按鈕高度 = 64 };
            seg類別.設定選項(Array.ConvertAll(類別清單, c => ProductPicker.類別名稱(c)));
            seg類別.SelectedIndexChanged += (s, e) => 顯示品項();
            類別.Controls.Add(seg類別, 0, 1);
            類別卡.Controls.Add(類別);
            版面.Controls.Add(類別卡, 0, 0);

            // ---- 中: 品項清單 ----
            Panel 清單卡 = UITheme.卡片區塊();
            TableLayoutPanel 清單 = UITheme.分列(44, 0, 68);
            lbl品項標題 = UITheme.區塊標題("");
            清單.Controls.Add(lbl品項標題, 0, 0);
            grid品項 = new DataGridView { Name = "grid品項", Dock = DockStyle.Fill, Margin = new Padding(0, 4, 0, 4) };
            UITheme.套用表格(grid品項);
            grid品項.Columns.Add("名稱", "名稱");
            grid品項.Columns.Add("價格", "價格");
            grid品項.Columns.Add("狀態", "狀態");
            grid品項.Columns[0].FillWeight = 50;
            grid品項.Columns[1].FillWeight = 25;
            grid品項.Columns[2].FillWeight = 25;
            grid品項.SelectionChanged += (s, e) => 顯示選取品項();
            清單.Controls.Add(grid品項, 0, 1);
            TableLayoutPanel 操作列 = UITheme.分欄(50, 50);
            btn停售 = UITheme.按鈕("btn停售", "暫停販售", (s, e) => 切換停售());
            btn下架 = UITheme.按鈕("btn下架", "下架品項", (s, e) => 下架品項());
            操作列.Controls.Add(btn停售, 0, 0);
            操作列.Controls.Add(btn下架, 1, 0);
            清單.Controls.Add(操作列, 0, 2);
            清單卡.Controls.Add(清單);
            版面.Controls.Add(清單卡, 1, 0);

            // ---- 右: 修改價格 / 新增品項 ----
            Panel 編輯卡 = UITheme.卡片區塊();
            TableLayoutPanel 編輯 = UITheme.分列(44, 40, 56, 68, 24, 44, 32, 56, 32, 56, 68, 0);
            編輯.Controls.Add(UITheme.區塊標題("修改價格"), 0, 0);
            lbl選取品項 = new Label { Name = "lbl選取品項", Font = UITheme.內文粗, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
            編輯.Controls.Add(lbl選取品項, 0, 1);
            txt修改價格 = 輸入框("txt修改價格");
            編輯.Controls.Add(txt修改價格, 0, 2);
            btn修改價格 = UITheme.按鈕("btn修改價格", "修改價格", (s, e) => 修改價格());
            編輯.Controls.Add(btn修改價格, 0, 3);
            lbl新增標題 = UITheme.區塊標題("新增品項");
            編輯.Controls.Add(lbl新增標題, 0, 5);
            編輯.Controls.Add(欄位標題("名稱"), 0, 6);
            txt新名稱 = 輸入框("txt新名稱");
            編輯.Controls.Add(txt新名稱, 0, 7);
            編輯.Controls.Add(欄位標題("價格 (元)"), 0, 8);
            txt新價格 = 輸入框("txt新價格");
            編輯.Controls.Add(txt新價格, 0, 9);
            btn新增 = UITheme.按鈕("btn新增", "新增品項", (s, e) => 新增品項());
            編輯.Controls.Add(btn新增, 0, 10);
            編輯卡.Controls.Add(編輯);
            版面.Controls.Add(編輯卡, 2, 0);

            Controls.Add(版面);
            UITheme.Apply(this);
            seg類別.SelectedIndex = 0;
        }

        static TextBox 輸入框(string name)
        {
            return new TextBox { Name = name, Font = UITheme.標題, Dock = DockStyle.Fill, Margin = new Padding(0, 8, 0, 0) };
        }

        static Label 欄位標題(string text)
        {
            return new Label { Text = text, Font = UITheme.內文, ForeColor = UITheme.次要文字, Dock = DockStyle.Fill, TextAlign = ContentAlignment.BottomLeft };
        }

        MenuCategory 目前類別 => 類別清單[Math.Max(0, seg類別.SelectedIndex)];

        string 目前類別名稱 => ProductPicker.類別名稱(目前類別);

        Product 選取品項
        {
            get
            {
                List<Product> list = 品項[目前類別];
                if (grid品項.SelectedRows.Count == 0) { return null; }
                int idx = grid品項.SelectedRows[0].Index;
                return (idx >= 0 && idx < list.Count) ? list[idx] : null;
            }
        }

        /// <summary>切換到此頁: 從資料庫重新讀取所有類別</summary>
        public void 顯示()
        {
            資料更新();
        }

        void 資料更新(int 選取id = 0)
        {
            try
            {
                foreach (MenuCategory c in 類別清單)
                {
                    List<Product> list = MenuRepository.GetAll(c);
                    if (c.IsDrink() == false && list.Count > 0)
                    {
                        list.RemoveAt(0); //第一筆是「不加」, 不可修改
                    }
                    品項[c] = list;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"讀取品項失敗, 原因:{ex.Message}");
            }
            for (int i = 0; i < 類別清單.Length; i += 1)
            {
                seg類別.設定顯示文字(i, $"{ProductPicker.類別名稱(類別清單[i])} ({品項[類別清單[i]].Count})");
            }
            顯示品項(選取id);
        }

        void 顯示品項(int 選取id = 0)
        {
            List<Product> list = 品項[目前類別];
            lbl品項標題.Text = $"{目前類別名稱}品項";
            lbl新增標題.Text = $"新增{目前類別名稱}品項";
            grid品項.Rows.Clear();
            foreach (Product p in list)
            {
                int row = grid品項.Rows.Add(p.名稱, $"{p.價格} 元", p.販售中 ? "販售中" : "暫停販售");
                if (!p.販售中)
                {
                    grid品項.Rows[row].DefaultCellStyle.ForeColor = UITheme.次要文字;
                    grid品項.Rows[row].DefaultCellStyle.BackColor = UITheme.空位;
                }
            }
            grid品項.ClearSelection();
            int idx = list.FindIndex(p => p.Id == 選取id);
            if (idx >= 0)
            {
                grid品項.Rows[idx].Selected = true;
            }
            txt新名稱.Text = "";
            txt新價格.Text = "";
            顯示選取品項();
        }

        void 顯示選取品項()
        {
            Product p = 選取品項;
            lbl選取品項.Text = p == null ? "請先在清單中選擇品項" : $"{p.名稱} (目前 {p.價格} 元)";
            txt修改價格.Text = p == null ? "" : p.價格.ToString();
            txt修改價格.Enabled = p != null;
            btn修改價格.Enabled = p != null;
            btn停售.Enabled = p != null;
            btn下架.Enabled = p != null;
            btn停售.Text = (p != null && !p.販售中) ? "恢復販售" : "暫停販售";
        }

        /// <summary>品項有變動後同步點餐頁的品項按鈕</summary>
        void 同步點餐畫面()
        {
            try
            {
                菜單.Reload();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"點餐畫面品項更新失敗, 請按「更新品項」重試\n{ex.Message}");
            }
        }

        static bool 讀取價格(TextBox txt, out int 價格)
        {
            if (Int32.TryParse(txt.Text.Trim(), out 價格) == false || 價格 < 0)
            {
                MessageBox.Show("價格請輸入 0 以上的整數");
                return false;
            }
            return true;
        }

        void 新增品項()
        {
            string 名稱 = txt新名稱.Text.Trim();
            if (名稱 == "")
            {
                MessageBox.Show($"請輸入要新增的{目前類別名稱}品項名稱");
                return;
            }
            int 價格;
            if (讀取價格(txt新價格, out 價格) == false)
            {
                return;
            }
            try
            {
                int id = MenuRepository.Add(目前類別, 名稱, 價格);
                資料更新(id);
                同步點餐畫面();
            }
            catch (Exception ex)
            {
                MessageBox.Show("新增失敗, " + ex.Message);
            }
        }

        void 修改價格()
        {
            Product p = 選取品項;
            if (p == null) { return; }
            int 價格;
            if (讀取價格(txt修改價格, out 價格) == false || 價格 == p.價格)
            {
                return;
            }
            if (MessageBox.Show($"確定將「{p.名稱}」從 {p.價格} 元改為 {價格} 元嗎?", "修改價格確認", MessageBoxButtons.YesNo) != DialogResult.Yes)
            {
                return;
            }
            try
            {
                if (MenuRepository.UpdatePrice(目前類別, p.Id, 價格) == false)
                {
                    MessageBox.Show("查無此品項");
                }
                資料更新(p.Id);
                同步點餐畫面();
            }
            catch (Exception ex)
            {
                MessageBox.Show("修改失敗, " + ex.Message);
            }
        }

        void 切換停售()
        {
            Product p = 選取品項;
            if (p == null) { return; }
            try
            {
                if (MenuRepository.SetForSale(目前類別, p.Id, !p.販售中) == false)
                {
                    MessageBox.Show("查無此品項");
                }
                資料更新(p.Id);
                同步點餐畫面();
            }
            catch (Exception ex)
            {
                MessageBox.Show("更新失敗, " + ex.Message);
            }
        }

        void 下架品項()
        {
            Product p = 選取品項;
            if (p == null) { return; }
            if (MessageBox.Show($"確定要下架 (刪除)「{p.名稱}」嗎?\n只想暫時不賣請用「暫停販售」。", "下架確認", MessageBoxButtons.YesNo) != DialogResult.Yes)
            {
                return;
            }
            try
            {
                if (MenuRepository.Delete(目前類別, p.Id) == false)
                {
                    MessageBox.Show("查無此品項");
                }
                資料更新();
                同步點餐畫面();
            }
            catch (Exception ex)
            {
                MessageBox.Show("下架失敗, " + ex.Message);
            }
        }
    }
}
