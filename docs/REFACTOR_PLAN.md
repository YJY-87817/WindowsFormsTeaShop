# 功能重構規劃

> 目標：在**不改變現有操作流程與畫面**的前提下，把散落在各表單裡的商業邏輯、資料存取抽離出來，讓程式更容易測試、修改與擴充。
> 原則：每一階段都可以獨立合併、CI 保持綠燈，不做一次性大改。

---

## 一、現況盤點

| 檔案 | 行數 | 職責 | 主要問題 |
| --- | --- | --- | --- |
| `pos.cs` | 516 | 點餐主畫面 | 品項按鈕、價格計算、訂單操作、讀取資料全部在表單裡 |
| `checkout.cs` | 349 | 結帳、寫入 DB、輸出訂單 txt | 寫入 SQL 與輸出文字檔寫在按鈕事件中；把 `ArrayList` 拆成 10 個平行 List 再寫入 |
| `Order Inquiry.cs` | ~700 | 查詢 / 修改 / 刪除歷史訂單 | 與 `pos.cs` 重複大量程式（36 個品項按鈕、加料加味、杯數計算）；自行重算總額 `計算總額()` |
| `itemset.cs` | 1017 | 品項管理（5 個資料表） | 5 張表 × 新增 / 暫停 / 恢復 / 刪除 幾乎完全相同的程式複製 5 次；混用 ADO.NET 與 LINQ to SQL |
| `Dailysales.cs` | 99 | 每日營收 | `btn輸出_Click` 空白未實作；欄位 `EcoCup` 與區域變數同名 |
| `GlobalVar.cs` | 127 | 全域狀態 + 計價 + 讀 DB | 「上帝類別」：全域可變狀態、計價規則、資料存取、`MessageBox` 全混在一起 |
| `Form1.cs` | 410 | — | **未列在 csproj 中，是不會編譯的舊程式（dead code）** |
| `myteashopDataSet.*` | — | — | 型別化 DataSet，程式中未使用 |

### 主要技術債

1. **訂單品項用 `ArrayList` 以索引存取**：`item[0]`～`item[9]` 分別代表名稱、環保杯、大小杯…，需要強制轉型，順序一錯就是執行期錯誤（測試裡也得照抄欄位順序）。
2. **全域可變狀態**：`GlobalVar.list訂單集合`、`is袋子`、`list查詢訂單集合`、`is查詢袋子` 由多個表單同時讀寫，畫面同步靠 `Activated` 事件補救。
3. **平行 List**：`btnlistId / list商品名稱 / list商品價格`、`list加料 / list加料價格`… 用索引對齊，容易錯位。
4. **計價規則分散**：單杯折扣在 `GlobalVar.計算單品總價`，袋子 2 元在 `GlobalVar.結帳金額` 與 `Order Inquiry.計算總額` 兩處各寫一次；「2 元」「12 個按鈕」等是魔術數字。
5. **資料存取寫在 UI 事件中**：SQL 字串散落 6 個檔案，兩套技術（`SqlCommand` 與 `myteashopDataContext`）並用；`Order Inquiry` 刪除單筆品項時分兩次 `SubmitChanges()`，中途失敗會造成明細與訂單總額不一致。
6. **`insert into X values(...)` 未指定欄位**：依賴資料表欄位順序（`init.sql` 甚至需要註解提醒）。
7. **UI 與邏輯無法分開測試**：目前測試只能覆蓋 `GlobalVar` 的兩個計價函式與讀取品項。

---

## 二、目標架構

維持單一 WinForms 專案（.NET Framework 4.8、可在 Mono 下編譯測試），以資料夾分層即可，不需要引入 DI 容器或新框架：

