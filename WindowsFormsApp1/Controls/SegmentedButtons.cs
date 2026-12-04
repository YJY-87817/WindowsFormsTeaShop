using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    /// <summary>
    /// 分段按鈕: 一排 (或一列) 等寬的按鈕, 一次只能選一個。
    /// 取代下拉選單, 方便觸控 (甜度、冰塊、杯型、品項類別…)。
    /// </summary>
    public class SegmentedButtons : Panel
    {
        readonly List<Button> 按鈕 = new List<Button>();
        string[] 值 = new string[0];
        int 選取 = -1;
        bool 垂直;

        public event EventHandler SelectedIndexChanged;

        public SegmentedButtons()
        {
            Margin = new Padding(0, 2, 0, 2);
            MinimumSize = new Size(0, UITheme.觸控高度);
            Resize += (s, e) => 排列();
        }

        /// <summary>直向排列 (每個按鈕一列)</summary>
        public bool 直向
        {
            get { return 垂直; }
            set { 垂直 = value; 排列(); }
        }

        /// <summary>直向排列時每個按鈕的高度</summary>
        public int 按鈕高度 { get; set; } = UITheme.觸控高度;

        /// <summary>
        /// 設定選項。顯示文字省略時與值相同 (按鈕上可顯示較短的文字)
        /// </summary>
        public void 設定選項(string[] 選項值, string[] 顯示文字 = null)
        {
            SuspendLayout();
            foreach (Button b in 按鈕)
            {
                Controls.Remove(b);
                b.Dispose();
            }
            按鈕.Clear();
            值 = 選項值;
            for (int i = 0; i < 選項值.Length; i += 1)
            {
                int index = i;
                Button b = new Button
                {
                    Name = $"{Name}_{i}",
                    Text = 顯示文字 != null ? 顯示文字[i] : 選項值[i],
                    Font = UITheme.內文粗,
                    Margin = new Padding(0),
                    TabStop = false,
                };
                b.Click += (s, e) => SelectedIndex = index;
                按鈕.Add(b);
                Controls.Add(b);
            }
            選取 = -1;
            更新外觀();
            排列();
            ResumeLayout();
        }

        /// <summary>修改某個選項按鈕上的文字 (例如類別後面加上品項數)</summary>
        public void 設定顯示文字(int index, string text)
        {
            if (index >= 0 && index < 按鈕.Count) { 按鈕[index].Text = text; }
        }

        public int Count => 值.Length;

        public IReadOnlyList<Button> Buttons => 按鈕;

        public int SelectedIndex
        {
            get { return 選取; }
            set
            {
                if (value < -1 || value >= 值.Length) { throw new ArgumentOutOfRangeException(nameof(value)); }
                if (選取 == value) { return; }
                選取 = value;
                更新外觀();
                SelectedIndexChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        /// <summary>選取的值, 未選取時為空字串</summary>
        public string SelectedValue => 選取 >= 0 ? 值[選取] : "";

        void 更新外觀()
        {
            for (int i = 0; i < 按鈕.Count; i += 1)
            {
                UITheme.設定分段選取(按鈕[i], i == 選取);
            }
        }

        void 排列()
        {
            int n = 按鈕.Count;
            if (n == 0) { return; }
            int 寬 = ClientSize.Width;
            int 高 = ClientSize.Height;
            for (int i = 0; i < n; i += 1)
            {
                if (垂直)
                {
                    按鈕[i].Bounds = new Rectangle(0, i * (按鈕高度 + 6), 寬, 按鈕高度);
                }
                else
                {
                    //平均分配寬度, 最後一個補滿餘數; 相鄰按鈕重疊 1px 讓框線合併
                    int left = 寬 * i / n;
                    int right = 寬 * (i + 1) / n;
                    按鈕[i].Bounds = new Rectangle(left, 0, right - left + (i < n - 1 ? 1 : 0), 高);
                }
            }
        }
    }
}
