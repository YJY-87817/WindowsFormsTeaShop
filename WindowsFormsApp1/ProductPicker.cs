using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using WindowsFormsApp1.Models;
using WindowsFormsApp1.Services;

namespace WindowsFormsApp1
{
    /// <summary>
    /// 點餐選擇區的共用邏輯 (點餐畫面與訂單查詢共用):
    /// 品項按鈕、甜度、冰塊、加料、加味、大小杯、環保杯、杯數及單品總價。
    /// 綁定表單上既有的控制項, 由這裡處理它們的事件。
    /// </summary>
    public class ProductPicker
    {
        public static readonly string[] 甜度選項 = { "正常糖", "半糖", "微糖", "無糖" };
        public static readonly string[] 冰塊選項 = { "正常冰", "少冰", "微冰", "去冰" };
        const int 預設甜度 = 3; //無糖
        const int 預設冰塊 = 1; //少冰

        static readonly MenuCategory[] 各頁類別 = { MenuCategory.茶, MenuCategory.奶茶, MenuCategory.無咖啡因 };

        readonly MenuCatalog 菜單;
        readonly List<Button>[] 各頁按鈕;
        readonly TabControl tabControl;
        readonly ComboBox combo甜度, combo冰塊, combo加料, combo加味;
        readonly Label lbl加味;
        readonly TextBox txt杯數, txt單品總價;
        readonly CheckBox chk環保杯;
        readonly RadioButton radio大杯;

        /// <summary>各頁 Designer 按鈕的原始位置</summary>
        readonly List<Rectangle>[] 原有按鈕位置;

        Product 選取品項 = null;
        int 杯數 = 1;

        public ProductPicker(MenuCatalog 菜單, TabControl tabControl, List<Button>[] 各頁按鈕,
            ComboBox combo甜度, ComboBox combo冰塊, ComboBox combo加料, ComboBox combo加味, Label lbl加味,
            TextBox txt杯數, Button btn加杯, Button btn減杯,
            CheckBox chk環保杯, RadioButton radio大杯, TextBox txt單品總價)
        {
            if (各頁按鈕.Length != 各頁類別.Length)
            {
                throw new ArgumentException($"需要 {各頁類別.Length} 頁的品項按鈕", nameof(各頁按鈕));
            }
            this.菜單 = 菜單;
            this.tabControl = tabControl;
            this.各頁按鈕 = 各頁按鈕;
            原有按鈕位置 = Array.ConvertAll(各頁按鈕, list => list.ConvertAll(b => b.Bounds));
            this.combo甜度 = combo甜度;
            this.combo冰塊 = combo冰塊;
            this.combo加料 = combo加料;
            this.combo加味 = combo加味;
            this.lbl加味 = lbl加味;
            this.txt杯數 = txt杯數;
            this.chk環保杯 = chk環保杯;
            this.radio大杯 = radio大杯;
            this.txt單品總價 = txt單品總價;

            tabControl.SelectedIndexChanged += (s, e) => 切換頁籤();
            combo加料.SelectedIndexChanged += (s, e) => 計算單品總價();
            combo加味.SelectedIndexChanged += (s, e) => 計算單品總價();
            chk環保杯.CheckedChanged += (s, e) => 計算單品總價();
            radio大杯.CheckedChanged += (s, e) => 計算單品總價(); //選小杯時大杯也會變更
            txt杯數.TextChanged += (s, e) => 杯數變更();
            btn加杯.Click += (s, e) => 設定杯數(杯數 + 1);
            btn減杯.Click += (s, e) => 設定杯數(杯數 - 1);
        }

        /// <summary>目前是否有點選品項</summary>
        public bool 已選品項 => 選取品項 != null;

        /// <summary>
        /// 依 MenuCatalog 重新產生品項按鈕及下拉選單, 並清除目前選擇
        /// </summary>
        public void 品項更新()
        {
            for (int page = 0; page < 各頁按鈕.Length; page += 1)
            {
                List<Product> 品項 = 菜單.飲品Of(各頁類別[page]);
                調整按鈕數(page, 品項.Count);
                List<Button> 按鈕 = 各頁按鈕[page];
                for (int i = 0; i < 按鈕.Count; i += 1)
                {
                    Button btn = 按鈕[i];
                    btn.Click -= 品項按鈕_Click;
                    if (i < 品項.Count)
                    {
                        btn.Text = $"{品項[i].名稱}\n{品項[i].價格}元";
                        btn.Tag = 品項[i];
                        btn.Click += 品項按鈕_Click;
                    }
                    else
                    {
                        btn.Text = string.Empty;
                        btn.Tag = null;
                    }
                }
            }

            combo甜度.Items.Clear();
            combo甜度.Items.AddRange(甜度選項);
            combo冰塊.Items.Clear();
            combo冰塊.Items.AddRange(冰塊選項);
            combo加料.Items.Clear();
            菜單.加料.ForEach(x => combo加料.Items.Add(x.名稱));
            combo加味.Items.Clear();
            菜單.加味.ForEach(x => combo加味.Items.Add(x.名稱));

            清除選擇內容();
        }

