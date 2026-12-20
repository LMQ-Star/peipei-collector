@echo off
chcp 65001 >nul
setlocal
cd /d "%~dp0"
echo [1/3] 正在编译最新程序...
call build.bat
if errorlevel 1 (
  echo 编译失败！
  pause
  exit /b 1
)
copy /y "药学02班收图助手.exe" "app.exe" >nul
echo [2/3] 正在提交到 Git（已自动忽略名单与收集箱）...
git add Program.cs build.bat version.json app.exe .gitignore 发布更新.bat
for /f "tokens=*" %%v in ('powershell -NoProfile -Command "(Get-Content version.json -Raw -Encoding UTF8 | ConvertFrom-Json).version"') do set VER=%%v
git commit -m "Release v%VER%"
echo [3/3] 正在推送到 GitHub（沛沛打开软件后会自动更新）...
git push
echo 完成！当前发布版本：v%VER%
pause
