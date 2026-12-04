// 介面冒煙測試: 在 Xvfb 中實際開啟全螢幕主視窗, 模擬
// 點餐→結帳→下一筆→密碼→訂單管理(加入/刪除)→品項管理(新增/改價/停售/下架)→營收;
// 訊息框自動回答「是」, 管理密碼由測試替換
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using WindowsFormsApp1;
using WindowsFormsApp1.Data;
using WindowsFormsApp1.Models;
using WindowsFormsApp1.Pages;
using WindowsFormsApp1.Services;

static class Smoke
{
    static List<string> 訊息 = new List<string>();
    static int fails = 0;
    static T F<T>(object o, string name) { return (T)o.GetType().GetField(name, BindingFlags.NonPublic | BindingFlags.Instance).GetValue(o); }
    static void Click(Button b) { b.PerformClick(); Pump(); }
    static void Pump() { for (int i = 0; i < 20; i++) Application.DoEvents(); }
    static void Check(string n, object exp, object act) { bool ok = Equals(exp, act); if (!ok) fails++; Console.WriteLine($"{(ok ? "PASS" : "FAIL")} {n}: {act}{(ok ? "" : " (expected " + exp + ")")}"); }
    static int 數字(string s) { return int.Parse(Regex.Match(s, @"\d+").Value); }

    [STAThread]
    static int Main()
    {
        Console.OutputEncoding = new System.Text.UTF8Encoding(false);
        Db.ConnectionString = Environment.GetEnvironmentVariable("TEASHOP_DB");
        Timer t = new Timer { Interval = 50 };
        t.Tick += (s, e) =>
        {
            foreach (Form f in Application.OpenForms.Cast<Form>().ToList())
            {
                if (!f.GetType().FullName.StartsWith("System.Windows.Forms")) continue;
                string text = (string)(f.GetType().GetField("msgbox_text", BindingFlags.NonPublic | BindingFlags.Instance)?.GetValue(f) ?? "");
                訊息.Add(f.Text + ": " + text);
                f.DialogResult = DialogResult.Yes;
            }
        };
        t.Start();
        try { return Run(); }
        catch (Exception ex) { Console.WriteLine("EXCEPTION " + ex); return 2; }
        finally { Console.WriteLine("MessageBoxes seen: " + 訊息.Count); 訊息.ForEach(m => Console.WriteLine("  MSG " + m)); }
    }

