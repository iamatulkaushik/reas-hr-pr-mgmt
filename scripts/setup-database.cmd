@echo off
rem One-click database setup. Double-click this file. It asks for the server and database name, then applies every migration.
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0setup-database.ps1" %*
if errorlevel 1 echo.
if errorlevel 1 echo Setup stopped with an error. Read the message above.
pause
