#!/usr/bin/env bash
# 編譯專案並執行所有自動測試
# 需先啟動資料庫:
#   docker compose up -d --wait db
#   docker compose run --rm db-init
# 有安裝 Mono 時直接使用; 沒有的話 (或設定 TEASHOP_USE_CONTAINER=1) 改在 mono:6.12 容器中編譯及測試
set -euo pipefail
cd "$(dirname "$0")/.."

PASSWORD="${MSSQL_SA_PASSWORD:-TeaShop_Dev123!}"
export TEASHOP_DB="${TEASHOP_DB:-Data Source=localhost,1433;Initial Catalog=myteashop;User ID=sa;Password=${PASSWORD};Encrypt=False}"

if [ "${1:-}" != "--in-container" ] && { [ "${TEASHOP_USE_CONTAINER:-}" = "1" ] || ! command -v xbuild >/dev/null 2>&1; }; then
    echo "== 在 mono:6.12 容器中編譯及測試 =="
    docker run --rm --network host -e TEASHOP_DB -v "$PWD":/src -w /src mono:6.12 \
        bash tests/run-tests.sh --in-container
else
    echo "== 1. 編譯專案 (xbuild) =="
    xbuild /nologo /verbosity:minimal /p:Configuration=Release WindowsFormsApp1.sln

    echo "== 2. 編譯測試 =="
    OUT=tests/bin
    mkdir -p "$OUT"
    cp WindowsFormsApp1/bin/Release/WindowsFormsApp1.exe "$OUT/"
    mcs -nologo -out:"$OUT/Tests.exe" -r:"$OUT/WindowsFormsApp1.exe" \
        -r:System.Data.dll -r:System.Windows.Forms.dll tests/Tests.cs

    echo "== 3. 程式邏輯測試 =="
    mono "$OUT/Tests.exe"

    # 有 xvfb-run 時才執行介面冒煙測試 (CI 的 mono 容器沒有, 會略過)
    if command -v xvfb-run >/dev/null 2>&1; then
        echo "== 3b. 介面冒煙測試 (Xvfb) =="
        mcs -nologo -out:"$OUT/UiSmoke.exe" -r:"$OUT/WindowsFormsApp1.exe" \
            -r:System.Data.dll -r:System.Windows.Forms.dll -r:System.Drawing.dll tests/UiSmoke.cs
        xvfb-run -a mono "$OUT/UiSmoke.exe" 2>&1 | grep -v "^Gtk not found"
        test "${PIPESTATUS[0]}" -eq 0
    fi
fi

# 容器內只負責編譯及程式邏輯測試, 資料庫測試由外層執行
if [ "${1:-}" = "--in-container" ]; then
    exit 0
fi

echo "== 4. 資料庫測試 =="
docker cp db/test.sql teashop-db:/tmp/test.sql
docker exec -e SQLCMDPASSWORD="$PASSWORD" teashop-db \
    /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -C -b -f 65001 -i /tmp/test.sql