    static int Run()
    {
        // ===== 主視窗 =====
        MainForm m = new MainForm();
        int 密碼次數 = 0;
        bool 密碼正確 = true;
        m.驗證密碼 = 名稱 => { 密碼次數++; return 密碼正確; };
        m.Show(); Pump();
        Check("main window resizable (title bar kept)", FormBorderStyle.Sizable, m.FormBorderStyle);
        //Mono 在沒有視窗管理員的 Xvfb 中無法最大化, 改為設定成最小支援解析度並檢查版面
        if (Type.GetType("Mono.Runtime") == null) Check("main window maximized", FormWindowState.Maximized, m.WindowState);
        m.WindowState = FormWindowState.Normal;
        m.Bounds = new Rectangle(0, 0, 1366, 768); Pump();
        Check("starts on order page", 0, m.目前頁面);

        MenuCatalog menu = m.Catalog;
        OrderCart cart = m.Cart;
        OrderPage p = m.OrderPage;
        ProductPicker picker = p.Picker;

        // ===== 點餐: 三個類別在同一個捲動區域 =====
        Check("all drinks shown as buttons", menu.飲品.Count, picker.品項按鈕清單.Count);
        Check("category headers in one scroll area", 3, AllControls(picker.品項面板).OfType<Label>().Count(l => l.Name.StartsWith("lbl類別_")));
        Check("product button shows price", true, picker.品項按鈕清單[0].Text.Contains("元"));
        Check("product button touch size", true, picker.品項按鈕清單[0].Height >= 90 && picker.品項按鈕清單[0].Width >= 150);
        Check("nothing selected price 0", 0, picker.單品總價);

        Button 茶 = picker.品項按鈕清單.First(b => ((Product)b.Tag).類別 == MenuCategory.茶);
        Button 奶茶 = picker.品項按鈕清單.First(b => ((Product)b.Tag).類別 == MenuCategory.奶茶);
        Click(奶茶);
        Check("flavor disabled for milk tea", false, picker.combo加味.Enabled);
        Click(茶);
        Check("flavor enabled for tea", true, picker.combo加味.Enabled);
        Check("single price computed", ((Product)茶.Tag).價格, picker.單品總價);
        picker.seg甜度.SelectedIndex = 1; //半糖
        picker.seg冰塊.SelectedIndex = 3; //去冰
        picker.seg環保杯.SelectedIndex = 1; Pump();
        int 環保價 = picker.單品總價;
        picker.seg環保杯.SelectedIndex = 0; Pump();
        Check("eco cup changes price", true, 環保價 != picker.單品總價);
        Click(picker.btn加杯);
        Check("plus button doubles price", ((Product)茶.Tag).價格 * 2, picker.單品總價);
        Click(picker.btn減杯);

        Click(F<Button>(p, "btn加入訂單"));
        Check("cart has 1 line", 1, cart.Count);
        Check("selected sugar/ice saved", "半糖/去冰", cart.Items[0].甜度 + "/" + cart.Items[0].冰塊);
        Check("selection cleared after add", 0, picker.單品總價);
        Check("order list shows line", 1, F<ListBox>(p, "listBox訂單").Items.Count);
        int total = cart.總額;
        Check("checkout button shows total", true, F<Button>(p, "btn結帳").Text.Contains(total.ToString()));
        F<CheckBox>(p, "chk手提袋").Checked = true; Pump();
        Check("bag adds 2", total + 2, cart.總額);
        Check("total label updates with bag", $"合計 {total + 2} 元", F<Label>(p, "lbl總額").Text);

        // ===== 結帳 (同一頁) =====
        Click(F<Button>(p, "btn結帳"));
        string 標題 = F<Label>(p, "lbl訂單標題").Text;
        Check("checked out in page", true, 標題.Contains("已結帳"));
        int newId = 數字(標題);
        Order saved = OrderRepository.Find(newId);
        Check("order saved with bag", $"{total + 2} True", saved == null ? "" : $"{saved.總額} {saved.is袋子}");
        Check("export/next shown after checkout", true, F<Panel>(p, "pnl結帳完成").Visible);
        Check("delete disabled after checkout", false, F<Button>(p, "btn刪除這筆").Enabled);
        Check("bag locked after checkout", false, F<CheckBox>(p, "chk手提袋").Enabled);

        //結帳後直接點下一杯 = 自動開始下一筆
        Click(奶茶);
        Click(F<Button>(p, "btn加入訂單"));
        Check("adding after checkout starts new order", 1, cart.Count);
        Check("new order has no bag", false, cart.要袋子);
        Check("title back to current order", "目前訂單", F<Label>(p, "lbl訂單標題").Text);
        Click(F<Button>(p, "btn清空"));
        Check("clear empties cart", 0, cart.Count);
        Check("checkout button fits at 1366x768", true, 在視窗內(m, F<Button>(p, "btn結帳")));
        Check("add button fits at 1366x768", true, 在視窗內(m, F<Button>(p, "btn加入訂單")));
        Check("cup count row fits at 1366x768", true, 在視窗內(m, picker.btn加杯));

        // ===== 密碼 =====
        密碼正確 = false;
        Check("wrong password blocks page", false, m.切換頁面(1));
        Check("still on order page", 0, m.目前頁面);
        密碼正確 = true;
        密碼次數 = 0;
        Check("correct password opens page", true, m.切換頁面(1));
        m.切換頁面(2); Pump();
        Check("unlocked: no second prompt", 1, 密碼次數);
        m.切換頁面(0);
        m.切換頁面(3); Pump();
        Check("back to order page locks again", 2, 密碼次數);

        PasswordDialog dlg = new PasswordDialog("1234", "測試");
        dlg.Show(); Pump();
        foreach (string k in new[] { "9", "9" }) Click(按鍵(dlg, k));
        Click(找按鈕(dlg, "btn確定"));
        Check("dialog wrong password message", true, 找控制項<Label>(dlg, "lbl訊息").Text.Contains("錯誤"));
        foreach (string k in new[] { "1", "2", "3", "4" }) Click(按鍵(dlg, k));
        Click(找按鈕(dlg, "btn確定"));
        Check("dialog keypad password ok", DialogResult.OK, dlg.DialogResult);
        dlg.Dispose();

        // ===== 訂單管理 =====
        m.切換頁面(1); Pump();
        OrderManagePage q = m.OrderManagePage;
        DataGridView grid訂單 = F<DataGridView>(q, "grid訂單");
        Check("today's orders listed", true, grid訂單.Rows.Cast<DataGridViewRow>().Any(r => (string)r.Cells[0].Value == $"#{newId}"));
        F<TextBox>(q, "txt訂單編號").Text = newId.ToString();
        Click(找按鈕(q, "btn查詢"));
        Check("inquiry shows line", 1, F<ListBox>(q, "listBox明細").Items.Count);
        Check("inquiry title", $"訂單 #{newId}", F<Label>(q, "lbl訂單標題").Text);
        Click(q.Picker.品項按鈕清單[1]);
        Click(F<Button>(q, "btn加入"));
        Check("inquiry add line", 2, F<ListBox>(q, "listBox明細").Items.Count);
        Check("db total recalculated", OrderRepository.Find(newId).總額, 數字(F<Label>(q, "lbl總價").Text));
        F<ListBox>(q, "listBox明細").SelectedIndex = 0; Pump();
        Click(F<Button>(q, "btn刪除這筆"));
        Check("inquiry remove line", 1, F<ListBox>(q, "listBox明細").Items.Count);
        Click(F<Button>(q, "btn整筆刪除"));
        Check("order deleted", true, OrderRepository.Find(newId) == null);
        Check("deleted order removed from list", false, grid訂單.Rows.Cast<DataGridViewRow>().Any(r => (string)r.Cells[0].Value == $"#{newId}"));

        // ===== 品項多時: 依寬度排成格狀, 類別標題不重疊, 可捲動 =====
        m.切換頁面(0); Pump();
        List<int> 新增id = new List<int>();
        try
        {
            int 原本 = menu.飲品Of(MenuCategory.茶).Count;
            for (int i = 0; i < 15 - 原本; i++) 新增id.Add(MenuRepository.Add(MenuCategory.茶, $"測試多品項{i}", 20 + i));
            menu.Reload(); Pump();
            List<Button> 茶按鈕 = picker.品項按鈕清單.Where(b => ((Product)b.Tag).類別 == MenuCategory.茶).ToList();
            Check("tea shows all 15 items", 15, 茶按鈕.Count);
            Label 奶茶標題 = AllControls(picker.品項面板).OfType<Label>().First(l => l.Name == "lbl類別_奶茶");
            Check("next header below last tea button", true, 茶按鈕.Max(b => b.Bottom) < 奶茶標題.Top);
            Check("buttons do not overlap", true, 不重疊(picker.品項按鈕清單));
            Check("product area scrolls", true, ((Panel)picker.品項面板).AutoScroll);
            Button 最後 = 茶按鈕.Last();
            Click(最後);
            Check("last button selectable", ((Product)最後.Tag).價格, picker.單品總價);
        }
        finally
        {
            新增id.ForEach(id => MenuRepository.Delete(MenuCategory.茶, id));
            menu.Reload(); Pump();
        }
        Check("buttons removed after items deleted", menu.飲品.Count, picker.品項按鈕清單.Count);

        // ===== 品項管理 =====
        m.切換頁面(2); Pump();
        MenuManagePage it = m.MenuManagePage;
        DataGridView grid品項 = F<DataGridView>(it, "grid品項");
        Check("menu page lists all tea", MenuRepository.GetAll(MenuCategory.茶).Count, grid品項.Rows.Count);
        SegmentedButtons seg類別 = F<SegmentedButtons>(it, "seg類別");
        seg類別.SelectedIndex = 3; Pump(); //加料
        Check("add-on list skips 不加", MenuRepository.GetAll(MenuCategory.加料).Count - 1, grid品項.Rows.Count);
        seg類別.SelectedIndex = 0; Pump();
        F<TextBox>(it, "txt新名稱").Text = "介面測試茶";
        F<TextBox>(it, "txt新價格").Text = "33";
        Click(F<Button>(it, "btn新增"));
        Product 新品 = MenuRepository.GetAll(MenuCategory.茶).Find(x => x.名稱 == "介面測試茶");
        try
        {
            Check("item added", 33, 新品 == null ? -1 : 新品.價格);
            Check("order page synced after add", true, picker.品項按鈕清單.Any(b => ((Product)b.Tag).名稱 == "介面測試茶"));
            Check("new item selected in list", "介面測試茶", grid品項.SelectedRows.Count == 1 ? (string)grid品項.SelectedRows[0].Cells[0].Value : "");
            F<TextBox>(it, "txt修改價格").Text = "38";
            Click(F<Button>(it, "btn修改價格"));
            Check("price updated", 38, MenuRepository.GetAll(MenuCategory.茶).Find(x => x.Id == 新品.Id).價格);
            Check("order page shows new price", true, picker.品項按鈕清單.Any(b => b.Text == "介面測試茶\n38元"));
            Click(F<Button>(it, "btn停售"));
            Check("paused item not for sale", false, MenuRepository.GetAll(MenuCategory.茶).Find(x => x.Id == 新品.Id).販售中);
            Check("paused item removed from order page", false, picker.品項按鈕清單.Any(b => ((Product)b.Tag).名稱 == "介面測試茶"));
            Check("toggle button says resume", "恢復販售", F<Button>(it, "btn停售").Text);
            Click(F<Button>(it, "btn下架"));
            Check("item deleted", false, MenuRepository.GetAll(MenuCategory.茶).Exists(x => x.Id == 新品.Id));
        }
        finally
        {
            if (新品 != null) MenuRepository.Delete(MenuCategory.茶, 新品.Id);
        }

        // ===== 營收 =====
        int 營收訂單 = OrderRepository.Save(new List<OrderLine> {
            OrderLine.Create("營收測試茶", 30, true, false, 4, "無糖", "少冰", "", 0, "", 0) }, true, DateTime.Now);
        try
        {
            m.切換頁面(3); Pump();
            SalesPage s = m.SalesPage;
            DataGridView grid排行 = F<DataGridView>(s, "grid排行");
            Check("sales ranking shows item", true, grid排行.Rows.Cast<DataGridViewRow>().Any(r => (string)r.Cells[1].Value == "營收測試茶" && (string)r.Cells[2].Value == "4 杯"));
            SalesSummary 今天 = OrderRepository.GetDailySummary(DateTime.Today);
            Check("total tile includes bag fee", $"{今天.總額 + 今天.袋子數 * PricingRules.袋子費用:N0} 元", F<Label>(s, "lbl合計").Text);
            Check("cups tile", $"{今天.總杯數} 杯", F<Label>(s, "lbl杯數").Text);
            F<SegmentedButtons>(s, "seg期間").SelectedIndex = 2; Pump(); //本月
            Check("this month starts on day 1", 1, F<DateTimePicker>(s, "dtp起日").Value.Day);
            F<DateTimePicker>(s, "dtp起日").Value = DateTime.Today.AddDays(1); Pump();
            Check("custom date clears preset", -1, F<SegmentedButtons>(s, "seg期間").SelectedIndex);
            Click(找按鈕(s, "btn查詢"));
            Check("end before start rejected", 0, grid排行.Rows.Count);
        }
        finally
        {
            OrderRepository.Delete(營收訂單);
        }

        m.切換頁面(0);
        m.Close(); Pump();
        Console.WriteLine(fails == 0 ? "SMOKE OK" : $"SMOKE FAILED ({fails})");
        return fails == 0 ? 0 : 1;
    }

    static IEnumerable<Control> AllControls(Control c) { foreach (Control x in c.Controls) { yield return x; foreach (Control y in AllControls(x)) yield return y; } }
    static T 找控制項<T>(Control root, string name) where T : Control { return AllControls(root).OfType<T>().First(c => c.Name == name); }
    static Button 找按鈕(Control root, string name) { return 找控制項<Button>(root, name); }
    static Button 按鍵(Control dlg, string k) { return AllControls(dlg).OfType<Button>().First(b => b.Name.StartsWith("btn鍵_") && b.Text == k); }
    static bool 在視窗內(Form f, Control c)
    {
        Rectangle r = f.RectangleToClient(c.RectangleToScreen(c.ClientRectangle));
        return c.Visible && c.Height > 0 && f.ClientRectangle.Contains(r);
    }
    static bool 不重疊(IReadOnlyList<Button> list)
    {
        for (int i = 0; i < list.Count; i++)
            for (int j = i + 1; j < list.Count; j++)
                if (list[i].Bounds.IntersectsWith(list[j].Bounds)) return false;
        return true;
    }
}
