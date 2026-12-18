@echo off
setlocal
cd /d "%~dp0"
set "NET=%SystemRoot%\Microsoft.NET\Framework\v4.0.30319"
set "CHECK=%TEMP%\DrawPhoto.Tests-%RANDOM%-%RANDOM%.exe"
"%NET%\csc.exe" /nologo /target:exe /main:DrawPhoto.Tests /platform:anycpu /codepage:65001 /out:"%CHECK%" ^
 /reference:"%NET%\WPF\WindowsBase.dll" /reference:"%NET%\WPF\PresentationCore.dll" ^
 /reference:"%NET%\WPF\PresentationFramework.dll" /reference:"%NET%\System.Xaml.dll" ^
 /resource:src\Window.xaml,DrawPhoto.Window.xaml src\Photo.cs src\Strings.cs src\Program.cs tests\Tests.cs
if errorlevel 1 exit /b 1
"%CHECK%" %*
set "RESULT=%ERRORLEVEL%"
del "%CHECK%"
exit /b %RESULT%
