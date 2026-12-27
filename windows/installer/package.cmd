@echo off
setlocal
cd /d "%~dp0.."
"%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /codepage:65001 /target:winexe /platform:x64 /win32icon:assets\EpicPlus.ico /resource:assets\EpicPlus.ico,EpicPlus.ico /resource:dist\portable\EpicPlus.exe,EpicPlus.exe /resource:dist\portable\Microsoft.Web.WebView2.Core.dll,Microsoft.Web.WebView2.Core.dll /resource:dist\portable\Microsoft.Web.WebView2.WinForms.dll,Microsoft.Web.WebView2.WinForms.dll /resource:dist\portable\WebView2Loader.dll,WebView2Loader.dll /resource:assets\epic.svg,epic.svg /resource:assets\logo-setup.png,logo-setup.png /r:Microsoft.CSharp.dll /out:dist\EpicPlus-1.0-Windows-x64-Setup.exe src\Version.cs installer\SetupEpic.cs || exit /b 1
tar.exe -a -cf dist\EpicPlus-1.0-Windows-x64-Portable.zip -C dist\portable EpicPlus.exe Microsoft.Web.WebView2.Core.dll Microsoft.Web.WebView2.WinForms.dll WebView2Loader.dll EpicPlus.ico epic.svg || exit /b 1
exit /b 0
