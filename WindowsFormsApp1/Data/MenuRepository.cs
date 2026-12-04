using System.Collections.Generic;
using System.Data.SqlClient;
using WindowsFormsApp1.Models;

namespace WindowsFormsApp1.Data
{
    /// <summary>
    /// 品項資料存取 (teaitem / milkteaitem / otherteaitem / Add_item1 / Add_item2)。
    /// 資料表名稱只來自 MenuCategory.TableName() 的白名單, 其餘值一律用參數。
    /// </summary>
    public static class MenuRepository
    {
        /// <summary>
        /// 讀取一個類別的品項, 依 id 排序 (加料 / 加味的第一筆為「不加」)
        /// </summary>
        public static List<Product> GetAll(MenuCategory category, bool 只取販售中 = false)
        {
            using (SqlConnection con = Db.Open())
            {
                return GetAll(con, category, 只取販售中);
            }
        }

        public static List<Product> GetAll(SqlConnection con, MenuCategory category, bool 只取販售中)
        {
            List<Product> list = new List<Product>();
            string strSQL = $"SELECT id, pname, price, for_sale FROM {category.TableName()}"
                            + (只取販售中 ? " WHERE for_sale = 1" : "")
                            + " ORDER BY id";
            using (SqlCommand cmd = new SqlCommand(strSQL, con))
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read() == true)
                {
                    list.Add(new Product
                    {
                        Id = (int)reader["id"],
                        名稱 = (string)reader["pname"],
                        價格 = (int)reader["price"],
                        販售中 = (bool)reader["for_sale"],
                        類別 = category,
                    });
                }
            }
            return list;
        }

        /// <summary>
        /// 新增品項 (預設販售中), 回傳新的 id
        /// </summary>
        public static int Add(MenuCategory category, string 名稱, int 價格)
        {
            string strSQL = $"INSERT INTO {category.TableName()} (pname, price, for_sale) VALUES (@pname, @price, 1);"
                            + " SELECT CAST(SCOPE_IDENTITY() AS INT);";
            using (SqlConnection con = Db.Open())
            using (SqlCommand cmd = new SqlCommand(strSQL, con))
            {
                cmd.Parameters.AddWithValue("@pname", 名稱);
                cmd.Parameters.AddWithValue("@price", 價格);
                return (int)cmd.ExecuteScalar();
            }
        }

        /// <summary>
        /// 設定是否販售, 找不到品項時回傳 false
        /// </summary>
        public static bool SetForSale(MenuCategory category, int id, bool 販售中)
        {
            string strSQL = $"UPDATE {category.TableName()} SET for_sale = @for_sale WHERE id = @id;";
            using (SqlConnection con = Db.Open())
            using (SqlCommand cmd = new SqlCommand(strSQL, con))
            {
                cmd.Parameters.AddWithValue("@for_sale", 販售中);
                cmd.Parameters.AddWithValue("@id", id);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        /// <summary>
        /// 修改價格, 找不到品項時回傳 false
        /// </summary>
        public static bool UpdatePrice(MenuCategory category, int id, int 價格)
        {
            string strSQL = $"UPDATE {category.TableName()} SET price = @price WHERE id = @id;";
            using (SqlConnection con = Db.Open())
            using (SqlCommand cmd = new SqlCommand(strSQL, con))
            {
                cmd.Parameters.AddWithValue("@price", 價格);
                cmd.Parameters.AddWithValue("@id", id);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        /// <summary>
        /// 刪除 (下架) 品項, 找不到品項時回傳 false
        /// </summary>
        public static bool Delete(MenuCategory category, int id)
        {
            string strSQL = $"DELETE FROM {category.TableName()} WHERE id = @id;";
            using (SqlConnection con = Db.Open())
            using (SqlCommand cmd = new SqlCommand(strSQL, con))
            {
                cmd.Parameters.AddWithValue("@id", id);
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
