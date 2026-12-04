using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using WindowsFormsApp1.Models;
using WindowsFormsApp1.Services;

namespace WindowsFormsApp1
{
    /// <summary>
    /// 點餐選擇區 (點餐頁與訂單管理頁共用)。建立兩個區塊, 由頁面決定放在哪裡:
    /// <list type="bullet">
    /// <item>品項面板: 茶類 / 奶茶類 / 無咖啡因 全部放在同一個可捲動區域, 依寬度自動決定欄數</item>
    /// <item>選項面板: 杯型、環保杯、甜度、冰塊 (分段按鈕), 加料、特調 (下拉), 杯數及小計</item>
    /// </list>
    /// </summary>
    public class ProductPicker
    {
        public static readonly string[] 甜度選項 = { "正常糖", "半糖", "微糖", "無糖" };
        public static readonly string[] 冰塊選項 = { "正常冰", "少冰", "微冰", "去冰" };
        static readonly string[] 甜度按鈕 = { "正常", "半糖", "微糖", "無糖" };
        static readonly string[] 冰塊按鈕 = { "正常", "少冰", "微冰", "去冰" };
        const int 預設甜度 = 3; //無糖
        const int 預設冰塊 = 1; //少冰

        static readonly MenuCategory[] 顯示類別 = { MenuCategory.茶, MenuCategory.奶茶, MenuCategory.無咖啡因 };
        public static string 類別名稱(MenuCategory c)
        {
            switch (c)
            {
                case MenuCategory.茶: return "茶類";
                case MenuCategory.奶茶: return "奶茶類";
                case MenuCategory.無咖啡因: return "無咖啡因";
                case MenuCategory.加料: return "加料";
                default: return "特調";
            }
        }

        const int 間距 = 10;
        const int 標題高度 = 44;

        readonly MenuCatalog 菜單;
        readonly Panel 捲動區;
        readonly Panel 內容;
        readonly List<Label> 類別標題 = new List<Label>();
        readonly List<Button> 品項按鈕 = new List<Button>();

        public Control 品項面板 => 捲動區;
        public TableLayoutPanel 選項面板 { get; }

        public SegmentedButtons seg杯型 { get; }
        public SegmentedButtons seg環保杯 { get; }
        public SegmentedButtons seg甜度 { get; }
        public SegmentedButtons seg冰塊 { get; }
        public ComboBox combo加料 { get; }
        public ComboBox combo加味 { get; }
        public TextBox txt杯數 { get; }
        public Button btn加杯 { get; }
        public Button btn減杯 { get; }
        public Label lbl小計 { get; }
        readonly Label lbl加味;

        Product 選取品項 = null;
        int 杯數 = 1;

        /// <summary>點選品項或改變選項時觸發</summary>
        public event EventHandler 選擇改變;

        public ProductPicker(MenuCatalog 菜單)
        {
            this.菜單 = 菜單;

            // ---- 品項面板 ----
            捲動區 = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = UITheme.背景, Margin = new Padding(6) };
            內容 = new Panel { Location = Point.Empty, BackColor = UITheme.背景 };
            捲動區.Controls.Add(內容);
            捲動區.Resize += (s, e) => 排列品項();

            // ---- 選項面板 ----
            seg杯型 = new SegmentedButtons { Name = "seg杯型", Dock = DockStyle.Fill };
            seg杯型.設定選項(new[] { "大杯", "小杯" });
            seg環保杯 = new SegmentedButtons { Name = "seg環保杯", Dock = DockStyle.Fill };
            seg環保杯.設定選項(new[] { "一般杯", "環保杯" });
            seg甜度 = new SegmentedButtons { Name = "seg甜度", Dock = DockStyle.Fill };
            seg甜度.設定選項(甜度選項, 甜度按鈕);
            seg冰塊 = new SegmentedButtons { Name = "seg冰塊", Dock = DockStyle.Fill };
            seg冰塊.設定選項(冰塊選項, 冰塊按鈕);
            combo加料 = 下拉("combo加料");
            combo加味 = 下拉("combo加味");

            txt杯數 = new TextBox
            {
                Name = "txt杯數",
                Font = UITheme.金額,
                TextAlign = HorizontalAlignment.Center,
                Dock = DockStyle.Fill,
                Text = "1",
                Margin = new Padding(6, 6, 6, 0),
            };
            btn減杯 = new Button { Name = "btn減杯", Text = "−", Font = UITheme.金額, Dock = DockStyle.Fill, Margin = new Padding(0) };
            btn加杯 = new Button { Name = "btn加杯", Text = "+", Font = UITheme.金額, Dock = DockStyle.Fill, Margin = new Padding(0) };
            TableLayoutPanel 杯數列 = UITheme.分欄(30, 40, 30);
            杯數列.Controls.Add(btn減杯, 0, 0);
            杯數列.Controls.Add(txt杯數, 1, 0);
            杯數列.Controls.Add(btn加杯, 2, 0);

            lbl小計 = new Label
            {
                Name = "lbl小計",
                Font = UITheme.金額,
                ForeColor = UITheme.主色_深,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight,
                Text = "0 元",
            };
            lbl加味 = 選項標題("特調");

