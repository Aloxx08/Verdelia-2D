@echo off
setlocal
cd /d "%~dp0"
set "VERDELIA_CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%VERDELIA_CSC%" set "VERDELIA_CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
"%VERDELIA_CSC%" /nologo /optimize+ /target:exe /main:PerformanceBench /out:PerformanceBench.exe /resource:Verdelia.ico,Verdelia.ApplicationIcon /reference:System.dll /reference:System.Core.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /reference:System.Xml.dll GameModel.cs Verdelia.cs BuildingArt.cs ApplicationIcon.cs DesktopUI.cs AmbientLife.cs AmbientRendering.cs LifePreview.cs RenderResources.cs MapCache.cs NativeGpu.cs GpuSurface.cs GpuGameRenderer.cs PerformanceBench.cs
if errorlevel 1 exit /b 1
PerformanceBench.exe performances-mesure.txt
exit /b %errorlevel%
