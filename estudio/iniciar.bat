@echo off
rem Proyectada - Web de estudio para las presentaciones y la mesa de preguntas
rem Arranca un servidor local (PowerShell) y abre el navegador.
chcp 65001 >nul
title Proyectada - Web de estudio
cd /d "%~dp0"
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0servidor.ps1"
if errorlevel 1 pause
