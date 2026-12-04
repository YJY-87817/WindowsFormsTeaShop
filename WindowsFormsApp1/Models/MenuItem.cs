namespace WindowsFormsApp1.Models
{
    /// <summary>
    /// 一個品項 (飲品或加料 / 加味)
    /// </summary>
    public class MenuItem
    {
        public int Id { get; set; }
        public string 名稱 { get; set; } = "";
        public int 價格 { get; set; }
        public MenuCategory 類別 { get; set; }
        public bool 販售中 { get; set; } = true;

        public override string ToString()
        {
            return $"{名稱} {價格}元";
        }
    }
}
