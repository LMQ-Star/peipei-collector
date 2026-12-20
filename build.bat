@echo off
chcp 65001 >nul
setlocal
set CSC=C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe
set FX=C:\Windows\Microsoft.NET\Framework64\v4.0.30319
set WPF=%FX%\WPF
"%CSC%" /nologo /target:winexe /optimize+ /utf8output /out:"%~dp0药学02班收图助手.exe" ^
  /r:"%FX%\System.Windows.Forms.dll" ^
  /r:"%FX%\System.Drawing.dll" ^
  /r:"%FX%\System.Web.Extensions.dll" ^
  /r:"%FX%\System.IO.Compression.dll" ^
  /r:"%FX%\System.IO.Compression.FileSystem.dll" ^
  /r:"%WPF%\UIAutomationClient.dll" ^
  /r:"%WPF%\UIAutomationTypes.dll" ^
  /r:"%WPF%\WindowsBase.dll" ^
  "%~dp0Program.cs"
exit /b %ERRORLEVEL%
