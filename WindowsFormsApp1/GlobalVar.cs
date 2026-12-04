using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1.Data;
using WindowsFormsApp1.Models;
using WindowsFormsApp1.Services;

namespace WindowsFormsApp1
{
    public class GlobalVar
    {
        /// <summary>資料庫連線字串 (實際存在 Data.Db.ConnectionString)</summary>
        public static string strDBConnectionString
        {
            get { return Db.ConnectionString; }
            set { Db.ConnectionString = value; }
        }
        public static List<OrderLine> list訂單集合 = new List<OrderLine>();
        public static List<OrderLine> list查詢訂單集合 = new List<OrderLine>();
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
            return PricingRules.訂單總額(list訂單集合, is袋子);
        }

        /// <summary>
        /// 計算單品總價(折扣後單杯價格最低為 0 元)
        /// </summary>
        public static int 計算單品總價(int 單價, int 加料價格, int 加味價格, bool is大杯, bool is環保杯, int 杯數)
        {
            return PricingRules.單品總價(單價, 加料價格, 加味價格, is大杯, is環保杯, 杯數);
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
                using (SqlConnection con = Db.Open())
                {
                    讀取品項(con, MenuCategory.茶, newId, new商品名稱, new商品價格);
                    讀取品項(con, MenuCategory.奶茶, newId, new商品名稱, new商品價格);
                    讀取品項(con, MenuCategory.無咖啡因, newId, new商品名稱, new商品價格);
                    讀取加購(con, MenuCategory.加料, new加料, new加料價格);
                    讀取加購(con, MenuCategory.加味, new加味, new加味價格);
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

        static void 讀取品項(SqlConnection con, MenuCategory 類別, List<int> listId, List<string> list名稱, List<int> list價格)
        {
            foreach (Product item in MenuRepository.GetAll(con, 類別, true))
            {
                listId.Add((int)類別);
                list名稱.Add(item.名稱);
                list價格.Add(item.價格);
            }
        }

        static void 讀取加購(SqlConnection con, MenuCategory 類別, List<string> list名稱, List<int> list價格)
        {
            foreach (Product item in MenuRepository.GetAll(con, 類別, true))
            {
                list名稱.Add(item.名稱);
                list價格.Add(item.價格);
            }
        }
    }
}
