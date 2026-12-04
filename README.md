# 飲料店 POS 系統 (WindowsFormsTeaShop)

Windows Forms (.NET Framework 4.8) 飲料店點餐系統，資料庫為 SQL Server。

## 用 Docker 建立測試資料庫

需要先安裝 [Docker Desktop](https://www.docker.com/products/docker-desktop/)。

1. 在專案根目錄 (有 `docker-compose.yml` 的資料夾) 啟動資料庫：

   ```bash
   docker compose up -d
   ```

   第一次會下載 SQL Server 映像檔，約需幾分鐘。啟動後會自動建立 `myteashop` 資料庫、所有資料表和預設品項。

2. 用 Visual Studio 開啟 `WindowsFormsApp1.sln` 執行程式，就會連到這個資料庫。

### 連線資訊

| 項目 | 值 |
| --- | --- |
| 伺服器 | `localhost,1433` |
| 帳號 | `sa` |
| 密碼 | `TeaShop_Dev123!` |
| 資料庫 | `myteashop` |

可用 SSMS 或 Azure Data Studio 以上面的資訊連線查看資料 (驗證方式選「SQL Server 驗證」)。

> 這組密碼只供本機測試使用。若要改密碼，設定環境變數 `MSSQL_SA_PASSWORD` 後再啟動，並同步修改 `WindowsFormsApp1/App.config` 的連線字串。

### 常用指令

停止資料庫 (保留資料)：

```bash
docker compose stop
```

再次啟動：

```bash
docker compose start
```

清空所有資料並重新建立預設品項：

```bash
docker compose down -v
```

```bash
docker compose up -d
```

### 預設資料

- 茶類、奶茶類、無咖啡因各數個品項 (`db/init.sql`)
- 加料、加味：第一筆為空白的「不加」(0 元)，程式以它作為預設選項，請勿刪除

## 自動測試 (CI)

每次推送到 `main` 或開 PR，GitHub Actions 會自動執行 `.github/workflows/ci.yml`：

- **編譯 (Windows / MSBuild)**：用 Visual Studio 的 MSBuild 編譯整個專案，編譯好的程式可在該次執行的 Artifacts 下載。
- **測試 (Linux / Mono + Docker)**：啟動 Docker 測試資料庫，然後執行：
  - `tests/Tests.cs`：單品價格計算、結帳金額 (含袋子)、從資料庫讀取品項
  - `db/test.sql`：用程式中實際的 SQL 測試結帳、每日營收、品項管理、刪除訂單 (在交易中執行，不會留下資料)

在 Linux 或 WSL 上也可以自己執行，只需要 Docker (有安裝 Mono 會直接使用，沒有的話自動改用 `mono:6.12` 容器)：

```bash
docker compose up -d --wait db
```

```bash
docker compose run --rm db-init
```

```bash
./tests/run-tests.sh
```

## 改回本機 SQL Server

把 `WindowsFormsApp1/App.config` 的連線字串改成：

```
Data Source=.;Initial Catalog=myteashop;Integrated Security=True;Encrypt=False
```

並在本機 SQL Server 執行 `db/init.sql` 建立資料表。

## 介面設計

程式只有一個主視窗 (`MainForm`)，開啟時放到最大 (保留標題列及工作列)，上方導覽列切換四個頁面，不再開啟其他視窗 (只保留確認用的訊息框)。版面以比例分欄，會隨螢幕大小伸縮，最小支援 1366×768；按鈕及清單列高都放大，方便觸控螢幕操作。

| 頁面 | 檔案 | 內容 |
| --- | --- | --- |
| 點餐 | `Pages/OrderPage.cs` | 左：茶類 / 奶茶類 / 無咖啡因全部品項 (同一個可捲動區域)；中：杯型、環保杯、甜度、冰塊、加料、特調、杯數；右：目前訂單、手提袋、結帳。結帳後可直接輸出訂單或開始下一筆 |
| 訂單管理 🔒 | `Pages/OrderManagePage.cs` | 依日期列出當天訂單 (或輸入編號查詢)，可刪除品項、整筆刪除、加入品項、輸出訂單 |
| 品項管理 🔒 | `Pages/MenuManagePage.cs` | 依類別列出所有品項的價格及販售狀態；新增、修改價格、暫停 / 恢復販售、下架。變更後點餐頁自動同步 |
| 營收 🔒 | `Pages/SalesPage.cs` | 今天 / 本週 / 本月或自訂期間，數字卡片 (營收、訂單數、杯數…) 及品項排行，可輸出報表 |

點餐頁與訂單管理頁的品項選擇區由同一個 `ProductPicker.cs` 產生。

### 管理員密碼

訂單管理、品項管理、營收需要輸入管理員密碼 (數字鍵盤)，解鎖後可在管理頁之間切換，回到點餐頁時自動鎖定。

- **預設密碼為 `1234`**，請在上線前修改 `WindowsFormsApp1/App.config` 中 `ManagerPassword` 的值。

### 樣式 (UITheme)

配色、字型、觸控尺寸統一由 `WindowsFormsApp1/UITheme.cs` 管理，各頁面建立控制項後呼叫 `UITheme.Apply(this)`。版面以程式建立 (TableLayoutPanel 比例分欄)，不使用設計工具的固定座標。

| 用途 | 樣式 | 判斷方式 (按鈕文字) |
| --- | --- | --- |
| 主要動作 | 茶綠底白字 | 含「結帳」「加入」「新增」「查詢」，或文字為「確定」 |
| 危險動作 | 白底紅字紅框 | 含「刪除」「下架」「清空」 |
| 一般動作 | 白底深咖啡字 | 其他 (輸出、修改價格、暫停販售…) |
| 品項按鈕 | 白色卡片；選取時琥珀色粗框 | 名稱以 `btn品項` 開頭 |
| 分段按鈕 (甜度、冰塊…) | 選取者茶綠底白字 | `SegmentedButtons` 控制項 |

- 背景為米白色，各區塊為白色卡片，金額以茶綠色大字顯示。
- 字型：微軟正黑體，內文 14pt、標題 18pt、金額 24pt；按鈕最小高度 56px，品項按鈕最小 150×90。
- 要改配色或尺寸只需修改 `UITheme.cs` 上方的常數。