```
WindowsFormsApp1/
├─ Models/          純資料類別（無 UI、無 DB）
│   ├─ Product.cs        品項：Id, 名稱, 價格, 類別, 是否販售
│   ├─ MenuCategory.cs    enum：茶 / 奶茶 / 無咖啡因 / 加料 / 加味（對應資料表名）
│   ├─ OrderLine.cs       取代 ArrayList：品名, 單價, 大杯, 環保杯, 杯數, 甜度, 冰塊, 加料, 加味, 小計
│   └─ Order.cs           OrderId, 時間, 要袋子, Lines, 杯數統計, 總額
├─ Services/        商業規則（純邏輯，可單元測試）
│   ├─ PricingRules.cs    單杯折扣、袋子費用、最低 0 元 —— 唯一的計價來源
│   ├─ OrderCart.cs       目前點單：加入 / 刪除 / 清空 / 總額 / 杯數，發出 Changed 事件
│   └─ ReceiptFormatter.cs 產生訂單 txt 內容（checkout 與 Order Inquiry 共用）
├─ Data/            資料存取（唯一會寫 SQL 的地方）
│   ├─ Db.cs              連線字串、開連線
│   ├─ MenuRepository.cs  讀取 / 新增 / 上下架 / 刪除品項（以 MenuCategory 參數化 5 張表）
│   └─ OrderRepository.cs 儲存訂單(交易)、查詢、刪除品項並重算、刪除整筆、每日統計
├─ Controls/
│   └─ MenuPanel.cs       UserControl：3 個頁籤 × 12 個品項按鈕 + 加料/加味/甜度/冰塊/大小杯
└─ Forms/ (既有表單，只留 UI 事件 → 呼叫 Service/Repository)
```

---

## 三、分階段執行

每個階段都是一個獨立 PR，完成後執行 `tests/run-tests.sh` 並人工點過主要流程。

### 階段 0：清理（風險低，0.5 天）
- [x] 刪除未編譯的 `Form1.cs` / `Form1.Designer.cs` / `Form1.resx`
- [x] 確認後移除未使用的 `myteashopDataSet.*`（含 csproj 項目）
- [x] 移除空的 `*_Load` 事件、註解掉的 `Console.WriteLine`、未使用的 `scsb` 欄位
- [x] `Dailysales` 修正欄位/區域變數同名

### 階段 1：建立模型與計價規則（1 天）
- [x] 新增 `OrderLine`、`Product`、`MenuCategory`
- [x] 新增 `PricingRules`，把折扣表、袋子 2 元、每頁 12 個按鈕改成具名常數
- [x] `GlobalVar.計算單品總價` / `結帳金額` 先改為呼叫 `PricingRules`（保留舊 API，避免一次改太多）
- [x] 測試：把現有計價測試移到 `PricingRules`，補上袋子、空訂單、邊界值

### 階段 2：以 `OrderLine` 取代 `ArrayList`（1～1.5 天）
- [x] `GlobalVar.list訂單集合` → `List<OrderLine>`；`pos`、`checkout` 改用屬性存取
- [x] `checkout` 結帳時直接走訪 `OrderLine`，刪除 10 個平行 List
- [x] `list查詢訂單集合` 同步改型別（`OrderLine` 加上 `DetailId`）
- [x] 測試：`Tests.cs` 的 `訂單品項()` 輔助函式改用 `OrderLine`

### 階段 3：抽出資料存取層（2 天）
- [x] `Db`：集中連線字串（來源維持 `App.config`）
- [x] `MenuRepository`：以 `MenuCategory` → 資料表名稱的白名單對照，一組方法處理 5 張表；`insert` 一律寫出欄位名稱
- [x] `OrderRepository.Save(Order)`：沿用現有交易邏輯
- [x] `OrderRepository.RemoveLine / Delete`：**刪除明細 + 更新 Orders 總額放在同一個交易**（修正現有不一致風險），重算總額改用 `PricingRules`（含袋子費用）
- [x] `OrderRepository.DailySummary(date)`：改用 SQL `SUM/GROUP BY`，不在 C# 逐筆加總
- [x] 統一使用 ADO.NET，逐步移除 LINQ to SQL（`myteashop.dbml`）；或反過來統一用 LINQ to SQL —— 二擇一，建議 ADO.NET（Mono 支援較好、CI 已在用）
- [x] 測試：對 Docker DB 測試儲存→查詢→刪品項→總額正確→刪整筆

