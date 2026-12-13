@echo off
rem Lanzador Windows para paginas amarillas polocbad (delega en el .ps1 de esta carpeta)
setlocal
powershell -ExecutionPolicy Bypass -File "%~dp0paginas-amarillas-polocbad.ps1" %*
exit /b %ERRORLEVEL%
