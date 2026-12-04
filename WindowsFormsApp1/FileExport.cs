using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    /// <summary>
    /// 讓使用者選擇位置後儲存文字檔
    /// </summary>
    public static class FileExport
    {
        /// <summary>
        /// 顯示另存新檔視窗 (預設在「文件」資料夾), 儲存成功回傳 true
        /// </summary>
        public static bool 另存文字檔(string 預設檔名, IEnumerable<string> 內容)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                sfd.FileName = 預設檔名;
                sfd.Filter = "文字檔 Text File|*.txt";
                if (sfd.ShowDialog() != DialogResult.OK)
                {
                    return false;
                }
                try
                {
                    File.WriteAllLines(sfd.FileName, 內容, Encoding.UTF8);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"輸出失敗, 原因:{ex.Message}");
                    return false;
                }
                return true;
            }
        }
    }
}
