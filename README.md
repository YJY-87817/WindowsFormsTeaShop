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

## 介面設計 (UI 主題)

所有畫面的配色與按鈕樣式統一由 `WindowsFormsApp1/UITheme.cs` 管理，各表單在建構式 `InitializeComponent()` 之後呼叫 `UITheme.Apply(this)`。版面位置、大小及字型仍在 Visual Studio 設計工具中調整。

| 用途 | 樣式 | 判斷方式 (按鈕文字) |
| --- | --- | --- |
| 主要動作 | 茶綠底白字 | 含「結帳」「加入」「新增」，或文字為「查詢」 |
| 危險動作 | 白底紅字紅框 | 含「刪除」「下架」 |
| 一般動作 | 白底深咖啡字 | 其他 (返回、輸出、更新…) |
| 品項按鈕 | 白色卡片；選取時琥珀色粗框；沒有品項的空位為淺灰並停用 | 名稱為 `btn101`~`btn312` |

- 背景為米白色，選項區、清單、頁籤為白色區塊，金額及杯數以茶綠色顯示。
- 視窗固定大小並置中開啟，避免固定座標的版面在縮放時錯位。
- 要改配色只需修改 `UITheme.cs` 上方的色彩常數。
