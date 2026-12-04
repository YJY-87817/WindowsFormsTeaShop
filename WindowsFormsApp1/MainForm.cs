using System;
using System.Drawing;
using System.Windows.Forms;
using WindowsFormsApp1.Pages;
using WindowsFormsApp1.Services;

namespace WindowsFormsApp1
{
    /// <summary>
    /// 主視窗: 開啟時最大化 (保留標題列及工作列), 上方導覽列切換 點餐 / 訂單管理 / 品項管理 / 營收。
    /// 管理頁面需要輸入管理員密碼, 回到點餐頁時自動鎖定。
    /// </summary>
    public class MainForm : Form
    {
        readonly MenuCatalog 菜單 = new MenuCatalog();
        readonly OrderCart 購物車 = new OrderCart();

        readonly OrderPage 點餐頁;
        readonly OrderManagePage 訂單管理頁;
        readonly MenuManagePage 品項管理頁;
        readonly SalesPage 營收頁;
        readonly Control[] 頁面;
        readonly Button[] 導覽鈕;
        static readonly string[] 頁面名稱 = { "點餐", "訂單管理", "品項管理", "營收" };

        readonly Panel 內容區;
        readonly Label lbl時間;
        readonly Timer 時鐘;
        int 目前頁 = -1;
        bool 已解鎖 = false;

        /// <summary>
        /// 進入管理頁面前的密碼驗證 (參數為頁面名稱), 預設顯示密碼視窗; 測試時可替換
        /// </summary>
        public Func<string, bool> 驗證密碼;

        public MainForm()
        {
            Text = "飲料店點餐機";
            Font = UITheme.內文;
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(1366, 768);
            MinimumSize = new Size(1024, 700);
            WindowState = FormWindowState.Maximized;
            驗證密碼 = 名稱 => PasswordDialog.驗證(this, Properties.Settings.Default.ManagerPassword, 名稱);

            // ---- 導覽列 ----
            TableLayoutPanel 導覽列 = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 68,
                BackColor = UITheme.導覽列,
                ColumnCount = 8,
                RowCount = 1,
                Padding = new Padding(8, 6, 8, 6),
                Margin = new Padding(0),
            };
            導覽列.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 220));
            for (int i = 0; i < 頁面名稱.Length; i += 1)
            {
                導覽列.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
            }
            導覽列.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            導覽列.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170));
            導覽列.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
            導覽列.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            導覽列.Controls.Add(new Label
            {
                Text = "飲料店點餐機",
                Font = UITheme.標題,
                ForeColor = Color.White,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
            }, 0, 0);
            導覽鈕 = new Button[頁面名稱.Length];
            for (int i = 0; i < 頁面名稱.Length; i += 1)
            {
                int index = i;
                Button b = new Button
                {
                    Name = $"nav{頁面名稱[i]}",
                    Text = 頁面名稱[i],
                    Font = UITheme.標題,
                    Dock = DockStyle.Fill,
                    Margin = new Padding(2, 0, 2, 0),
                    TabStop = false,
                };
                b.Click += (s, e) => 切換頁面(index);
                導覽鈕[i] = b;
                導覽列.Controls.Add(b, i + 1, 0);
            }
            lbl時間 = new Label { Name = "lbl時間", Font = UITheme.內文粗, ForeColor = Color.White, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight };
            導覽列.Controls.Add(lbl時間, 6, 0);
            Button btn更新 = new Button { Name = "nav更新品項", Text = "更新品項", Font = UITheme.內文粗, Dock = DockStyle.Fill, Margin = new Padding(12, 4, 0, 4), TabStop = false };
            btn更新.Click += (s, e) => 更新品項();
            導覽列.Controls.Add(btn更新, 7, 0);

            // ---- 內容區 ----
            內容區 = new Panel { Dock = DockStyle.Fill, Padding = new Padding(6) };
            點餐頁 = new OrderPage(菜單, 購物車) { Name = "點餐頁" };
            訂單管理頁 = new OrderManagePage(菜單) { Name = "訂單管理頁" };
            品項管理頁 = new MenuManagePage(菜單) { Name = "品項管理頁" };
            營收頁 = new SalesPage { Name = "營收頁" };
            頁面 = new Control[] { 點餐頁, 訂單管理頁, 品項管理頁, 營收頁 };
            foreach (Control p in 頁面)
            {
                p.Visible = false;
                內容區.Controls.Add(p);
            }

            Controls.Add(內容區);
            Controls.Add(導覽列);
            UITheme.Apply(this);
            foreach (Button b in 導覽鈕) { UITheme.設定導覽鈕(b, false); }
            UITheme.設定導覽鈕(btn更新, false);
            btn更新.FlatAppearance.BorderSize = 1;
            btn更新.FlatAppearance.BorderColor = Color.FromArgb(140, 125, 110);

            時鐘 = new Timer { Interval = 1000 };
            時鐘.Tick += (s, e) => 顯示時間();
            顯示時間();

            Load += MainForm_Load;
            FormClosing += MainForm_FormClosing;
        }

        public OrderPage OrderPage => 點餐頁;
        public OrderManagePage OrderManagePage => 訂單管理頁;
        public MenuManagePage MenuManagePage => 品項管理頁;
        public SalesPage SalesPage => 營收頁;
        public MenuCatalog Catalog => 菜單;
        public OrderCart Cart => 購物車;
        public int 目前頁面 => 目前頁;

        void MainForm_Load(object sender, EventArgs e)
        {
            try
            {
                菜單.Reload(); //成功後由 Changed 事件更新各頁的品項按鈕
            }
            catch (Exception ex)
            {
                MessageBox.Show($"品項資料讀取失敗, 請確認資料庫連線及加料/加味資料後再重新開啟\n{ex.Message}");
                Close();
                return;
            }
            切換頁面(0);
            時鐘.Start();
        }

        void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing && 點餐頁.有未結帳品項)
            {
                if (MessageBox.Show("目前訂單尚未結帳, 確定要關閉嗎?", "關閉確認", MessageBoxButtons.YesNo) != DialogResult.Yes)
                {
                    e.Cancel = true;
                    return;
                }
            }
            時鐘.Stop();
        }

        void 顯示時間()
        {
            lbl時間.Text = DateTime.Now.ToString("MM/dd  HH:mm");
        }

        /// <summary>
        /// 切換到指定頁面 (0:點餐 1:訂單管理 2:品項管理 3:營收)。
        /// 管理頁面未解鎖時先要求密碼, 回到點餐頁時重新鎖定。回傳是否切換成功
        /// </summary>
        public bool 切換頁面(int index)
        {
            if (index != 0 && 已解鎖 == false)
            {
                if (驗證密碼(頁面名稱[index]) == false)
                {
                    return false;
                }
                已解鎖 = true;
            }
            if (index == 0)
            {
                已解鎖 = false;
            }
            目前頁 = index;
            for (int i = 0; i < 頁面.Length; i += 1)
            {
                頁面[i].Visible = i == index;
                UITheme.設定導覽鈕(導覽鈕[i], i == index);
            }
            頁面[index].BringToFront();
            ((IPage)頁面[index]).顯示();
            return true;
        }

        void 更新品項()
        {
            try
            {
                菜單.Reload(); //成功後由 Changed 事件更新品項按鈕
            }
            catch (Exception ex)
            {
                MessageBox.Show($"更新失敗, 請確認資料庫連線\n{ex.Message}");
                return;
            }
            if (目前頁 == 2)
            {
                品項管理頁.顯示();
            }
            MessageBox.Show("品項已更新");
        }
    }
}
