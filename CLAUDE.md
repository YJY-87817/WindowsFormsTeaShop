# CLAUDE.md

## 專案工作規則

- 專案為 Windows Forms、.NET Framework 4.8、SQL Server；先讀 `README.md`、`docs/` 與相關程式碼，再修改。
- 先理解既有頁面、Service／Repository、資料庫 SQL 與事件流程；遵循現有分層，不自行引入新架構或套件。
- 不可自行假設資料表、欄位、價格規則或管理流程；不明確時先標示問題並詢問。
- 價格與結帳計算以 `PricingRules`／`OrderCart` 等現有規則為準；所有 SQL 使用參數化查詢。
- 保留預設 0 元「不加」選項等既有資料契約；改動資料初始化時同步檢查程式依賴。
- 任何結帳、訂單刪改、營收統計或品項異動，都要檢查交易一致性、錯誤回復與重複操作。
- 管理功能必須在資料操作處驗證權限，不可只依賴畫面鎖定或隱藏按鈕。
- 變更前查看 `git status`，只修改任務必要範圍；不要覆蓋使用者未提交的變更。

## Commit 與 PR 流程

1. 審查前先閱讀 `docs/CODE_REVIEW.md`，並查看完整 `git diff`、相關呼叫端及資料庫操作。
2. 每次 commit 前執行 `/code-review`；若目前環境沒有此指令，明確說明並逐項手動套用 `docs/CODE_REVIEW.md`，不可聲稱已執行。
3. Critical／High 問題先修正；Medium／Low 記錄處理方式，不擴大到無關重構。
4. 執行本專案可用的建置與測試，回報實際命令、結果及未執行項目。
5. PR 使用 `.github/PULL_REQUEST_TEMPLATE.md`；CI 未完成或失敗時不得宣稱驗證通過。

## 驗證命令

```bash
msbuild WindowsFormsApp1.sln /p:Configuration=Release /m /nologo /verbosity:minimal
./tests/run-tests.sh
```

整合測試依 README 啟動 Docker SQL Server；不可把測試資料操作到正式或個人資料庫。