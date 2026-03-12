@echo off
setlocal enabledelayedexpansion

set "ROOT=%~dp0"
set "SCRIPT=%ROOT%scripts\Rescaffold-EF.ps1"

if not exist "%SCRIPT%" (
  echo Cannot find script: "%SCRIPT%"
  exit /b 1
)

if "%~1"=="" goto :usage

set "DRYRUN="
if /I "%~1"=="-n" (
  set "DRYRUN=-DryRun"
  shift
)

if "%~1"=="" goto :usage

if /I "%~1"=="all" (
  powershell -NoProfile -ExecutionPolicy Bypass -File "%SCRIPT%" -AllTables %DRYRUN%
  exit /b %ERRORLEVEL%
)

set "TABLECSV="
:collect
if "%~1"=="" goto :run
if defined TABLECSV (
  set "TABLECSV=!TABLECSV!,%~1"
) else (
  set "TABLECSV=%~1"
)
shift
goto :collect

:run
powershell -NoProfile -ExecutionPolicy Bypass -File "%SCRIPT%" -Tables %TABLECSV% %DRYRUN%
exit /b %ERRORLEVEL%

:usage
echo Usage:
echo   scf Table1 [Table2 Table3 ...]
echo   scf all
echo   scf -n Table1 [Table2 ...]    ^(dry run^)
echo   scf -n all                    ^(dry run^)
exit /b 1
