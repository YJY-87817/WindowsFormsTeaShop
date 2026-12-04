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

## 改回本機 SQL Server

把 `WindowsFormsApp1/App.config` 的連線字串改成：

```
Data Source=.;Initial Catalog=myteashop;Integrated Security=True;Encrypt=False
```

並在本機 SQL Server 執行 `db/init.sql` 建立資料表。
