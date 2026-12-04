using System;

namespace WindowsFormsApp1.Models
{
    /// <summary>
    /// 品項類別, 每個類別對應一張資料表。
    /// 茶 / 奶茶 / 無咖啡因 的數值與點餐畫面的頁籤順序 (0, 1, 2) 相同。
    /// </summary>
    public enum MenuCategory
    {
        茶 = 0,
        奶茶 = 1,
        無咖啡因 = 2,
        加料 = 3,
        加味 = 4,
    }

    public static class MenuCategoryExtensions
    {
        /// <summary>
        /// 類別對應的資料表名稱 (白名單, 組 SQL 時只能用這裡回傳的名稱)
        /// </summary>
        public static string TableName(this MenuCategory category)
        {
            switch (category)
            {
                case MenuCategory.茶: return "teaitem";
                case MenuCategory.奶茶: return "milkteaitem";
                case MenuCategory.無咖啡因: return "otherteaitem";
                case MenuCategory.加料: return "Add_item1";
                case MenuCategory.加味: return "Add_item2";
                default: throw new ArgumentOutOfRangeException(nameof(category), category, null);
            }
        }

        /// <summary>
        /// 是否為飲品 (顯示在點餐按鈕上), 否則為加購 (加料 / 加味)
        /// </summary>
        public static bool IsDrink(this MenuCategory category)
        {
            return category == MenuCategory.茶 || category == MenuCategory.奶茶 || category == MenuCategory.無咖啡因;
        }
    }
}
