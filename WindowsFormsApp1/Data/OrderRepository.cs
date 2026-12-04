using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using WindowsFormsApp1.Models;
using WindowsFormsApp1.Services;

namespace WindowsFormsApp1.Data
{
    /// <summary>
    /// 訂單資料存取 (Orders / OrderDetail)。
    /// 會同時修改兩張表的操作都在同一個交易中, 任一步失敗全部復原。
    /// </summary>
    public static class OrderRepository
    {
        const string 新增明細SQL =
            "INSERT INTO OrderDetail (teaname, ecocup, cupsize, price, cup, pricefull, sugar, ice, add_1, add_2, OrderID)"
            + " VALUES (@teaname, @ecocup, @cupsize, @price, @cup, @pricefull, @sugar, @ice, @add_1, @add_2, @OrderID);";

        /// <summary>
        /// 儲存新訂單及明細, 回傳訂單編號
        /// </summary>
        public static int Save(IList<OrderLine> 品項, bool is袋子, DateTime 時間)
        {
            if (品項 == null || 品項.Count == 0)
            {
                throw new ArgumentException("訂單至少要有一個品項", nameof(品項));
            }
            CupCount c = CupCount.From(品項);
            int 總額 = PricingRules.訂單總額(品項, is袋子);

            using (SqlConnection con = Db.Open())
            using (SqlTransaction tran = con.BeginTransaction())
            {
                int orderId;
                string strSQL = "INSERT INTO Orders (NumCup, LargeC, SmallC, Price, Pbag, DayTime)"
                                + " VALUES (@NumCup, @LargeC, @SmallC, @Price, @Pbag, @DayTime);"
                                + " SELECT CAST(SCOPE_IDENTITY() AS INT);";
                using (SqlCommand cmd = new SqlCommand(strSQL, con, tran))
                {
                    cmd.Parameters.AddWithValue("@NumCup", c.總杯數);
                    cmd.Parameters.AddWithValue("@LargeC", c.大杯);
                    cmd.Parameters.AddWithValue("@SmallC", c.小杯);
                    cmd.Parameters.AddWithValue("@Price", 總額);
                    cmd.Parameters.AddWithValue("@Pbag", is袋子);
                    cmd.Parameters.AddWithValue("@DayTime", 時間);
                    orderId = (int)cmd.ExecuteScalar();
                }
                foreach (OrderLine line in 品項)
                {
                    新增明細(con, tran, orderId, line);
                }
                tran.Commit();
                return orderId;
            }
        }

        /// <summary>
        /// 讀取訂單及明細, 找不到時回傳 null
        /// </summary>
        public static Order Find(int orderId)
        {
            using (SqlConnection con = Db.Open())
            {
                return Find(con, null, orderId);
            }
        }

        /// <summary>
        /// 在既有訂單加入一個品項, 並重算訂單杯數及總額
        /// </summary>
        public static void AddLine(int orderId, OrderLine line)
        {
            using (SqlConnection con = Db.Open())
            using (SqlTransaction tran = con.BeginTransaction())
            {
                if (Find(con, tran, orderId) == null)
                {
                    throw new InvalidOperationException($"查無訂單 {orderId}");
                }
                新增明細(con, tran, orderId, line);
                重算訂單(con, tran, orderId);
                tran.Commit();
            }
        }

        /// <summary>
        /// 刪除訂單中的一個品項並重算訂單; 刪除後訂單沒有品項時, 整筆訂單一併刪除。
        /// 找不到品項時回傳 false
        /// </summary>
        public static bool RemoveLine(int orderId, int detailId, out bool 訂單已刪除)
        {
            訂單已刪除 = false;
            using (SqlConnection con = Db.Open())
            using (SqlTransaction tran = con.BeginTransaction())
            {
                int rows;
                using (SqlCommand cmd = new SqlCommand("DELETE FROM OrderDetail WHERE id = @id AND OrderID = @OrderID;", con, tran))
                {
                    cmd.Parameters.AddWithValue("@id", detailId);
                    cmd.Parameters.AddWithValue("@OrderID", orderId);
                    rows = cmd.ExecuteNonQuery();
                }
                if (rows == 0)
                {
                    return false; //未 Commit, 交易自動復原
                }
                if (重算訂單(con, tran, orderId) == 0)
                {
                    刪除訂單(con, tran, orderId);
                    訂單已刪除 = true;
                }
                tran.Commit();
                return true;
            }
        }