### 階段 4：去除全域狀態（1.5 天）
- [x] 新增 `OrderCart`（目前購物車 + 要不要袋子），提供 `Changed` 事件
- [x] `pos` 建立 `OrderCart` 並傳給 `checkout` 建構子；兩個畫面訂閱 `Changed` 更新總額，取代 `pos_Activated` 同步
- [x] 品項清單由 `MenuRepository` 讀出後以 `List<Product>` 傳入，取代 7 個平行 List
- [x] 錯誤訊息改由表單顯示：Repository 拋例外、表單 `catch` 後 `MessageBox`（`GlobalVar` 不再呼叫 UI）
- [x] 完成後 `GlobalVar` 只剩相容層或直接刪除

### 階段 5：UI 共用元件與重複程式（2 天）
- [x] `ProductPicker`：點餐選擇區（品項按鈕、甜度、冰塊、加料、加味、大小杯、環保杯、杯數）的共用邏輯，`pos` 與 `OrderInquiry` 共用
  - 實作調整：改為綁定既有控制項的類別，而非 `MenuPanel` UserControl，避免大幅修改 Designer 版面；36 個按鈕仍由 Designer 建立
  - 順帶修正：甜度、冰塊下拉選單的選擇原本不會存入訂單（一律為預設值）；訂單查詢勾選環保杯時單品價格未更新
- [x] `ReceiptFormatter` + `FileExport`：`checkout` 與 `OrderInquiry` 的輸出 txt 共用；`Dailysales` 的「輸出」按鈕實作並顯示
  - 順帶修正：訂單查詢輸出原本寫死開發機路徑，改為「文件」資料夾；收據補上杯數
- [x] `itemset`：已於階段 3 改為以 `MenuCategory` 參數化的共用方法（1017 → 約 270 行）；未另做 `ItemEditor` UserControl，理由同上
- [x] 檔名 `Order Inquiry.cs`（含空白）改為 `OrderInquiry.cs`

### 階段 6（選做）：功能擴充
- [x] 品項超過 12 個時自動增加按鈕並可捲動（`ProductPicker` 依 Designer 按鈕的排列動態產生；同時移除頁籤內 40 個看不到的舊控制項）
- [x] 日期區間營收、品項排行（`OrderRepository.GetSalesSummary`；營收畫面可選起訖日期，顯示訂單數、塑膠袋、合計及依杯數排行，可輸出）
- [ ] 折扣規則調整：計價已集中於 `PricingRules`，調整只需改此檔；若要讓店家不改程式就能調整，可再改為讀取設定檔
- [ ] 資料庫正規化：將 5 張品項表合併為 `Product(category, …)`，`OrderDetail` 改存品項 Id（需資料遷移腳本，另案評估）

---

## 四、風險與對策

| 風險 | 對策 |
| --- | --- |
| Designer 檔案被 VS 重新產生而衝突 | Designer 只在階段 5 動；其餘階段只改 `.cs` |
| 行為改變未被發現 | 每階段先補測試再搬程式；手動檢查清單：點餐→改杯數/加料→結帳→輸出 txt→查詢→刪一筆→刪整筆→營收→品項上下架 |
| Mono CI 與 Windows 行為差異 | 新增的 Service / Repository 不引用 `System.Windows.Forms`，皆可在 CI 測試 |
| 既有資料庫相容 | 階段 0～5 **不變更資料表結構** |

## 五、預估

| 階段 | 工時 |
| --- | --- |
| 0 清理 | 0.5 天 |
| 1 模型 / 計價 | 1 天 |
| 2 取代 ArrayList | 1～1.5 天 |
| 3 資料存取層 | 2 天 |
| 4 去除全域狀態 | 1.5 天 |
| 5 UI 共用元件 | 2 天 |
| **合計** | **約 8～8.5 天** |

建議順序 0 → 1 → 2 → 3 → 4 → 5；其中 0、1 可立即開始，且對現有畫面完全無影響。
