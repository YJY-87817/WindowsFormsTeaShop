using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    /// <summary>
    /// 統一的介面主題: 配色、字型、觸控尺寸及各種按鈕樣式。
    /// 各頁面建立控制項後呼叫 UITheme.Apply(this) 即可套用。
    /// </summary>
    public static class UITheme
    {
        // ===== 色彩 (茶飲店: 米白底 + 茶綠主色) =====
        public static readonly Color 背景 = Color.FromArgb(247, 243, 236);     // 米白
        public static readonly Color 卡片 = Color.White;                         // 區塊底色
        public static readonly Color 框線 = Color.FromArgb(221, 213, 200);
        public static readonly Color 文字 = Color.FromArgb(51, 43, 36);          // 深咖啡
        public static readonly Color 次要文字 = Color.FromArgb(120, 110, 100);

        public static readonly Color 主色 = Color.FromArgb(46, 125, 90);         // 茶綠
        public static readonly Color 主色_深 = Color.FromArgb(35, 99, 71);
        public static readonly Color 主色_淺 = Color.FromArgb(226, 241, 232);

        public static readonly Color 危險 = Color.FromArgb(192, 57, 43);         // 紅
        public static readonly Color 危險_深 = Color.FromArgb(150, 40, 30);
        public static readonly Color 危險_淺 = Color.FromArgb(252, 235, 232);

        public static readonly Color 選取 = Color.FromArgb(255, 213, 120);       // 已選品項 (琥珀)
        public static readonly Color 選取框 = Color.FromArgb(214, 140, 20);
        public static readonly Color 空位 = Color.FromArgb(238, 233, 225);       // 停用 / 停售

        public static readonly Color 導覽列 = Color.FromArgb(62, 50, 40);        // 深咖啡
        public static readonly Color 導覽列_滑過 = Color.FromArgb(88, 72, 58);

        // ===== 字型及觸控尺寸 =====
        public const string 字型名稱 = "微軟正黑體";
        public const float 內文字級 = 14f;
        public const float 標題字級 = 18f;
        public const float 金額字級 = 24f;

        /// <summary>按鈕、分段按鈕的最小高度 (觸控)</summary>
        public const int 觸控高度 = 56;
        /// <summary>點餐品項按鈕的最小尺寸</summary>
        public static readonly Size 品項按鈕最小 = new Size(150, 90);
        /// <summary>表格每列高度</summary>
        public const int 表格列高 = 44;

        public static Font 字型(float size, bool bold = false)
        {
            return new Font(字型名稱, size, bold ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Point, 136);
        }

        public static readonly Font 內文 = 字型(內文字級);
        public static readonly Font 內文粗 = 字型(內文字級, true);
        public static readonly Font 標題 = 字型(標題字級, true);
        public static readonly Font 金額 = 字型(金額字級, true);
        public static readonly Font 小字 = 字型(11f);

        public enum 按鈕類型 { 主要, 危險, 次要, 品項, 不套用 }

        /// <summary>
        /// 套用主題到控制項 (表單或頁面) 及其所有子控制項
        /// </summary>
        public static void Apply(Control root)
        {
            if (root is Form form)
            {
                form.BackColor = 背景;
                form.ForeColor = 文字;
                if (form.Font.Name != 字型名稱) { form.Font = 內文; }
            }
            else
            {
                套用(root);
            }
            套用子控制項(root.Controls);
        }

        static void 套用子控制項(Control.ControlCollection controls)
        {
            foreach (Control c in controls)
            {
                套用(c);
                if (c.HasChildren && !(c is SegmentedButtons)) { 套用子控制項(c.Controls); }
            }
        }

        static void 套用(Control c)
        {
            if (c is Button btn)
            {
                按鈕類型 類型 = 判斷類型(btn);
                if (類型 != 按鈕類型.不套用) { 套用按鈕(btn, 類型); }
            }
            else if (c is DataGridView grid)
            {
                套用表格(grid);
            }
            else if (c is ListBox list)
            {
                list.BackColor = 卡片;
                list.ForeColor = 文字;
                list.BorderStyle = BorderStyle.FixedSingle;
            }
            else if (c is TextBox txt)
            {
                txt.BorderStyle = BorderStyle.FixedSingle;
                txt.ForeColor = 文字;
                txt.BackColor = 卡片; // ReadOnly 也維持白底
            }
            else if (c is ComboBox combo)
            {
                combo.BackColor = 卡片;
                combo.ForeColor = 文字;
                combo.FlatStyle = FlatStyle.Flat;
            }
            else if (c is CheckBox chk && chk.Appearance == Appearance.Button)
            {
                套用切換鈕(chk);
            }
            else if (c is CheckBox || c is RadioButton)
            {
                c.ForeColor = 文字;
            }
            else if (c is Label lbl)
            {
                lbl.BackColor = Color.Transparent;
                if (lbl.ForeColor == Control.DefaultForeColor) { lbl.ForeColor = 文字; }
            }
        }

        /// <summary>
        /// 依按鈕名稱及文字判斷用途
        /// </summary>
        public static 按鈕類型 判斷類型(Button btn)
        {
            if (btn.Name.StartsWith("btn品項"))
            {
                return 按鈕類型.品項;
            }
            if (btn.Name.StartsWith("nav") || btn.Parent is SegmentedButtons)
            {
                return 按鈕類型.不套用; //導覽列及分段按鈕自行設定外觀
            }
            string text = btn.Text;
            if (text.Contains("刪除") || text.Contains("下架") || text.Contains("清空"))
            {
                return 按鈕類型.危險;
            }
            if (text.Contains("結帳") || text.Contains("加入") || text.Contains("新增") || text.Contains("查詢") || text == "確定")
            {
                return 按鈕類型.主要;
            }
            return 按鈕類型.次要;
        }

        public static void 套用按鈕(Button btn, 按鈕類型 類型)
        {
            btn.UseVisualStyleBackColor = false;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.Cursor = Cursors.Hand;
            switch (類型)
            {
                case 按鈕類型.主要:
                    設定顏色(btn, 主色, Color.White, 主色, 主色_深);
                    break;
                case 按鈕類型.危險:
                    設定顏色(btn, 卡片, 危險, 危險, 危險_淺);
                    break;
                case 按鈕類型.品項:
                    SetProductSelected(btn, false);
                    break;
                default:
                    設定顏色(btn, 卡片, 文字, 框線, 主色_淺);
                    break;
            }
        }

        static void 設定顏色(Button btn, Color 底色, Color 字色, Color 框色, Color 滑過)
        {
            btn.BackColor = 底色;
            btn.ForeColor = 字色;
            btn.FlatAppearance.BorderColor = 框色;
            btn.FlatAppearance.MouseOverBackColor = 滑過;
            btn.FlatAppearance.MouseDownBackColor = 滑過;
        }

        /// <summary>
        /// 分段按鈕 / 導覽列以外的切換鈕 (CheckBox.Appearance = Button): 勾選時茶綠底
        /// </summary>
        public static void 套用切換鈕(CheckBox chk)
        {
            chk.FlatStyle = FlatStyle.Flat;
            chk.Cursor = Cursors.Hand;
            chk.TextAlign = ContentAlignment.MiddleCenter;
            chk.FlatAppearance.BorderColor = 主色;
            chk.FlatAppearance.CheckedBackColor = 主色;
            if (!(chk.Tag is string tag && tag == 切換鈕標記))
            {
                chk.Tag = 切換鈕標記;
                chk.CheckedChanged += (s, e) => 更新切換鈕(chk);
            }
            更新切換鈕(chk);
        }

        const string 切換鈕標記 = "切換鈕";

        static void 更新切換鈕(CheckBox chk)
        {
            chk.BackColor = chk.Checked ? 主色 : 卡片;
            chk.ForeColor = chk.Checked ? Color.White : 文字;
            chk.FlatAppearance.MouseOverBackColor = chk.Checked ? 主色_深 : 主色_淺;
        }

        /// <summary>
        /// 分段按鈕中一個選項的外觀
        /// </summary>
        public static void 設定分段選取(Button btn, bool selected)
        {
            btn.UseVisualStyleBackColor = false;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.Cursor = Cursors.Hand;
            if (selected)
            {
                設定顏色(btn, 主色, Color.White, 主色_深, 主色_深);
            }
            else
            {
                設定顏色(btn, 卡片, 文字, 框線, 主色_淺);
            }
        }

        /// <summary>
        /// 頂端導覽列按鈕: 目前頁面為茶綠底
        /// </summary>
        public static void 設定導覽鈕(Button btn, bool 目前頁面)
        {
            btn.UseVisualStyleBackColor = false;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;
            btn.ForeColor = Color.White;
            btn.BackColor = 目前頁面 ? 主色 : 導覽列;
            btn.FlatAppearance.MouseOverBackColor = 目前頁面 ? 主色 : 導覽列_滑過;
            btn.FlatAppearance.MouseDownBackColor = 主色_深;
        }

        /// <summary>
        /// 表格: 白底、列高加大方便觸控、整列選取
        /// </summary>
        public static void 套用表格(DataGridView grid)
        {
            grid.BackgroundColor = 卡片;
            grid.BorderStyle = BorderStyle.FixedSingle;
            grid.GridColor = 框線;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = 主色_淺;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = 文字;
            grid.ColumnHeadersDefaultCellStyle.Font = 內文粗;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = 主色_淺;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = 表格列高;
            grid.DefaultCellStyle.BackColor = 卡片;
            grid.DefaultCellStyle.ForeColor = 文字;
            grid.DefaultCellStyle.Font = 內文;
            grid.DefaultCellStyle.SelectionBackColor = 選取;
            grid.DefaultCellStyle.SelectionForeColor = 文字;
            grid.RowTemplate.Height = 表格列高;
            grid.RowHeadersVisible = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.ReadOnly = true;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        /// <summary>
        /// 設定品項按鈕的外觀: 已選取 / 未選取
        /// </summary>
        public static void SetProductSelected(Button btn, bool selected)
        {
            btn.UseVisualStyleBackColor = false;
            btn.FlatStyle = FlatStyle.Flat;
            btn.Cursor = Cursors.Hand;
            if (selected)
            {
                btn.BackColor = 選取;
                btn.ForeColor = 文字;
                btn.FlatAppearance.BorderSize = 3;
                btn.FlatAppearance.BorderColor = 選取框;
                btn.FlatAppearance.MouseOverBackColor = 選取;
                btn.FlatAppearance.MouseDownBackColor = 選取;
            }
            else
            {
                btn.BackColor = 卡片;
                btn.ForeColor = 文字;
                btn.FlatAppearance.BorderSize = 1;
                btn.FlatAppearance.BorderColor = 框線;
                btn.FlatAppearance.MouseOverBackColor = 主色_淺;
                btn.FlatAppearance.MouseDownBackColor = 主色_淺;
            }
        }

        // ===== 版面輔助 =====

        /// <summary>區塊標題文字</summary>
        public static Label 區塊標題(string text)
        {
            return new Label
            {
                Text = text,
                Font = 標題,
                AutoSize = false,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = new Padding(0),
            };
        }

        /// <summary>觸控尺寸的按鈕 (樣式由 Apply 依文字決定)</summary>
        public static Button 按鈕(string name, string text, EventHandler click = null)
        {
            Button btn = new Button
            {
                Name = name,
                Text = text,
                Font = 內文粗,
                Dock = DockStyle.Fill,
                MinimumSize = new Size(0, 觸控高度),
                Margin = new Padding(4),
            };
            if (click != null) { btn.Click += click; }
            return btn;
        }

        /// <summary>白底卡片區塊 (內距 12)</summary>
        public static Panel 卡片區塊()
        {
            return new Panel
            {
                BackColor = 卡片,
                Dock = DockStyle.Fill,
                Padding = new Padding(12),
                Margin = new Padding(6),
            };
        }

        /// <summary>
        /// 清單: 每列加高方便觸控, 選取列為琥珀色
        /// </summary>
        public static ListBox 觸控清單(string name)
        {
            ListBox list = new ListBox
            {
                Name = name,
                Font = 內文,
                Dock = DockStyle.Fill,
                DrawMode = DrawMode.OwnerDrawFixed,
                ItemHeight = 48,
                IntegralHeight = false,
                Margin = new Padding(0, 4, 0, 4),
            };
            list.DrawItem += (s, e) =>
            {
                if (e.Index < 0) { return; }
                bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
                using (Brush bg = new SolidBrush(selected ? 選取 : (e.Index % 2 == 0 ? 卡片 : 背景)))
                {
                    e.Graphics.FillRectangle(bg, e.Bounds);
                }
                Rectangle r = new Rectangle(e.Bounds.X + 8, e.Bounds.Y, e.Bounds.Width - 16, e.Bounds.Height);
                TextRenderer.DrawText(e.Graphics, list.Items[e.Index].ToString(), list.Font, r, 文字,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
            };
            return list;
        }

        /// <summary>數字卡片 (營收頁): 上方說明, 下方大字數值</summary>
        public static Panel 數字卡片(string 說明, out Label 數值, string name)
        {
            Panel p = 卡片區塊();
            Label 值 = new Label
            {
                Name = name,
                Text = "0",
                Font = 金額,
                ForeColor = 主色_深,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
            };
            Label 標 = new Label
            {
                Text = 說明,
                Font = 內文,
                ForeColor = 次要文字,
                Dock = DockStyle.Top,
                Height = 32,
            };
            p.Controls.Add(值);
            p.Controls.Add(標);
            數值 = 值;
            return p;
        }

        /// <summary>
        /// 依比例分欄的表格版面 (每欄 %)
        /// </summary>
        public static TableLayoutPanel 分欄(params float[] 百分比)
        {
            TableLayoutPanel t = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 百分比.Length,
                RowCount = 1,
                Margin = new Padding(0),
                Padding = new Padding(0),
            };
            foreach (float p in 百分比)
            {
                t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, p));
            }
            t.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            return t;
        }

        /// <summary>
        /// 由上到下的表格版面: 正數為固定高度 (px), 0 為填滿剩餘空間 (平均分配)
        /// </summary>
        public static TableLayoutPanel 分列(params int[] 高度)
        {
            TableLayoutPanel t = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 高度.Length,
                Margin = new Padding(0),
                Padding = new Padding(0),
            };
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            int 填滿數 = Math.Max(1, Array.FindAll(高度, h => h <= 0).Length);
            foreach (int h in 高度)
            {
                t.RowStyles.Add(h > 0 ? new RowStyle(SizeType.Absolute, h) : new RowStyle(SizeType.Percent, 100f / 填滿數));
            }
            return t;
        }
    }
}
