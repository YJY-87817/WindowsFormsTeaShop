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

        public static void 連線更新資料()
        {
            try
            {
                btnlistId.Clear();
                list商品價格.Clear();
                list商品名稱.Clear();
                list加料.Clear();
                list加料價格.Clear();
                list加味.Clear();
                list加味價格.Clear();
                SqlConnection con = new SqlConnection(GlobalVar.strDBConnectionString);
                con.Open();
                string strSQL1 = "SELECT * FROM teaitem where for_sale = 1";
                SqlCommand cmd1 = new SqlCommand(strSQL1, con);
                SqlDataReader reader1 = cmd1.ExecuteReader();
                int count = 0;
                while (reader1.Read() == true)
                {
                    GlobalVar.btnlistId.Add(0);
                    GlobalVar.list商品名稱.Add((string)reader1["pname"]);
                    GlobalVar.list商品價格.Add((int)reader1["price"]);
                    count += 1;
                }
                reader1.Close();

                string strSQL2 = "SELECT * FROM milkteaitem where for_sale = 1";
                SqlCommand cmd2 = new SqlCommand(strSQL2, con);
                SqlDataReader reader2 = cmd2.ExecuteReader();
                while (reader2.Read() == true)
                {
                    GlobalVar.btnlistId.Add(1);
                    GlobalVar.list商品名稱.Add((string)reader2["pname"]);
                    GlobalVar.list商品價格.Add((int)reader2["price"]);
                    count += 1;
                }
                reader2.Close();

                string strSQL3 = "SELECT * FROM otherteaitem where for_sale = 1";
                SqlCommand cmd3 = new SqlCommand(strSQL3, con);
                SqlDataReader reader3 = cmd3.ExecuteReader();
                while (reader3.Read() == true)
                {
                    GlobalVar.btnlistId.Add(2);
                    GlobalVar.list商品名稱.Add((string)reader3["pname"]);
                    GlobalVar.list商品價格.Add((int)reader3["price"]);
                    count += 1;
                }
                reader3.Close();

                string strSQL4 = "SELECT * FROM Add_item1 where for_sale = 1";
                SqlCommand cmd4 = new SqlCommand(strSQL4, con);
                SqlDataReader reader4 = cmd4.ExecuteReader();
                while (reader4.Read() == true)
                {
                    GlobalVar.list加料.Add((string)reader4["pname"]);
                    GlobalVar.list加料價格.Add((int)reader4["price"]);
                    count += 1;
                }
                reader4.Close();

                string strSQL5 = "SELECT * FROM Add_item2 where for_sale = 1";
                SqlCommand cmd5 = new SqlCommand(strSQL5, con);
                SqlDataReader reader5 = cmd5.ExecuteReader();
                while (reader5.Read() == true)
                {
                    GlobalVar.list加味.Add((string)reader5["pname"]);
                    GlobalVar.list加味價格.Add((int)reader5["price"]);
                    count += 1;
                }
                reader5.Close();

                con.Close();
                Console.WriteLine($"共有{count}筆");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        
    }
}
