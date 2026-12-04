// 介面冒煙測試: 在 Xvfb 中實際開啟各表單, 模擬點餐→結帳→訂單查詢(加入/刪除)→品項管理→營收; 訊息框自動回答「是」
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using WindowsFormsApp1;
using WindowsFormsApp1.Data;
using WindowsFormsApp1.Services;

static class Smoke
{
    static List<string> 訊息 = new List<string>();
    static int fails = 0;
    static T F<T>(object o, string name) { return (T)o.GetType().GetField(name, BindingFlags.NonPublic | BindingFlags.Instance).GetValue(o); }
    static void Call(object o, string name) { o.GetType().GetMethod(name, BindingFlags.NonPublic | BindingFlags.Instance).Invoke(o, new object[] { null, EventArgs.Empty }); Pump(); }
    static void Pump() { for (int i = 0; i < 20; i++) Application.DoEvents(); }
    static void Check(string n, object exp, object act) { bool ok = Equals(exp, act); if (!ok) fails++; Console.WriteLine($"{(ok ? "PASS" : "FAIL")} {n}: {act}{(ok ? "" : " (expected " + exp + ")")}"); }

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

    static IEnumerable<Control> AllControls(Control c) { foreach (Control x in c.Controls) { yield return x; foreach (Control y in AllControls(x)) yield return y; } }