            選項面板 = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                AutoScroll = true,
                Padding = new Padding(0),
                Margin = new Padding(0),
            };
            選項面板.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 64));
            選項面板.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            加入選項列(選項標題("杯型"), seg杯型);
            加入選項列(選項標題("杯子"), seg環保杯);
            加入選項列(選項標題("甜度"), seg甜度);
            加入選項列(選項標題("冰塊"), seg冰塊);
            加入選項列(選項標題("加料"), combo加料);
            加入選項列(lbl加味, combo加味);
            加入選項列(選項標題("杯數"), 杯數列);
            加入選項列(選項標題("小計"), lbl小計);
            選項面板.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); //剩餘空間
            選項面板.RowCount += 1;

            seg杯型.SelectedIndexChanged += (s, e) => 計算單品總價();
            seg環保杯.SelectedIndexChanged += (s, e) => 計算單品總價();
            seg甜度.SelectedIndexChanged += (s, e) => 計算單品總價();
            seg冰塊.SelectedIndexChanged += (s, e) => 計算單品總價();
            combo加料.SelectedIndexChanged += (s, e) => 計算單品總價();
            combo加味.SelectedIndexChanged += (s, e) => 計算單品總價();
            txt杯數.TextChanged += (s, e) => 杯數變更();
            txt杯數.Leave += (s, e) => { if (txt杯數.Text == "") { 設定杯數(1); } };
            btn加杯.Click += (s, e) => 設定杯數(杯數 + 1);
            btn減杯.Click += (s, e) => 設定杯數(杯數 - 1);
        }

        static ComboBox 下拉(string name)
        {
            return new ComboBox
            {
                Name = name,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = UITheme.內文粗,
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 12, 0, 8),
                ItemHeight = 32,
                DropDownHeight = 400,
            };
        }

        static Label 選項標題(string text)
        {
            return new Label
            {
                Text = text,
                Font = UITheme.內文,
                ForeColor = UITheme.次要文字,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
            };
        }

        void 加入選項列(Control 標題, Control 內容控制項)
        {
            int row = 選項面板.RowCount;
            選項面板.RowCount = row + 1;
            選項面板.RowStyles.Add(new RowStyle(SizeType.Absolute, UITheme.觸控高度 + 8));
            選項面板.Controls.Add(標題, 0, row);
            選項面板.Controls.Add(內容控制項, 1, row);
        }

        /// <summary>目前是否有點選品項</summary>
        public bool 已選品項 => 選取品項 != null;

        /// <summary>目前點選的品項, 未點選時為 null</summary>
        public Product 選取的品項 => 選取品項;

        /// <summary>目前選擇的小計, 未點選品項時為 0</summary>
        public int 單品總價 { get; private set; }

        /// <summary>品項面板上的品項按鈕 (依類別及 id 排序)</summary>
        public IReadOnlyList<Button> 品項按鈕清單 => 品項按鈕;

        /// <summary>
        /// 依 MenuCatalog 重新產生品項按鈕及下拉選單, 並清除目前選擇
        /// </summary>
        public void 品項更新()
        {
            內容.SuspendLayout();
            foreach (Control c in 類別標題) { 內容.Controls.Remove(c); c.Dispose(); }
            foreach (Button b in 品項按鈕) { 內容.Controls.Remove(b); b.Dispose(); }
            類別標題.Clear();
            品項按鈕.Clear();

            foreach (MenuCategory 類別 in 顯示類別)
            {
                List<Product> 品項 = 菜單.飲品Of(類別);
                Label 標題 = new Label
                {
                    Name = $"lbl類別_{類別}",
                    Text = $"{類別名稱(類別)}  ({品項.Count})",
                    Font = UITheme.標題,
                    ForeColor = UITheme.主色_深,
                    TextAlign = ContentAlignment.BottomLeft,
                    Tag = 類別,
                };
                類別標題.Add(標題);
                內容.Controls.Add(標題);
                foreach (Product p in 品項)
                {
                    Button btn = new Button
                    {
                        Name = $"btn品項_{類別}_{p.Id}",
                        Text = $"{p.名稱}\n{p.價格}元",
                        Font = UITheme.內文粗,
                        Tag = p,
                        TabStop = false,
                    };
                    UITheme.SetProductSelected(btn, false);
                    btn.Click += 品項按鈕_Click;
                    品項按鈕.Add(btn);
                    內容.Controls.Add(btn);
                }
            }
            內容.ResumeLayout();
            排列品項();

            combo加料.Items.Clear();
            菜單.加料.ForEach(x => combo加料.Items.Add(加購文字(x)));
            combo加味.Items.Clear();
            菜單.加味.ForEach(x => combo加味.Items.Add(加購文字(x)));

            清除選擇內容();
        }

        static string 加購文字(Product p)
        {
            return p.名稱 == "" ? "不加" : $"{p.名稱} +{p.價格}元";
        }

        /// <summary>
        /// 依面板寬度排列品項按鈕: 每個類別一個標題, 按鈕排成等寬格狀
        /// </summary>
        void 排列品項()
        {
            //固定預留捲軸寬度, 避免捲軸出現/消失時欄數來回變動
            int 可用寬 = Math.Max(UITheme.品項按鈕最小.Width, 捲動區.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 2);
            int 欄數 = Math.Max(1, (可用寬 + 間距) / (UITheme.品項按鈕最小.Width + 間距));
            int 欄寬 = (可用寬 - 間距 * (欄數 - 1)) / 欄數;
            int 列高 = UITheme.品項按鈕最小.Height;

            內容.SuspendLayout();
            int y = 0;
            int 按鈕索引 = 0;
            foreach (Label 標題 in 類別標題)
            {
                MenuCategory 類別 = (MenuCategory)標題.Tag;
                標題.Bounds = new Rectangle(0, y, 可用寬, 標題高度);
                y += 標題高度 + 4;
                int n = 菜單.飲品Of(類別).Count;
                for (int i = 0; i < n; i += 1, 按鈕索引 += 1)
                {
                    品項按鈕[按鈕索引].Bounds = new Rectangle((i % 欄數) * (欄寬 + 間距), y + (i / 欄數) * (列高 + 間距), 欄寬, 列高);
                }
                int 列數 = (n + 欄數 - 1) / 欄數;
                y += 列數 * (列高 + 間距) + 間距;
            }
            內容.Size = new Size(可用寬, Math.Max(y, 1));
            內容.ResumeLayout();
        }

        /// <summary>
        /// 取消點選品項, 選項回到預設值
        /// </summary>
        public void 清除選擇內容()
        {
            選取品項 = null;
            品項按鈕.ForEach(b => UITheme.SetProductSelected(b, false));
            seg杯型.SelectedIndex = 0;
            seg環保杯.SelectedIndex = 0;
            seg甜度.SelectedIndex = 預設甜度;
            seg冰塊.SelectedIndex = 預設冰塊;
            if (combo加料.Items.Count > 0) { combo加料.SelectedIndex = 0; }
            if (combo加味.Items.Count > 0) { combo加味.SelectedIndex = 0; }
            設定可加味(true);
            設定杯數(1);
            計算單品總價();
        }

        /// <summary>
        /// 依目前的選擇建立訂單品項, 沒有點選品項時回傳 null
        /// </summary>
        public OrderLine 建立品項()
        {
            if (選取品項 == null)
            {
                return null;
            }
            Product 加料 = 選取的(combo加料, 菜單.加料);
            Product 加味 = 選取的(combo加味, 菜單.加味);
            return OrderLine.Create(選取品項.名稱, 選取品項.價格, seg杯型.SelectedIndex == 0, seg環保杯.SelectedIndex == 1, 杯數,
                seg甜度.SelectedValue, seg冰塊.SelectedValue,
                加料.名稱, 加料.價格, 加味.名稱, 加味.價格);
        }

        /// <summary>點選一個品項 (等同按下品項按鈕)</summary>
        public void 點選(Button btn)
        {
            品項按鈕.ForEach(b => UITheme.SetProductSelected(b, false));
            UITheme.SetProductSelected(btn, true);
            選取品項 = (Product)btn.Tag;
            //特調 (加味) 只有茶類可選
            設定可加味(選取品項.類別 == MenuCategory.茶);
            計算單品總價();
        }

        void 品項按鈕_Click(object sender, EventArgs e)
        {
            點選((Button)sender);
        }

        void 設定可加味(bool 可加味)
        {
            if (!可加味 && combo加味.Items.Count > 0)
            {
                combo加味.SelectedIndex = 0;
            }
            combo加味.Enabled = 可加味;
            lbl加味.Text = 可加味 ? "特調" : "特調\n(限茶)";
            lbl加味.Font = 可加味 ? UITheme.內文 : UITheme.小字;
        }

        void 設定杯數(int n)
        {
            if (n < 1) { n = 1; }
            if (n > 99) { n = 99; }
            杯數 = n;
            if (txt杯數.Text != n.ToString())
            {
                txt杯數.Text = n.ToString(); //會觸發 杯數變更()
            }
            else
            {
                計算單品總價();
            }
        }

        void 杯數變更()
        {
            int n;
            if (txt杯數.Text == "")
            {
                return; //輸入中, 離開欄位前不處理
            }
            if (Int32.TryParse(txt杯數.Text, out n) == false || n <= 0 || n >= 100)
            {
                MessageBox.Show("杯數輸入錯誤, 請輸入(1-99)杯");
                設定杯數(1);
                return;
            }
            杯數 = n;
            計算單品總價();
        }

        void 計算單品總價()
        {
            OrderLine line = 建立品項();
            單品總價 = (line == null) ? 0 : line.小計;
            lbl小計.Text = $"{單品總價} 元";
            選擇改變?.Invoke(this, EventArgs.Empty);
        }

        static Product 選取的(ComboBox combo, List<Product> list)
        {
            int idx = combo.SelectedIndex;
            return (idx >= 0 && idx < list.Count) ? list[idx] : list[0]; //預設第一筆「不加」
        }
    }
}
