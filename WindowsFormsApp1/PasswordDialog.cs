using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    /// <summary>
    /// 管理功能的密碼輸入視窗: 數字鍵盤方便觸控, 也可以直接用鍵盤輸入
    /// </summary>
    public class PasswordDialog : Form
    {
        readonly string 正確密碼;
        readonly TextBox txt密碼;
        readonly Label lbl訊息;

        public PasswordDialog(string 正確密碼, string 功能名稱)
        {
            this.正確密碼 = 正確密碼;
            Text = "管理員密碼";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            ClientSize = new Size(380, 600);
            Font = UITheme.內文;

            TableLayoutPanel 版面 = UITheme.分列(56, 64, 36, 0, 76);
            版面.Padding = new Padding(16);
            版面.Controls.Add(new Label
            {
                Text = $"{功能名稱}\n請輸入管理員密碼",
                Font = UITheme.內文粗,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
            }, 0, 0);
            txt密碼 = new TextBox
            {
                Name = "txt密碼",
                Font = UITheme.金額,
                PasswordChar = '●',
                TextAlign = HorizontalAlignment.Center,
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 8, 0, 0),
            };
            版面.Controls.Add(txt密碼, 0, 1);
            lbl訊息 = new Label { Name = "lbl訊息", Font = UITheme.內文, ForeColor = UITheme.危險, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter };
            版面.Controls.Add(lbl訊息, 0, 2);

            TableLayoutPanel 鍵盤 = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 4, Margin = new Padding(0) };
            for (int i = 0; i < 3; i += 1) { 鍵盤.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3f)); }
            for (int i = 0; i < 4; i += 1) { 鍵盤.RowStyles.Add(new RowStyle(SizeType.Percent, 25)); }
            string[] 鍵 = { "1", "2", "3", "4", "5", "6", "7", "8", "9", "清除", "0", "←" };
            for (int i = 0; i < 鍵.Length; i += 1)
            {
                string k = 鍵[i];
                Button b = UITheme.按鈕($"btn鍵_{i}", k, (s, e) => 按鍵(k));
                b.Font = k.Length == 1 ? UITheme.金額 : UITheme.內文粗;
                鍵盤.Controls.Add(b, i % 3, i / 3);
            }
            版面.Controls.Add(鍵盤, 0, 3);

            TableLayoutPanel 按鈕列 = UITheme.分欄(50, 50);
            Button btn取消 = UITheme.按鈕("btn取消", "取消", (s, e) => { DialogResult = DialogResult.Cancel; Close(); });
            Button btn確定 = UITheme.按鈕("btn確定", "確定", (s, e) => 確認());
            按鈕列.Controls.Add(btn取消, 0, 0);
            按鈕列.Controls.Add(btn確定, 1, 0);
            版面.Controls.Add(按鈕列, 0, 4);

            Controls.Add(版面);
            AcceptButton = btn確定;
            CancelButton = btn取消;
            UITheme.Apply(this);
            Shown += (s, e) => txt密碼.Focus();
        }

        void 按鍵(string k)
        {
            if (k == "清除") { txt密碼.Text = ""; }
            else if (k == "←") { if (txt密碼.Text.Length > 0) { txt密碼.Text = txt密碼.Text.Substring(0, txt密碼.Text.Length - 1); } }
            else { txt密碼.Text += k; }
            lbl訊息.Text = "";
            txt密碼.Focus();
            txt密碼.SelectionStart = txt密碼.Text.Length;
        }

        void 確認()
        {
            if (txt密碼.Text == 正確密碼)
            {
                DialogResult = DialogResult.OK;
                Close();
                return;
            }
            lbl訊息.Text = "密碼錯誤, 請重新輸入";
            txt密碼.Text = "";
            txt密碼.Focus();
        }

        /// <summary>
        /// 顯示密碼視窗, 密碼正確回傳 true
        /// </summary>
        public static bool 驗證(IWin32Window owner, string 正確密碼, string 功能名稱)
        {
            using (PasswordDialog dlg = new PasswordDialog(正確密碼, 功能名稱))
            {
                return dlg.ShowDialog(owner) == DialogResult.OK;
            }
        }
    }
}
