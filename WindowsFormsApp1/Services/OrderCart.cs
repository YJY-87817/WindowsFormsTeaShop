using System;
using System.Collections.Generic;
using WindowsFormsApp1.Models;

namespace WindowsFormsApp1.Services
{
    /// <summary>
    /// 目前正在點的訂單 (尚未結帳)。內容改變時發出 Changed 事件, 讓各畫面同步更新。
    /// </summary>
    public class OrderCart
    {
        readonly List<OrderLine> 品項 = new List<OrderLine>();
        bool 袋子 = false;

        public event EventHandler Changed;

        public IReadOnlyList<OrderLine> Items => 品項;

        public int Count => 品項.Count;

        /// <summary>是否要手提袋</summary>
        public bool 要袋子
        {
            get { return 袋子; }
            set
            {
                if (袋子 != value)
                {
                    袋子 = value;
                    OnChanged();
                }
            }
        }

        /// <summary>訂單總額 (含袋子費用)</summary>
        public int 總額 => PricingRules.訂單總額(品項, 袋子);

        public CupCount 杯數 => CupCount.From(品項);

        public void Add(OrderLine line)
        {
            if (line == null) { throw new ArgumentNullException(nameof(line)); }
            品項.Add(line);
            OnChanged();
        }

        public void RemoveAt(int index)
        {
            品項.RemoveAt(index);
            OnChanged();
        }

        /// <summary>清空品項 (保留袋子設定)</summary>
        public void Clear()
        {
            品項.Clear();
            OnChanged();
        }

        /// <summary>開始下一筆訂單: 清空品項, 預設不要袋子</summary>
        public void Reset()
        {
            品項.Clear();
            袋子 = false;
            OnChanged();
        }

        /// <summary>目前品項的複本 (結帳時使用, 之後修改購物車不影響)</summary>
        public List<OrderLine> Snapshot()
        {
            return new List<OrderLine>(品項);
        }

        void OnChanged()
        {
            Changed?.Invoke(this, EventArgs.Empty);
        }
    }
}