        /// <summary>
        /// 刪除整筆訂單及明細, 找不到訂單時回傳 false
        /// </summary>
        public static bool Delete(int orderId)
        {
            using (SqlConnection con = Db.Open())
            using (SqlTransaction tran = con.BeginTransaction())
            {
                bool 有訂單 = 刪除訂單(con, tran, orderId);
                tran.Commit();
                return 有訂單;
            }
        }

        /// <summary>
        /// 某一天的所有訂單 (不含明細), 依時間由新到舊排序
        /// </summary>
        public static List<Order> ListByDate(DateTime 日期)
        {
            List<Order> list = new List<Order>();
            string strSQL = "SELECT OrderID, DayTime, Pbag, NumCup, LargeC, SmallC, Price FROM Orders"
                            + " WHERE DayTime >= @start AND DayTime < @end ORDER BY DayTime DESC, OrderID DESC;";
            using (SqlConnection con = Db.Open())
            using (SqlCommand cmd = 期間查詢(strSQL, con, 日期, 日期))
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read() == true)
                {
                    list.Add(讀取訂單(reader));
                }
            }
            return list;
        }

        /// <summary>
        /// 一天的販售統計
        /// </summary>
        public static SalesSummary GetDailySummary(DateTime 日期)
        {
            return GetSalesSummary(日期, 日期);
        }

        /// <summary>
        /// 期間的販售統計及品項排行 (起訖日期都包含在內)
        /// </summary>
        public static SalesSummary GetSalesSummary(DateTime 起日, DateTime 迄日)
        {
            if (迄日.Date < 起日.Date)
            {
                throw new ArgumentException("結束日期不可早於開始日期");
            }
            const string 條件 = " FROM OrderDetail d JOIN Orders o ON o.OrderID = d.OrderID"
                              + " WHERE o.DayTime >= @start AND o.DayTime < @end";
            string 統計SQL = "SELECT COUNT(*) AS 筆數,"
                            + " COUNT(DISTINCT o.OrderID) AS 訂單數,"
                            + " ISNULL(SUM(d.cup), 0) AS 杯數,"
                            + " ISNULL(SUM(CASE WHEN d.cupsize = 1 THEN d.cup ELSE 0 END), 0) AS 大杯,"
                            + " ISNULL(SUM(CASE WHEN d.cupsize = 0 THEN d.cup ELSE 0 END), 0) AS 小杯,"
                            + " ISNULL(SUM(CASE WHEN d.ecocup = 1 THEN d.cup ELSE 0 END), 0) AS 環保杯,"
                            + " ISNULL(SUM(d.pricefull), 0) AS 總額"
                            + 條件 + ";";
            string 袋子SQL = "SELECT COUNT(*) FROM Orders o WHERE o.Pbag = 1 AND o.DayTime >= @start AND o.DayTime < @end"
                            + " AND EXISTS (SELECT 1 FROM OrderDetail d WHERE d.OrderID = o.OrderID);";
            string 排行SQL = "SELECT d.teaname AS 品名, SUM(d.cup) AS 杯數, SUM(d.pricefull) AS 金額"
                            + 條件
                            + " GROUP BY d.teaname ORDER BY SUM(d.cup) DESC, SUM(d.pricefull) DESC, d.teaname;";

            SalesSummary 統計 = new SalesSummary();
            using (SqlConnection con = Db.Open())
            {
                using (SqlCommand cmd = 期間查詢(統計SQL, con, 起日, 迄日))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    reader.Read();
                    統計.明細筆數 = (int)reader["筆數"];
                    統計.訂單數 = (int)reader["訂單數"];
                    統計.總杯數 = (int)reader["杯數"];
                    統計.大杯 = (int)reader["大杯"];
                    統計.小杯 = (int)reader["小杯"];
                    統計.環保杯 = (int)reader["環保杯"];
                    統計.總額 = (int)reader["總額"];
                }
                using (SqlCommand cmd = 期間查詢(袋子SQL, con, 起日, 迄日))
                {
                    統計.袋子數 = (int)cmd.ExecuteScalar();
                }
                using (SqlCommand cmd = 期間查詢(排行SQL, con, 起日, 迄日))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read() == true)
                    {
                        統計.品項排行.Add(new ProductSales
                        {
                            品名 = (string)reader["品名"],
                            杯數 = (int)reader["杯數"],
                            金額 = (int)reader["金額"],
                        });
                    }
                }
            }
            return 統計;
        }

        static SqlCommand 期間查詢(string strSQL, SqlConnection con, DateTime 起日, DateTime 迄日)
        {
            SqlCommand cmd = new SqlCommand(strSQL, con);
            cmd.Parameters.AddWithValue("@start", 起日.Date);
            cmd.Parameters.AddWithValue("@end", 迄日.Date.AddDays(1));
            return cmd;
        }

        static Order Find(SqlConnection con, SqlTransaction tran, int orderId)
        {
            Order order = null;
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM Orders WHERE OrderID = @OrderID;", con, tran))
            {
                cmd.Parameters.AddWithValue("@OrderID", orderId);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read() == true)
                    {
                        order = 讀取訂單(reader);
                    }
                }
            }
            if (order == null)
            {
                return null;
            }
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM OrderDetail WHERE OrderID = @OrderID ORDER BY id;", con, tran))
            {
                cmd.Parameters.AddWithValue("@OrderID", orderId);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read() == true)
                    {
                        order.品項.Add(new OrderLine
                        {
                            DetailId = (int)reader["id"],
                            OrderId = (int)reader["OrderID"],
                            品名 = (string)reader["teaname"],
                            is環保杯 = (bool)reader["ecocup"],
                            is大杯 = (bool)reader["cupsize"],
                            單價 = (int)reader["price"],
                            杯數 = (int)reader["cup"],
                            小計 = (int)reader["pricefull"],
                            甜度 = (string)reader["sugar"],
                            冰塊 = (string)reader["ice"],
                            加料 = reader["add_1"] as string ?? "",
                            加味 = reader["add_2"] as string ?? "",
                        });
                    }
                }
            }
            return order;
        }

        static Order 讀取訂單(SqlDataReader reader)
        {
            return new Order
            {
                OrderId = (int)reader["OrderID"],
                時間 = (DateTime)reader["DayTime"],
                is袋子 = (bool)reader["Pbag"],
                總杯數 = (int)reader["NumCup"],
                大杯 = (int)reader["LargeC"],
                小杯 = (int)reader["SmallC"],
                總額 = (int)reader["Price"],
            };
        }

        static void 新增明細(SqlConnection con, SqlTransaction tran, int orderId, OrderLine line)
        {
            using (SqlCommand cmd = new SqlCommand(新增明細SQL, con, tran))
            {
                cmd.Parameters.AddWithValue("@teaname", line.品名);
                cmd.Parameters.AddWithValue("@ecocup", line.is環保杯);
                cmd.Parameters.AddWithValue("@cupsize", line.is大杯);
                cmd.Parameters.AddWithValue("@price", line.單價);
                cmd.Parameters.AddWithValue("@cup", line.杯數);
                cmd.Parameters.AddWithValue("@pricefull", line.小計);
                cmd.Parameters.AddWithValue("@sugar", line.甜度);
                cmd.Parameters.AddWithValue("@ice", line.冰塊);
                cmd.Parameters.AddWithValue("@add_1", line.加料 ?? "");
                cmd.Parameters.AddWithValue("@add_2", line.加味 ?? "");
                cmd.Parameters.AddWithValue("@OrderID", orderId);
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// 依目前明細重算訂單的杯數及總額, 回傳剩下的品項數
        /// </summary>
        static int 重算訂單(SqlConnection con, SqlTransaction tran, int orderId)
        {
            Order order = Find(con, tran, orderId);
            if (order == null)
            {
                return 0;
            }
            CupCount c = CupCount.From(order.品項);
            string strSQL = "UPDATE Orders SET NumCup = @NumCup, LargeC = @LargeC, SmallC = @SmallC, Price = @Price"
                            + " WHERE OrderID = @OrderID;";
            using (SqlCommand cmd = new SqlCommand(strSQL, con, tran))
            {
                cmd.Parameters.AddWithValue("@NumCup", c.總杯數);
                cmd.Parameters.AddWithValue("@LargeC", c.大杯);
                cmd.Parameters.AddWithValue("@SmallC", c.小杯);
                cmd.Parameters.AddWithValue("@Price", PricingRules.訂單總額(order.品項, order.is袋子));
                cmd.Parameters.AddWithValue("@OrderID", orderId);
                cmd.ExecuteNonQuery();
            }
            return order.品項.Count;
        }

        static bool 刪除訂單(SqlConnection con, SqlTransaction tran, int orderId)
        {
            using (SqlCommand cmd = new SqlCommand("DELETE FROM OrderDetail WHERE OrderID = @OrderID;", con, tran))
            {
                cmd.Parameters.AddWithValue("@OrderID", orderId);
                cmd.ExecuteNonQuery();
            }
            using (SqlCommand cmd = new SqlCommand("DELETE FROM Orders WHERE OrderID = @OrderID;", con, tran))
            {
                cmd.Parameters.AddWithValue("@OrderID", orderId);
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
