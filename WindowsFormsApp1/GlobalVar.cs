using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public class GlobalVar
    {
        public static string strDBConnectionString = "";
        public static List<ArrayList> list訂單集合 = new List<ArrayList>();
        public static List<ArrayList> list查詢訂單集合 = new List<ArrayList>();
        public static bool is查詢袋子 = false;
        public static DateTime 查詢訂單日期 = DateTime.Now;
        public static bool is袋子 = false; //true:要袋子
        public static List<int> btnlistId = new List<int>();
        public static List<string> list商品名稱 = new List<string>();
        public static List<int> list商品價格 = new List<int>();
        public static List<string> list加料 = new List<string>();
        public static List<int> list加料價格 = new List<int>();
        public static List<string> list加味 = new List<string>();
        public static List<int> list加味價格 = new List<int>();
        public static int 結帳金額()
        {
            int 結帳金額 = 0;
            foreach (ArrayList item in GlobalVar.list訂單集合)
            {
                int 單品總價 = (int)item[5];
                結帳金額 += 單品總價;
            }
            if (is袋子 == true && 結帳金額 > 0) { 結帳金額 += 2; }
            return 結帳金額;
        }

        /// <summary>
        /// 計算單品總價(折扣後單杯價格最低為 0 元)
        /// </summary>
        public static int 計算單品總價(int 單價, int 加料價格, int 加味價格, bool is大杯, bool is環保杯, int 杯數)
        {
            int 折扣 = 0;
            if (is大杯 == true)
            {
                if (is環保杯 == true) { 折扣 = 10; }
            }
            else
            {
                折扣 = (is環保杯 == true) ? 15 : 5;
            }
            int 單杯價格 = Math.Max(單價 + 加料價格 + 加味價格 - 折扣, 0);
            return 單杯價格 * 杯數;
        }

        /// <summary>
        /// 從資料庫重新讀取品項資料, 成功回傳 true
        /// </summary>
        public static bool 連線更新資料()
        {
            //先讀到暫存清單, 全部成功才取代, 失敗時保留原本資料
            List<int> newId = new List<int>();
            List<string> new商品名稱 = new List<string>();
            List<int> new商品價格 = new List<int>();
            List<string> new加料 = new List<string>();
            List<int> new加料價格 = new List<int>();
            List<string> new加味 = new List<string>();
            List<int> new加味價格 = new List<int>();
            try
            {
                using (SqlConnection con = new SqlConnection(GlobalVar.strDBConnectionString))
                {
                    con.Open();
                    讀取品項(con, "SELECT * FROM teaitem where for_sale = 1", 0, newId, new商品名稱, new商品價格);
                    讀取品項(con, "SELECT * FROM milkteaitem where for_sale = 1", 1, newId, new商品名稱, new商品價格);
                    讀取品項(con, "SELECT * FROM otherteaitem where for_sale = 1", 2, newId, new商品名稱, new商品價格);
                    讀取加購(con, "SELECT * FROM Add_item1 where for_sale = 1", new加料, new加料價格);
                    讀取加購(con, "SELECT * FROM Add_item2 where for_sale = 1", new加味, new加味價格);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }

            btnlistId.Clear(); btnlistId.AddRange(newId);
            list商品名稱.Clear(); list商品名稱.AddRange(new商品名稱);
            list商品價格.Clear(); list商品價格.AddRange(new商品價格);
            list加料.Clear(); list加料.AddRange(new加料);
            list加料價格.Clear(); list加料價格.AddRange(new加料價格);
            list加味.Clear(); list加味.AddRange(new加味);
            list加味價格.Clear(); list加味價格.AddRange(new加味價格);
            Console.WriteLine($"共有{newId.Count + new加料.Count + new加味.Count}筆");
            return true;
        }

        static void 讀取品項(SqlConnection con, string strSQL, int 頁籤, List<int> listId, List<string> list名稱, List<int> list價格)
        {
            using (SqlCommand cmd = new SqlCommand(strSQL, con))
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read() == true)
                {
                    listId.Add(頁籤);
                    list名稱.Add((string)reader["pname"]);
                    list價格.Add((int)reader["price"]);
                }
            }
        }

        static void 讀取加購(SqlConnection con, string strSQL, List<string> list名稱, List<int> list價格)
        {
            using (SqlCommand cmd = new SqlCommand(strSQL, con))
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read() == true)
                {
                    list名稱.Add((string)reader["pname"]);
                    list價格.Add((int)reader["price"]);
                }
            }
        }
        
    }
}
