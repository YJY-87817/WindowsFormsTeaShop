namespace WindowsFormsApp1.Pages
{
    /// <summary>
    /// 主視窗內容區的一個頁面
    /// </summary>
    public interface IPage
    {
        /// <summary>切換到這個頁面時呼叫 (重新讀取資料)</summary>
        void 顯示();
    }
}