    static int Run()
    {
        pos p = new pos();
        p.Show(); Pump();
        Button b101 = F<Button>(p, "btn101");
        Check("product button filled", true, b101.Text.Contains("元"));
        b101.PerformClick(); Pump();
        Check("single price computed", true, F<TextBox>(p, "txt單品總價").Text != "0");
        F<ComboBox>(p, "combo甜度").SelectedIndex = 1; //半糖
        F<ComboBox>(p, "combo冰塊").SelectedIndex = 3; //去冰
        F<CheckBox>(p, "chk環保杯").Checked = true; Pump();
        string 環保價 = F<TextBox>(p, "txt單品總價").Text;
        F<CheckBox>(p, "chk環保杯").Checked = false; Pump();
        Check("eco cup changes price", true, 環保價 != F<TextBox>(p, "txt單品總價").Text);
        Call(p, "bt加入訂單_Click");
        OrderCart cart = F<OrderCart>(p, "購物車");
        Check("cart has 1 line", 1, cart.Count);
        Check("selected sugar/ice saved", "半糖/去冰", cart.Items[0].甜度 + "/" + cart.Items[0].冰塊);
        Check("selection cleared after add", "0", F<TextBox>(p, "txt單品總價").Text);
        Check("pos listbox shows line", 1, F<ListBox>(p, "listBox訂單").Items.Count);
        int total = cart.總額;
        Check("checkout button shows total", $"結帳(共{total}元)", F<Button>(p, "btn結帳").Text);
        F<CheckBox>(p, "chk手提袋").Checked = true; Pump();
        Check("bag adds 2", total + 2, cart.總額);
        Check("checkout button updates with bag", $"結帳(共{total + 2}元)", F<Button>(p, "btn結帳").Text);

        checkout c = new checkout(cart);
        c.Show(); Pump();
        Check("checkout listbox", 1, F<ListBox>(c, "listBox訂單").Items.Count);
        Check("checkout total", (total + 2).ToString(), F<TextBox>(c, "txt總額").Text);
        Check("checkout bag synced", true, F<CheckBox>(c, "chk手提袋").Checked);
        F<CheckBox>(c, "chk手提袋").Checked = false; Pump();
        Check("unchecking in checkout syncs pos", false, F<CheckBox>(p, "chk手提袋").Checked);
        Call(c, "btn結帳_Click");
        int newId = F<int>(c, "newId");
        Check("order saved", true, newId > 0);
        c.Close(); Pump();
        Check("cart reset after checkout closed", 0, cart.Count);
        Check("pos listbox cleared", 0, F<ListBox>(p, "listBox訂單").Items.Count);

        MenuCatalog menu = F<MenuCatalog>(p, "菜單");
        Order_Inquiry q = new Order_Inquiry(menu);
        q.Show(); Pump();
        F<TextBox>(q, "txt訂單編號").Text = newId.ToString();
        Call(q, "btn查詢_Click");
        Check("inquiry shows line", 1, F<ListBox>(q, "listBox訂單").Items.Count);
        F<Button>(q, "btn102").PerformClick(); Pump();
        Call(q, "btn加入_Click");
        Check("inquiry add line", 2, F<ListBox>(q, "listBox訂單").Items.Count);
        Check("db total recalculated", WindowsFormsApp1.Data.OrderRepository.Find(newId).總額.ToString(), System.Text.RegularExpressions.Regex.Match(F<Label>(q, "lbl總價").Text, @"\d+").Value);
        F<ListBox>(q, "listBox訂單").SelectedIndex = 0; Pump();
        Call(q, "btn刪除這筆_Click");
        Check("inquiry remove line", 1, F<ListBox>(q, "listBox訂單").Items.Count);
        Call(q, "btn刪除全部_Click");
        Check("order deleted", true, WindowsFormsApp1.Data.OrderRepository.Find(newId) == null);
        q.Close();

        //品項超過 Designer 上的 12 個按鈕時, 自動增加按鈕並可捲動
        List<int> 新增id = new List<int>();
        try
        {
            int 原本 = menu.飲品Of(WindowsFormsApp1.Models.MenuCategory.茶).Count;
            for (int i = 0; i < 15 - 原本; i++) 新增id.Add(MenuRepository.Add(WindowsFormsApp1.Models.MenuCategory.茶, $"測試多品項{i}", 20 + i));
            menu.Reload(); Pump();
            TabPage 茶頁 = F<TabPage>(p, "tabPage茶");
            List<Button> 茶按鈕 = 茶頁.Controls.OfType<Button>().Where(b => b.Tag != null).ToList();
            Check("tea page shows all 15 items", 15, 茶按鈕.Count);
            Check("tea page scrolls", true, 茶頁.AutoScroll);
            Button 最後 = 茶按鈕.OrderBy(b => b.Top).ThenBy(b => b.Left).Last();
            Check("extra button continues grid", true, 最後.Top > F<Button>(p, "btn112").Top);
            最後.PerformClick(); Pump();
            Check("extra button selectable", true, F<TextBox>(p, "txt單品總價").Text != "0");
        }
        finally
        {
            新增id.ForEach(id => MenuRepository.Delete(WindowsFormsApp1.Models.MenuCategory.茶, id));
            menu.Reload(); Pump();
        }
        Check("extra buttons removed after items deleted", 12, F<TabPage>(p, "tabPage茶").Controls.OfType<Button>().Count());
        Check("tea page has only product buttons", 12, F<TabPage>(p, "tabPage茶").Controls.Count);

        itemset it = new itemset(menu);
        it.Show(); Pump();
        Check("itemset tea combo filled", true, F<ComboBox>(it, "comboTea").Items.Count > 0);
        Check("itemset add-on combo skips 不加", menu.加料.Count - 1, F<ComboBox>(it, "comboAdd_1").Items.Count);
        it.Close();

        //營收查詢: 先建立一筆今天的訂單
        int 營收訂單 = OrderRepository.Save(new List<WindowsFormsApp1.Models.OrderLine> {
            WindowsFormsApp1.Models.OrderLine.Create("營收測試茶", 30, true, false, 4, "無糖", "少冰", "", 0, "", 0) }, false, DateTime.Now);
        try
        {
            Dailysales d = new Dailysales();
            d.Show(); Pump();
            Call(d, "btnSelect_Click");
            string 報表 = F<TextBox>(d, "textBox1").Text;
            Check("sales report shows ranking", true, 報表.Contains("營收測試茶 4 杯 120 元"));
            F<DateTimePicker>(d, "dtpSelect").Value = DateTime.Today.AddDays(1); Pump();
            Call(d, "btnSelect_Click");
            Check("end before start rejected", "", F<TextBox>(d, "textBox1").Text);
            d.Close();
        }
        finally
        {
            OrderRepository.Delete(營收訂單);
        }
        p.Close();
        Console.WriteLine(fails == 0 ? "SMOKE OK" : $"SMOKE FAILED ({fails})");
        return fails == 0 ? 0 : 1;
    }
}
