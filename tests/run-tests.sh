#!/usr/bin/env bash
# 編譯專案並執行所有自動測試 (Linux + Mono + Docker)
# 需先啟動資料庫: docker compose up -d --wait
set -euo pipefail
cd "$(dirname "$0")/.."

PASSWORD="${MSSQL_SA_PASSWORD:-TeaShop_Dev123!}"
export TEASHOP_DB="${TEASHOP_DB:-Data Source=localhost,1433;Initial Catalog=myteashop;User ID=sa;Password=${PASSWORD};Encrypt=False}"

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

echo "== 4. 資料庫測試 =="
docker cp db/test.sql teashop-db:/tmp/test.sql
docker exec -e SQLCMDPASSWORD="$PASSWORD" teashop-db \
    /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -C -b -f 65001 -i /tmp/test.sql
