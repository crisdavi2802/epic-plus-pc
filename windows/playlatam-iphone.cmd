@echo off
cd /d "%~dp0"
if not exist "dist\portable\EpicPlus.exe" call build-all.cmd --auto
if not exist "dist\portable\EpicPlus.exe" exit /b 1
start "" "dist\portable\EpicPlus.exe"
