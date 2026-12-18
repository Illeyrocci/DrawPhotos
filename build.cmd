@echo off
setlocal
cd /d "%~dp0"
set "NET=%SystemRoot%\Microsoft.NET\Framework\v4.0.30319"
if not exist "%NET%\csc.exe" (
    echo .NET Framework compiler not found.
    exit /b 1
)
"%NET%\csc.exe" /nologo /target:winexe /platform:anycpu /optimize+ /codepage:65001 /win32icon:src\DrawPhoto.ico /out:DrawPhoto.exe ^
 /reference:"%NET%\WPF\WindowsBase.dll" /reference:"%NET%\WPF\PresentationCore.dll" ^
 /reference:"%NET%\WPF\PresentationFramework.dll" /reference:"%NET%\System.Xaml.dll" ^
 /resource:src\Window.xaml,DrawPhoto.Window.xaml src\Photo.cs src\Strings.cs src\Program.cs
if errorlevel 1 exit /b 1
echo Built DrawPhoto.exe
