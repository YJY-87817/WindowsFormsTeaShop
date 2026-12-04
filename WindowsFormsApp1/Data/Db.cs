using System.Data.SqlClient;

namespace WindowsFormsApp1.Data
{
    /// <summary>
    /// 資料庫連線設定
    /// </summary>
    public static class Db
    {
        /// <summary>連線字串, 程式啟動時由 App.config 設定</summary>
        public static string ConnectionString { get; set; } = "";

        /// <summary>建立並開啟連線, 呼叫端負責 Dispose</summary>
        public static SqlConnection Open()
        {
            SqlConnection con = new SqlConnection(ConnectionString);
            con.Open();
            return con;
        }
    }
}
