# AGENTS.md

## Agent 工作方式

本文件是提供給 Codex 與其他程式代理的 repository 層級指示。若使用者或更高層級指示與本文件衝突，遵循較高優先級指示。

### 開始工作前
- 先閱讀 `README.md`、`CLAUDE.md`、`docs/CODE_REVIEW.md`、`SECURITY.md`，再閱讀受影響程式碼與測試。
- 本專案為 Windows Forms、.NET Framework 4.8、SQL Server。先理解既有 Form、Service／Repository、SQL 與事件流程，再決定修改方式。
- 需求、資料表、欄位、價格或管理流程不明確時，先提出問題；不可自行發明業務規則或 schema。
- 修改前檢查 Git 狀態與完整呼叫路徑，不覆蓋使用者未提交的變更；只做任務所需的最小修改。

### 實作原則
- 遵循既有分層與 .NET Framework 4.8 相容性，不無故引入套件或新架構。
- 價格及結帳以既有 `PricingRules`、`OrderCart` 等規則為準；SQL 一律參數化。
- 訂單、品項、營收等資料庫操作檢查交易一致性、失敗回復及重複操作。
- 管理功能須在實際資料操作處驗證權限，不可只依賴 UI 隱藏或鎖定。
- 保留 `db/init.sql` 中 0 元「不加」預設選項等既有資料契約，除非程式與資料同步調整並有明確需求。

### Code Review 與驗證
- 審查 PR 時以完整 base/head Diff 為主，並追蹤相關呼叫端、資料流及資料庫操作；先讀 `docs/CODE_REVIEW.md`。
- Critical／High findings 是合併阻擋項，必須修正後重新驗證。Medium／Low findings 應記錄處理方式。
- 不因 CI 通過就推定程式正確；不得宣稱未執行的測試通過。將靜態審查、CI 與手動驗收分開回報。
- 建議驗證：
  ```bash
  msbuild WindowsFormsApp1.sln /p:Configuration=Release /m /nologo /verbosity:minimal
  ./tests/run-tests.sh
  ```
- 整合測試依 README 使用隔離的 Docker SQL Server 測試資料庫，絕不可連到正式或個人資料庫。

### 提交規則
- PR 使用 `.github/PULL_REQUEST_TEMPLATE.md`。
- 每次 commit 前執行可用的 `/code-review`；若目前環境沒有此指令，明確說明並手動依 `docs/CODE_REVIEW.md` 審查，不可假稱已執行。
- 不提交密碼、連線字串、憑證、個資或本機產物。
