using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    /// <summary>
    /// 統一的介面主題: 配色、按鈕樣式及品項按鈕的選取狀態。
    /// 各表單在 InitializeComponent() 之後呼叫 UITheme.Apply(this) 即可套用。
    /// 版面 (位置、大小、字型) 仍由各表單的 Designer 決定。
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
        public static readonly Color 空位 = Color.FromArgb(238, 233, 225);       // 沒有品項的按鈕

        public enum 按鈕類型 { 主要, 危險, 次要, 品項 }

        /// <summary>
        /// 套用主題到表單及其所有子控制項
        /// </summary>
        public static void Apply(Form form)
        {
            form.BackColor = 背景;
            form.ForeColor = 文字;
            form.StartPosition = FormStartPosition.CenterScreen;
            // 版面為固定座標, 不允許縮放避免控制項錯位
            form.FormBorderStyle = FormBorderStyle.FixedSingle;
            form.MaximizeBox = false;
            套用子控制項(form.Controls);
        }

        static void 套用子控制項(Control.ControlCollection controls)
        {
            foreach (Control c in controls)
            {
                套用(c);
                if (c.HasChildren) { 套用子控制項(c.Controls); }
            }
        }

        static void 套用(Control c)
        {
            if (c is Button btn)
            {
                套用按鈕(btn, 判斷類型(btn));
            }
            else if (c is TabPage page)
            {
                page.BackColor = 卡片;
                page.ForeColor = 文字;
                page.UseVisualStyleBackColor = false;
            }
            else if (c is GroupBox group)
            {
                group.BackColor = 卡片;
                group.ForeColor = 文字;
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
                txt.ForeColor = 是金額欄位(txt) ? 主色_深 : 文字;
                txt.BackColor = 卡片; // ReadOnly 也維持白底, 金額較清楚
            }
            else if (c is ComboBox combo)
            {
                combo.BackColor = 卡片;
                combo.ForeColor = 文字;
            }
            else if (c is CheckBox || c is RadioButton)
            {
                c.ForeColor = 文字;
            }
            else if (c is Label lbl)
            {
                lbl.BackColor = Color.Transparent;
                lbl.ForeColor = 是金額欄位(lbl) ? 主色_深 : 文字;
            }
        }

        static bool 是金額欄位(Control c)
        {
            return c.Name.Contains("總") || c.Name.Contains("杯子") || c.Name.Contains("大小");
        }

        /// <summary>
        /// 依按鈕名稱及文字判斷用途
        /// </summary>
        public static 按鈕類型 判斷類型(Button btn)
        {
            string name = btn.Name;
            string text = btn.Text;
            // 品項按鈕: btn101~btn312
            if (name.Length == 6 && name.StartsWith("btn") && char.IsDigit(name[3]) && char.IsDigit(name[4]) && char.IsDigit(name[5]))
            {
                return 按鈕類型.品項;
            }
            if (text.Contains("刪除") || text.Contains("下架"))
            {
                return 按鈕類型.危險;
            }
            if (text.Contains("結帳") || text.Contains("加入") || text.Contains("新增") || text == "查詢")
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
        /// 設定品項按鈕的外觀: 已選取 / 未選取 / 空位 (Tag 為 null 表示沒有品項)
        /// </summary>
        public static void SetProductSelected(Button btn, bool selected)
        {
            btn.UseVisualStyleBackColor = false;
            btn.FlatStyle = FlatStyle.Flat;
            btn.Cursor = Cursors.Hand;
            if (btn.Tag == null && string.IsNullOrEmpty(btn.Text))
            {
                btn.Enabled = false;
                btn.BackColor = 空位;
                btn.FlatAppearance.BorderSize = 0;
                return;
            }
            btn.Enabled = true;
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
    }
}
