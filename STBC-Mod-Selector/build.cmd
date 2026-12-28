@echo off
rem Compila o STBC Mod Selector.exe para o .NET Framework 4 (ja vem no Windows 10 e 11): um .exe so, sem runtime.
rem Usa o compilador C# do .NET SDK (Roslyn) com as DLLs do .NET Framework do proprio Windows.
setlocal
set FW=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319
set HERE=%~dp0
for /f "delims=" %%s in ('dotnet --list-sdks') do set SDKLINE=%%s
for /f "tokens=1,2 delims=[]" %%a in ("%SDKLINE%") do (set SDKVER=%%a& set SDKDIR=%%b)
set SDKVER=%SDKVER: =%
set CSC=%SDKDIR%\%SDKVER%\Roslyn\bincore\csc.dll
if not exist "%CSC%" (echo Nao achei o csc.dll do .NET SDK em "%CSC%" & exit /b 1)
if not exist "%HERE%out" mkdir "%HERE%out"
dotnet "%CSC%" -nologo -noconfig -nostdlib -target:winexe -optimize+ -langversion:latest ^
  -out:"%HERE%out\STBC Mod Selector.exe" ^
  -reference:"%FW%\mscorlib.dll" -reference:"%FW%\System.dll" -reference:"%FW%\System.Core.dll" ^
  -reference:"%FW%\System.Drawing.dll" -reference:"%FW%\System.Windows.Forms.dll" ^
  "%HERE%Program.cs" "%HERE%Installation.cs" "%HERE%SelectorForm.cs"
