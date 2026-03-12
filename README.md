# ERP6 `scf` 使用教學

`scf` 是這個專案的 EF Core DB First 重新產生工具，等同於幫你包好 `dotnet ef dbcontext scaffold`。

## 1. 第一次使用（只要做一次）

在專案根目錄執行：

```powershell
dotnet tool restore
```

此專案使用本地工具版本：`dotnet-ef 3.1.30`（對應 `netcoreapp3.1`）。

## 2. 常用指令

在專案根目錄執行：

```powershell
# 重新產生單一資料表
.\scf CSTM10

# 重新產生多個資料表
.\scf CSTM10 ACCCV10

# 全部資料表重建
.\scf all

# 先預覽（不執行）
.\scf -n CSTM10
.\scf -n all
```

## 3. 連線字串來源

`scf` 預設讀取 `appsettings.json` 的 `ConnectionStrings:ERPContext`。

- 檔案：`./appsettings.json`
- Key：`ERPContext`

## 4. 產生結果

執行成功後，EF 會更新：

- `Models/<Table>.cs`
- `Models/EEPEF01Context.cs`

## 5. 注意事項

- `scf` 內部使用 `--force`，會覆蓋 `Models` 的 scaffold 檔案。
- 不要把手寫商業邏輯直接改在 scaffold 檔，請用 `partial class` 分離。
- 建議表名使用資料庫實際名稱（例如 `CSTM10`），避免找不到表。

## 6. 常見問題

### Q1: 出現「執行 dotnet tool restore」
代表本地 `dotnet-ef` 尚未還原，先執行：

```powershell
dotnet tool restore
```

### Q2: 出現 `Unable to find a table in the database matching ...`
通常是表名打錯，請改用資料庫實際表名（例如 `CSTM10`）。

### Q3: 有很多 netcoreapp3.1 相容性 warning
這些是套件 warning，不一定會阻止 scaffold。若 Scaffold 成功，可先忽略；後續再規劃升級框架與套件版本。

## 7. 相關檔案

- `./scf.cmd`
- `./scripts/Rescaffold-EF.ps1`
- `./.config/dotnet-tools.json`
