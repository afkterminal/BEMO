@echo off
if exist "%~dp0VectorRange.exe" (
    start "" "%~dp0VectorRange.exe"
    exit /b
)
start "" "%~dp0index.html"
