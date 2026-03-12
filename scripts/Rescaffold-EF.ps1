param(
    [string]$ConnectionString,
    [string]$ConnectionStringName = "ERPContext",
    [string]$AppSettingsPath = ".\appsettings.json",
    [string]$Provider = "Microsoft.EntityFrameworkCore.SqlServer",
    [string]$Context = "EEPEF01Context",
    [string]$OutputDir = "Models",
    [string]$Project = ".\ERP6.csproj",
    [string]$StartupProject = ".\ERP6.csproj",
    [string[]]$Tables,
    [switch]$AllTables,
    [switch]$DryRun
)

Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

function Get-ConnectionStringFromAppSettings {
    param(
        [Parameter(Mandatory = $true)]
        [string]$Path,
        [Parameter(Mandatory = $true)]
        [string]$Name
    )

    if (-not (Test-Path $Path)) {
        throw "Cannot find appsettings file: $Path"
    }

    # appsettings.json in this repo may contain // comments, so we parse line-by-line.
    $content = Get-Content -Path $Path |
        Where-Object { $_ -notmatch '^\s*//' } |
        Out-String

    $pattern = '"' + [regex]::Escape($Name) + '"\s*:\s*"((?:\\.|[^"\\])*)"'
    $match = [regex]::Match($content, $pattern)
    if (-not $match.Success) {
        throw "Connection string '$Name' not found in $Path"
    }

    $value = $match.Groups[1].Value
    $value = $value -replace '\\"', '"'
    $value = $value -replace '\\\\', '\\'
    return $value
}

function Mask-ConnectionString {
    param([string]$Value)
    return ($Value -replace '(?i)(Password|Pwd)\s*=\s*[^;]*', '$1=***')
}

function Add-TableArgs {
    param(
        [Parameter(Mandatory = $true)]
        [System.Collections.Generic.List[string]]$ArgsList,
        [string[]]$RawTables
    )

    if (-not $RawTables) { return }

    foreach ($table in $RawTables) {
        if ([string]::IsNullOrWhiteSpace($table)) { continue }
        $parts = $table.Split(",", [System.StringSplitOptions]::RemoveEmptyEntries)
        foreach ($part in $parts) {
            $trimmed = $part.Trim()
            if ([string]::IsNullOrWhiteSpace($trimmed)) { continue }
            $ArgsList.Add("--table") | Out-Null
            $ArgsList.Add($trimmed) | Out-Null
        }
    }
}

function Ensure-DotNetEfAvailable {
    & dotnet ef --version *> $null
    if ($LASTEXITCODE -eq 0) { return }

    Write-Host "dotnet-ef not available. Running: dotnet tool restore" -ForegroundColor Yellow
    & dotnet tool restore
    if ($LASTEXITCODE -ne 0) {
        throw "dotnet tool restore failed with exit code $LASTEXITCODE."
    }
}

function Invoke-Scaffold {
    param([string[]]$CmdArgs)

    $preview = @($CmdArgs)
    if ($preview.Count -ge 4) {
        $preview[3] = Mask-ConnectionString -Value $preview[3]
    }

    Write-Host "Running: dotnet $($preview -join ' ')" -ForegroundColor Cyan

    if ($DryRun) {
        Write-Host "DryRun enabled. Command was not executed." -ForegroundColor Yellow
        return
    }

    & dotnet @CmdArgs
    if ($LASTEXITCODE -ne 0) {
        throw "dotnet ef scaffold failed with exit code $LASTEXITCODE."
    }
}

if (-not $ConnectionString) {
    $ConnectionString = Get-ConnectionStringFromAppSettings -Path $AppSettingsPath -Name $ConnectionStringName
}

if (-not $AllTables -and (-not $Tables -or $Tables.Count -eq 0)) {
    throw "Please specify -Tables <TableName1,TableName2> or use -AllTables."
}

Ensure-DotNetEfAvailable

if ($AllTables) {
    $allArgs = [System.Collections.Generic.List[string]]::new()
    foreach ($item in @(
        "ef", "dbcontext", "scaffold",
        $ConnectionString,
        $Provider,
        "--context", $Context,
        "--output-dir", $OutputDir,
        "--project", $Project,
        "--startup-project", $StartupProject,
        "--force"
    )) {
        $allArgs.Add([string]$item) | Out-Null
    }

    Invoke-Scaffold -CmdArgs $allArgs.ToArray()
    Write-Host "Scaffold completed (all tables, context updated)." -ForegroundColor Green
    exit 0
}

# Safe mode for table-only refresh:
# - Scaffold to temp path with a temp context.
# - Copy entity files back.
# - Keep EEPEF01Context untouched to avoid deleting other DbSets.
$tmpRoot = Join-Path "." (".scf-temp-" + [Guid]::NewGuid().ToString("N"))
$tmpModels = Join-Path $tmpRoot "Models"
$tmpContext = Join-Path $tmpRoot "Context"
New-Item -ItemType Directory -Path $tmpModels -Force | Out-Null
New-Item -ItemType Directory -Path $tmpContext -Force | Out-Null

try {
    $tableArgs = [System.Collections.Generic.List[string]]::new()
    foreach ($item in @(
        "ef", "dbcontext", "scaffold",
        $ConnectionString,
        $Provider,
        "--context", "__ScfTempContext",
        "--context-dir", $tmpContext,
        "--output-dir", $tmpModels,
        "--project", $Project,
        "--startup-project", $StartupProject,
        "--force"
    )) {
        $tableArgs.Add([string]$item) | Out-Null
    }

    Add-TableArgs -ArgsList $tableArgs -RawTables $Tables
    Invoke-Scaffold -CmdArgs $tableArgs.ToArray()

    if (-not $DryRun) {
        Get-ChildItem -Path $tmpModels -Filter *.cs | ForEach-Object {
            $target = Join-Path $OutputDir $_.Name
            Copy-Item -Path $_.FullName -Destination $target -Force
            Write-Host "Updated entity: $target" -ForegroundColor Green
        }

        Write-Host "Context file was not changed in table-only mode." -ForegroundColor Yellow
    }
}
finally {
    if ((Test-Path $tmpRoot) -and (-not $DryRun)) {
        Remove-Item -Path $tmpRoot -Recurse -Force -ErrorAction SilentlyContinue
    }
}

Write-Host "Scaffold completed (table-only safe mode)." -ForegroundColor Green


