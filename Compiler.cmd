@echo off
setlocal
cd /d "%~dp0"
set "VERDELIA_CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%VERDELIA_CSC%" set "VERDELIA_CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not exist "%VERDELIA_CSC%" (
 echo Microsoft .NET Framework 4.x est introuvable.
 exit /b 1
)
"%VERDELIA_CSC%" /nologo /target:winexe /optimize+ /platform:x64 /win32manifest:app.manifest /win32icon:Verdelia.ico /resource:Verdelia.ico,Verdelia.ApplicationIcon /out:Verdelia.exe /reference:System.dll /reference:System.Core.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /reference:System.Xml.dll GameModel.cs Verdelia.cs BuildingArt.cs ApplicationIcon.cs DesktopUI.cs AmbientLife.cs AmbientRendering.cs LifePreview.cs RenderResources.cs MapCache.cs NativeGpu.cs GpuSurface.cs GpuGameRenderer.cs > compilation.log 2>&1
if errorlevel 1 (
 type compilation.log
 exit /b 1
)
echo Compilation de Verdelia terminee.
exit /b 0
