@echo off
setlocal
cd /d "%~dp0"
echo Preparation de Verdelia...
call Compiler.cmd
if errorlevel 1 (
 echo Ferme une eventuelle instance du jeu puis reessaie.
 echo Les details sont dans compilation.log.
 pause
 exit /b 1
)
start "" "%~dp0Verdelia.exe"
