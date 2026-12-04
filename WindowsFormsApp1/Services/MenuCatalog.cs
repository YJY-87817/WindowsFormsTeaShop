using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using WindowsFormsApp1.Data;
using WindowsFormsApp1.Models;

namespace WindowsFormsApp1.Services
{
    /// <summary>
    /// 點餐用的販售中品項清單 (飲品、加料、加味)。
    /// 由主畫面建立一份, 傳給需要的畫面共用; 重新讀取後發出 Changed 事件。
    /// </summary>
    public class MenuCatalog
    {
        /// <summary>販售中的飲品 (茶 / 奶茶 / 無咖啡因), 依類別及 id 排序</summary>
        public List<Product> 飲品 { get; private set; } = new List<Product>();

        /// <summary>販售中的加料, 第一筆為「不加」</summary>
        public List<Product> 加料 { get; private set; } = new List<Product>();

        /// <summary>販售中的加味, 第一筆為「不加」</summary>
        public List<Product> 加味 { get; private set; } = new List<Product>();

        public event EventHandler Changed;

        /// <summary>
        /// 從資料庫重新讀取。全部成功才取代目前資料, 失敗時拋出例外並保留原本資料
        /// </summary>
        public void Reload()
        {
            List<Product> new飲品 = new List<Product>();
            List<Product> new加料;
            List<Product> new加味;
            using (SqlConnection con = Db.Open())
            {
                new飲品.AddRange(MenuRepository.GetAll(con, MenuCategory.茶, true));
                new飲品.AddRange(MenuRepository.GetAll(con, MenuCategory.奶茶, true));
                new飲品.AddRange(MenuRepository.GetAll(con, MenuCategory.無咖啡因, true));
                new加料 = MenuRepository.GetAll(con, MenuCategory.加料, true);
                new加味 = MenuRepository.GetAll(con, MenuCategory.加味, true);
            }
            if (new加料.Count == 0 || new加味.Count == 0)
            {
                throw new InvalidOperationException("加料 / 加味資料不可為空 (第一筆需為「不加」)");
            }
            飲品 = new飲品;
            加料 = new加料;
            加味 = new加味;
            Changed?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>某一類別的飲品</summary>
        public List<Product> 飲品Of(MenuCategory 類別)
        {
            return 飲品.FindAll(x => x.類別 == 類別);
        }
    }
}