        /// <summary>
        /// 品項比 Designer 上的按鈕多時, 依相同的排列方式增加按鈕並讓頁籤垂直捲動
        /// (欄寬略為縮小, 讓出垂直捲軸的空間); 品項變少時移除增加的按鈕並還原 Designer 的位置
        /// </summary>
        void 調整按鈕數(int page, int 需要數量)
        {
            List<Button> 按鈕 = 各頁按鈕[page];
            List<Rectangle> 原位置 = 原有按鈕位置[page];
            int 原有 = 原位置.Count;
            if (原有 == 0 || 按鈕[0].Parent == null)
            {
                return;
            }
            Control 容器 = 按鈕[0].Parent;
            ScrollableControl 可捲動 = 容器 as ScrollableControl;
            容器.SuspendLayout();
            if (可捲動 != null)
            {
                可捲動.AutoScrollPosition = Point.Empty;
                可捲動.AutoScroll = false;
            }

            //移除不再需要的動態按鈕, 並還原 Designer 按鈕
            for (int i = 按鈕.Count - 1; i >= Math.Max(原有, 需要數量); i -= 1)
            {
                Button btn = 按鈕[i];
                btn.Click -= 品項按鈕_Click;
                容器.Controls.Remove(btn);
                btn.Dispose();
                按鈕.RemoveAt(i);
            }
            for (int i = 0; i < 原有; i += 1)
            {
                按鈕[i].Bounds = 原位置[i];
            }

            if (需要數量 > 原有)
            {
                //由 Designer 按鈕的位置推算欄數及間距
                Rectangle 第一個 = 原位置[0];
                int 欄數 = 原位置.FindAll(r => r.Top == 第一個.Top).Count;
                int 欄距 = 欄數 > 1 ? 原位置[1].Left - 第一個.Left : 第一個.Width + 6;
                int 列距 = 原有 > 欄數 ? 原位置[欄數].Top - 第一個.Top : 第一個.Height + 6;
                int 間隔 = 欄距 - 第一個.Width;
                int 可用寬 = 容器.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 第一個.Left * 2;
                int 欄寬 = Math.Min(第一個.Width, (可用寬 - 間隔 * (欄數 - 1)) / 欄數);

                for (int i = 按鈕.Count; i < 需要數量; i += 1)
                {
                    Button btn = new Button
                    {
                        Font = 按鈕[0].Font,
                        Name = $"btn動態{page + 1}_{i + 1}",
                        TabIndex = 按鈕[0].TabIndex + i,
                    };
                    容器.Controls.Add(btn);
                    按鈕.Add(btn);
                }
                for (int i = 0; i < 按鈕.Count; i += 1)
                {
                    按鈕[i].Bounds = new Rectangle(第一個.Left + (i % 欄數) * (欄寬 + 間隔),
                        第一個.Top + (i / 欄數) * 列距, 欄寬, 第一個.Height);
                }
                if (可捲動 != null)
                {
                    可捲動.AutoScroll = true;
                }
            }
            容器.ResumeLayout();
        }

        /// <summary>
        /// 取消點選品項, 選項回到預設值
        /// </summary>
        public void 清除選擇內容()
        {
            選取品項 = null;
            foreach (List<Button> 按鈕 in 各頁按鈕)
            {
                按鈕.ForEach(b => UITheme.SetProductSelected(b, false)); //空位按鈕停用
            }
            if (combo甜度.Items.Count > 預設甜度) { combo甜度.SelectedIndex = 預設甜度; }
            if (combo冰塊.Items.Count > 預設冰塊) { combo冰塊.SelectedIndex = 預設冰塊; }
            if (combo加料.Items.Count > 0) { combo加料.SelectedIndex = 0; }
            if (combo加味.Items.Count > 0) { combo加味.SelectedIndex = 0; }
            chk環保杯.Checked = false;
            radio大杯.Checked = true;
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
            return OrderLine.Create(選取品項.名稱, 選取品項.價格, radio大杯.Checked, chk環保杯.Checked, 杯數,
                combo甜度.Text, combo冰塊.Text,
                加料.名稱, 加料.價格, 加味.名稱, 加味.價格);
        }

        void 品項按鈕_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            foreach (List<Button> 按鈕 in 各頁按鈕)
            {
                按鈕.ForEach(b => UITheme.SetProductSelected(b, false));
            }
            UITheme.SetProductSelected(btn, true);
            選取品項 = (Product)btn.Tag;
            計算單品總價();
        }

        void 切換頁籤()
        {
            //加味只有茶類可選
            bool 可加味 = tabControl.SelectedIndex == 0;
            combo加味.Visible = 可加味;
            lbl加味.Visible = 可加味;
            清除選擇內容();
        }

        void 設定杯數(int n)
        {
            if (n < 1) { n = 1; }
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
                設定杯數(1);
                return;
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
            txt單品總價.Text = (line == null) ? "0" : line.小計.ToString();
        }

        static Product 選取的(ComboBox combo, List<Product> list)
        {
            int idx = combo.SelectedIndex;
            return (idx >= 0 && idx < list.Count) ? list[idx] : list[0]; //預設第一筆「不加」
        }
    }
}
