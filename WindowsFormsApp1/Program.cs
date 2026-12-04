using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    internal static class Program
    {
        /// <summary>
        /// 應用程式的主要進入點。
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            //連線字串設定在 App.config (預設為 Docker 測試資料庫)
            Data.Db.ConnectionString = Properties.Settings.Default.myteashopConnectionString;
            Application.Run(new MainForm());
        }
    }
}
