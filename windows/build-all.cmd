@echo off
setlocal
cd /d "%~dp0"
set "CSC=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not defined EPIC_WEBVIEW2_DIR set "EPIC_WEBVIEW2_DIR=%ProgramFiles%\Microsoft Office\root\Office16\ADDINS\Microsoft Power Query for Excel Integrated\bin"
if not exist "%CSC%" goto deps
for %%F in (Microsoft.Web.WebView2.Core.dll Microsoft.Web.WebView2.WinForms.dll WebView2Loader.dll) do if not exist "%EPIC_WEBVIEW2_DIR%\%%F" goto deps
if not exist dist\portable mkdir dist\portable
"%CSC%" /nologo /codepage:65001 /target:winexe /platform:x64 /win32icon:assets\EpicPlus.ico /resource:assets\EpicPlus.ico,EpicPlus.ico /resource:src\atras.js,atras.js /resource:src\preferencia.js,preferencia.js /out:dist\portable\EpicPlus.exe /r:"%EPIC_WEBVIEW2_DIR%\Microsoft.Web.WebView2.Core.dll" /r:"%EPIC_WEBVIEW2_DIR%\Microsoft.Web.WebView2.WinForms.dll" /r:System.Web.Extensions.dll src\Version.cs src\PlayLatam.cs src\Cine.cs || goto fail
for %%F in (EpicPlus.ico epic.svg) do copy /Y "assets\%%F" "dist\portable\%%F" >nul || goto fail
for %%F in (Microsoft.Web.WebView2.Core.dll Microsoft.Web.WebView2.WinForms.dll WebView2Loader.dll) do copy /Y "%EPIC_WEBVIEW2_DIR%\%%F" "dist\portable\%%F" >nul || goto fail
call installer\package.cmd || goto fail
echo EPIC+ TV Windows 1.0 x64 - compilacion correcta en dist
if /i not "%~1"=="--auto" pause
exit /b 0
:deps
echo Comprueba .NET Framework x64 y EPIC_WEBVIEW2_DIR. Consulta README.md.
:fail
if /i not "%~1"=="--auto" pause
exit /b 1
